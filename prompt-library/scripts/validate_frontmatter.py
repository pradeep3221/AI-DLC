"""
Prompt Frontmatter Validator
Validates all prompt files in the library against the metadata schema.

Usage:
    python scripts/validate_frontmatter.py [--path <dir>] [--strict]
"""

import os
import sys
import re
import yaml
import argparse
from pathlib import Path
from datetime import date
from typing import Any


SCHEMA_PATH = Path(__file__).parent.parent / "schemas" / "prompt-metadata-schema.yaml"

REQUIRED_FIELDS = ["id", "version", "title", "category", "sdlc_phase"]

VALID_CATEGORIES = [
    "core-prompt", "code-generation", "architecture", "testing",
    "devops", "requirements", "review", "documentation",
    "operations", "guardrail", "orchestration", "agent"
]

VALID_SDLC_PHASES = [
    "requirements", "design", "architecture", "development",
    "testing", "review", "deployment", "operations",
    "monitoring", "cross-cutting"
]

SEMVER_PATTERN = re.compile(r"^\d+\.\d+\.\d+$")
ID_PATTERN = re.compile(r"^[a-z0-9-]+$")


def extract_frontmatter(filepath: Path) -> dict[str, Any] | None:
    """Extract YAML frontmatter from a markdown file."""
    content = filepath.read_text(encoding="utf-8")
    match = re.match(r"^---\s*\n(.*?)\n---\s*\n", content, re.DOTALL)
    if not match:
        return None
    try:
        return yaml.safe_load(match.group(1))
    except yaml.YAMLError as e:
        print(f"  YAML parse error in {filepath}: {e}")
        return None


def validate_frontmatter(filepath: Path, metadata: dict, strict: bool = False) -> list[str]:
    """Validate frontmatter against schema rules. Returns list of error messages."""
    errors = []

    # Check required fields
    for field in REQUIRED_FIELDS:
        if field not in metadata:
            errors.append(f"Missing required field: '{field}'")

    # Validate 'id'
    if "id" in metadata:
        if not ID_PATTERN.match(str(metadata["id"])):
            errors.append(f"Invalid 'id' format: '{metadata['id']}' (must be kebab-case)")

    # Validate 'version'
    if "version" in metadata:
        if not SEMVER_PATTERN.match(str(metadata["version"])):
            errors.append(f"Invalid 'version' format: '{metadata['version']}' (must be semver x.y.z)")

    # Validate 'category'
    if "category" in metadata:
        if metadata["category"] not in VALID_CATEGORIES:
            errors.append(f"Invalid 'category': '{metadata['category']}'. Must be one of {VALID_CATEGORIES}")

    # Validate 'sdlc_phase'
    if "sdlc_phase" in metadata:
        if metadata["sdlc_phase"] not in VALID_SDLC_PHASES:
            errors.append(f"Invalid 'sdlc_phase': '{metadata['sdlc_phase']}'. Must be one of {VALID_SDLC_PHASES}")

    # Validate 'last_tested' date format
    if "last_tested" in metadata:
        try:
            if isinstance(metadata["last_tested"], str):
                date.fromisoformat(metadata["last_tested"])
        except ValueError:
            errors.append(f"Invalid 'last_tested' date: '{metadata['last_tested']}' (must be YYYY-MM-DD)")

    # Validate 'compatible_models' is a list
    if "compatible_models" in metadata:
        if not isinstance(metadata["compatible_models"], list):
            errors.append("'compatible_models' must be a list")

    # Validate 'tags' is a list
    if "tags" in metadata:
        if not isinstance(metadata["tags"], list):
            errors.append("'tags' must be a list")

    # Strict mode: check optional but recommended fields
    if strict:
        recommended = ["author", "tags", "compatible_models", "last_tested"]
        for field in recommended:
            if field not in metadata:
                errors.append(f"[strict] Missing recommended field: '{field}'")

    return errors


def scan_directory(root: Path, strict: bool = False) -> tuple[int, int, int]:
    """Scan directory for markdown files and validate frontmatter."""
    total = 0
    passed = 0
    failed = 0

    for filepath in sorted(root.rglob("*.md")):
        # Skip non-prompt files
        if filepath.name in ("README.md", "CONTRIBUTING.md", "STRUCTURE.md"):
            continue

        total += 1
        metadata = extract_frontmatter(filepath)
        relative = filepath.relative_to(root)

        if metadata is None:
            print(f"  SKIP {relative} (no frontmatter)")
            total -= 1
            continue

        errors = validate_frontmatter(filepath, metadata, strict)

        if errors:
            print(f"  FAIL {relative}")
            for err in errors:
                print(f"       {err}")
            failed += 1
        else:
            print(f"  PASS {relative}")
            passed += 1

    return total, passed, failed


def main():
    parser = argparse.ArgumentParser(description="Validate prompt frontmatter")
    parser.add_argument(
        "--path",
        type=str,
        default=str(Path(__file__).parent.parent),
        help="Root directory to scan"
    )
    parser.add_argument(
        "--strict",
        action="store_true",
        help="Enable strict mode (check recommended fields)"
    )
    args = parser.parse_args()

    root = Path(args.path)
    print(f"\n  Validating prompt frontmatter in: {root}\n")
    print("=" * 60)

    total, passed, failed = scan_directory(root, args.strict)

    print("=" * 60)
    print(f"\n  Results: {total} files scanned, {passed} passed, {failed} failed\n")

    if failed > 0:
        sys.exit(1)
    else:
        print("  All prompts have valid frontmatter!\n")
        sys.exit(0)


if __name__ == "__main__":
    main()
