"""
Chain Executor
Executes prompt chains defined in chain-spec.yaml as DAGs.
"""

import re
import sys
import yaml
import json
import time
from pathlib import Path
from dataclasses import dataclass, field
from typing import Any
from collections import deque

ROOT = Path(__file__).parent.parent
sys.path.insert(0, str(ROOT))

from integrations.adapters.base import BasePromptAdapter, PromptRequest


@dataclass
class StepResult:
    """Result of a single chain step execution."""
    step_id: str
    status: str  # "success" | "failed" | "skipped"
    outputs: dict[str, str] = field(default_factory=dict)
    error: str | None = None
    latency_ms: int = 0


@dataclass
class ChainResult:
    """Result of a complete chain execution."""
    chain_id: str
    status: str  # "success" | "partial" | "failed"
    steps: list[StepResult] = field(default_factory=list)
    total_latency_ms: int = 0


class ChainExecutor:
    """Executes prompt chains as directed acyclic graphs."""

    def __init__(self, adapter: BasePromptAdapter, spec_path: str | None = None):
        self.adapter = adapter
        self.spec_path = Path(spec_path or ROOT / "orchestration" / "chain-spec.yaml")
        self.spec = self._load_spec()
        self.step_outputs: dict[str, dict[str, str]] = {}

    def _load_spec(self) -> dict:
        with open(self.spec_path, "r", encoding="utf-8") as f:
            return yaml.safe_load(f)

    def list_chains(self) -> list[dict[str, str]]:
        """List all available chains with their names and descriptions."""
        chains = []
        for name, chain in self.spec.get("chains", {}).items():
            chains.append({
                "name": name,
                "id": chain.get("id", name),
                "description": chain.get("description", ""),
                "version": chain.get("version", ""),
                "trigger": chain.get("trigger", "manual"),
            })
        return chains

    def execute_chain(self, chain_name: str, inputs: dict[str, str]) -> ChainResult:
        """Execute a named chain with provided inputs."""
        chain = self.spec.get("chains", {}).get(chain_name)
        if not chain:
            return ChainResult(
                chain_id=chain_name,
                status="failed",
                steps=[StepResult(
                    step_id="init",
                    status="failed",
                    error=f"Chain '{chain_name}' not found"
                )]
            )

        chain_id = chain.get("id", chain_name)
        steps = chain.get("steps", [])
        guardrails = chain.get("guardrails", [])
        failure_strategy = chain.get("on_failure", {}).get("strategy", "halt")

        # Topological sort
        execution_order = self._topological_sort(steps)

        results = []
        start_time = time.perf_counter()
        self.step_outputs = {}
        chain_status = "success"

        for step_id in execution_order:
            step = next(s for s in steps if s["id"] == step_id)

            print(f"  [{chain_id}] Executing step: {step_id}")

            # Resolve inputs
            resolved_inputs = self._resolve_inputs(step.get("inputs", {}), inputs)

            # Load prompt content
            prompt_path = self._resolve_prompt_path(step["prompt"], inputs)
            if not prompt_path or not prompt_path.exists():
                step_result = StepResult(
                    step_id=step_id,
                    status="failed",
                    error=f"Prompt file not found: {step['prompt']}"
                )
                results.append(step_result)
                if failure_strategy == "halt":
                    chain_status = "failed"
                    break
                continue

            prompt_content = prompt_path.read_text(encoding="utf-8")
            # Strip frontmatter
            prompt_content = re.sub(
                r"^---\s*\n.*?\n---\s*\n", "", prompt_content, flags=re.DOTALL
            )

            # Compose prompt with resolved inputs
            composed = self.adapter.compose_prompt(prompt_content, resolved_inputs)

            # Build guardrail paths
            guardrail_paths = [
                str(ROOT / g) for g in guardrails
                if (ROOT / g).exists()
            ]

            # Execute
            request = PromptRequest(
                system_prompt=self._load_system_prompt(),
                user_prompt=composed,
                guardrail_paths=guardrail_paths,
            )

            try:
                response = self.adapter.execute_prompt(request)
                outputs = self._extract_outputs(
                    response.response, step.get("outputs", [])
                )
                self.step_outputs[step_id] = outputs

                step_result = StepResult(
                    step_id=step_id,
                    status="success",
                    outputs=outputs,
                    latency_ms=response.latency_ms,
                )
                print(f"    PASS ({response.latency_ms}ms, {response.tokens_used} tokens)")
            except Exception as e:
                step_result = StepResult(
                    step_id=step_id,
                    status="failed",
                    error=str(e),
                )
                print(f"    FAIL: {e}")
                if failure_strategy == "halt":
                    chain_status = "failed"
                    results.append(step_result)
                    break

            results.append(step_result)

        total_ms = int((time.perf_counter() - start_time) * 1000)

        if chain_status == "success" and any(r.status == "failed" for r in results):
            chain_status = "partial"

        return ChainResult(
            chain_id=chain_id,
            status=chain_status,
            steps=results,
            total_latency_ms=total_ms,
        )

    def _topological_sort(self, steps: list[dict]) -> list[str]:
        """Sort steps by dependency order."""
        graph: dict[str, list[str]] = {}
        in_degree: dict[str, int] = {}

        for step in steps:
            sid = step["id"]
            deps = step.get("depends_on", [])
            graph[sid] = deps
            in_degree[sid] = len(deps)

        queue = deque(sid for sid, deg in in_degree.items() if deg == 0)
        order = []

        while queue:
            current = queue.popleft()
            order.append(current)
            for sid, deps in graph.items():
                if current in deps:
                    in_degree[sid] -= 1
                    if in_degree[sid] == 0:
                        queue.append(sid)

        if len(order) != len(steps):
            raise ValueError("Circular dependency detected in chain steps")

        return order

    def _resolve_inputs(
        self, input_spec: dict, chain_inputs: dict
    ) -> dict[str, str]:
        """Resolve input references ($chain.inputs.*, $steps.*.outputs.*)."""
        resolved = {}
        for key, value in input_spec.items():
            if isinstance(value, str) and value.startswith("$"):
                resolved[key] = self._resolve_reference(value, chain_inputs)
            else:
                resolved[key] = str(value)
        return resolved

    def _resolve_reference(self, ref: str, chain_inputs: dict) -> str:
        """Resolve a $ reference to its actual value."""
        # $chain.inputs.X
        match = re.match(r"\$chain\.inputs\.(\w+)", ref)
        if match:
            return chain_inputs.get(match.group(1), "")

        # $steps.STEP_ID.outputs.OUTPUT_NAME
        match = re.match(r"\$steps\.(\w+)\.outputs\.(\w+)", ref)
        if match:
            step_id = match.group(1)
            output_name = match.group(2)
            return self.step_outputs.get(step_id, {}).get(output_name, "")

        return ref

    def _resolve_prompt_path(
        self, prompt_ref: str, chain_inputs: dict
    ) -> Path | None:
        """Resolve a prompt path, supporting variable interpolation and globs."""
        # Replace ${chain.inputs.X} patterns
        resolved = re.sub(
            r"\$\{chain\.inputs\.(\w+)\}",
            lambda m: chain_inputs.get(m.group(1), m.group(0)),
            prompt_ref
        )

        # Handle globs
        if "*" in resolved:
            matches = list(ROOT.glob(resolved))
            return matches[0] if matches else None

        path = ROOT / resolved
        return path if path.exists() else None

    def _extract_outputs(
        self, response: str, output_specs: list[dict]
    ) -> dict[str, str]:
        """Extract named outputs from a response."""
        outputs = {}
        if output_specs:
            # Map the full response to each declared output
            for spec in output_specs:
                outputs[spec["name"]] = response
        else:
            outputs["default"] = response
        return outputs

    def _load_system_prompt(self) -> str:
        sys_path = ROOT / "core-prompts" / "system-prompts.md"
        if sys_path.exists():
            return sys_path.read_text(encoding="utf-8")
        return "You are an expert software engineer."
