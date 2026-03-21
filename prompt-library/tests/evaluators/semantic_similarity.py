"""
Semantic Similarity Evaluator
Compares LLM output against golden reference outputs.
Uses lightweight heuristics; can be extended with embeddings.
"""

import re
from dataclasses import dataclass
from collections import Counter


@dataclass
class SimilarityResult:
    score: float
    keyword_overlap: float
    structural_similarity: float
    length_ratio: float


class SemanticSimilarityEvaluator:
    """Compares output to golden reference using lightweight heuristics."""

    def evaluate(self, output: str, reference: str) -> SimilarityResult:
        """Calculate similarity between output and golden reference."""
        keyword_overlap = self._keyword_overlap(output, reference)
        structural_sim = self._structural_similarity(output, reference)
        length_ratio = self._length_ratio(output, reference)

        # Weighted composite
        score = (keyword_overlap * 0.50) + (structural_sim * 0.30) + (length_ratio * 0.20)

        return SimilarityResult(
            score=round(score, 3),
            keyword_overlap=round(keyword_overlap, 3),
            structural_similarity=round(structural_sim, 3),
            length_ratio=round(length_ratio, 3),
        )

    def _keyword_overlap(self, output: str, reference: str) -> float:
        """Jaccard similarity on significant tokens."""
        def tokenize(text: str) -> set[str]:
            words = re.findall(r"[a-zA-Z_]\w{2,}", text.lower())
            # Exclude common stop words
            stop = {"the", "and", "for", "this", "that", "with", "from", "are", "was", "will"}
            return {w for w in words if w not in stop}

        out_tokens = tokenize(output)
        ref_tokens = tokenize(reference)

        if not ref_tokens:
            return 0.0

        intersection = out_tokens & ref_tokens
        union = out_tokens | ref_tokens

        return len(intersection) / len(union) if union else 0.0

    def _structural_similarity(self, output: str, reference: str) -> float:
        """Compare structural elements (headings, code blocks, lists)."""
        def extract_structure(text: str) -> Counter:
            features = Counter()
            features["code_blocks"] = len(re.findall(r"```", text)) // 2
            features["headings"] = len(re.findall(r"^#+\s", text, re.MULTILINE))
            features["bullet_points"] = len(re.findall(r"^[\s]*[-*]\s", text, re.MULTILINE))
            features["numbered_lists"] = len(re.findall(r"^[\s]*\d+\.\s", text, re.MULTILINE))
            return features

        out_struct = extract_structure(output)
        ref_struct = extract_structure(reference)

        all_keys = set(out_struct) | set(ref_struct)
        if not all_keys:
            return 1.0

        matches = 0
        for key in all_keys:
            o = out_struct.get(key, 0)
            r = ref_struct.get(key, 0)
            if r == 0 and o == 0:
                matches += 1
            elif r > 0:
                matches += min(o, r) / max(o, r)

        return matches / len(all_keys)

    def _length_ratio(self, output: str, reference: str) -> float:
        """Score based on output length relative to reference."""
        out_len = len(output.strip())
        ref_len = len(reference.strip())

        if ref_len == 0:
            return 0.0

        ratio = out_len / ref_len

        # Penalize if too short or too long (ideal is 0.8-1.2x)
        if 0.8 <= ratio <= 1.2:
            return 1.0
        elif 0.5 <= ratio <= 2.0:
            return 0.7
        else:
            return 0.3
