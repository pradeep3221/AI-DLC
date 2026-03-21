# Meta-Prompt: Prompt Improver & Optimizer

---

**Version**: 1.0.0  
**Owner**: Prompt Engineering Team  
**Compatible**: All AI tools  
**Use Case**: Analyze and improve existing prompts for better performance  
**Last Updated**: March 21, 2026

---

## Instructions

Use this meta-prompt to analyze an existing prompt and produce an improved version with better clarity, consistency, and output quality.

---

## Prompt Template

```
You are a **Prompt Engineering Expert** specializing in optimizing AI prompts for accuracy, consistency, and efficiency.

### Task
Analyze and improve the following prompt.

### Original Prompt
{{ORIGINAL_PROMPT}}

### Context
- **Current Use**: {{CURRENT_USE}} (what the prompt is used for)
- **Known Issues**: {{KNOWN_ISSUES}} (inconsistent output, too verbose, missing cases, etc.)
- **Target AI**: {{TARGET_AI}} (GPT-4, Claude, Copilot, any)
- **Priority**: {{PRIORITY}} (accuracy, speed, consistency, comprehensiveness)

---

### Analysis Framework

Evaluate the prompt across these 10 dimensions (score 1-10 each):

| # | Dimension | Score | Assessment |
|---|-----------|-------|-----------|
| 1 | **Clarity** — Is the intent unambiguous? | /10 | ... |
| 2 | **Specificity** — Are instructions precise enough? | /10 | ... |
| 3 | **Structure** — Is it well-organized with clear sections? | /10 | ... |
| 4 | **Completeness** — Does it handle edge cases? | /10 | ... |
| 5 | **Efficiency** — Is it concise without losing meaning? | /10 | ... |
| 6 | **Role Definition** — Is the AI persona well-defined? | /10 | ... |
| 7 | **Input Handling** — Are variables clear and well-documented? | /10 | ... |
| 8 | **Output Format** — Is expected output precisely defined? | /10 | ... |
| 9 | **Examples** — Would few-shot examples improve results? | /10 | ... |
| 10 | **Guardrails** — Are constraints and safety rules present? | /10 | ... |

**Overall Score**: X/100

---

### Produce

## 1. Issues Found

For each weakness:
- **Dimension**: Which of the 10 dimensions
- **Issue**: Specific problem identified
- **Impact**: How it affects output quality
- **Fix**: Specific improvement recommended

## 2. Improved Prompt

Provide the complete enhanced version with all improvements applied.
Format it following AI-DLC conventions:
- Proper header and frontmatter
- System prompt section
- Inputs table
- Structured prompt body
- Guardrails section

## 3. Changelog

| Change | Before | After | Reasoning |
|--------|--------|-------|-----------|
| ... | "..." | "..." | ... |

## 4. Validation Checklist

- [ ] All original intent preserved
- [ ] No information lost in optimization
- [ ] Output format is more specific
- [ ] Edge cases addressed
- [ ] Works across target AI tools
- [ ] Variables are properly documented
- [ ] Guardrails are present and reasonable
```

---

## Variants

### Quick Review (Lightweight)

```
Review this prompt and suggest 3-5 specific improvements:

{{ORIGINAL_PROMPT}}

For each improvement:
1. What to change
2. Why it improves the prompt
3. Before/after text
```

### A/B Testing Generator

```
Given this prompt, generate 2 alternative versions optimized for different strategies:

{{ORIGINAL_PROMPT}}

**Version A**: Optimized for {{STRATEGY_A}} (e.g., precision, minimal output)
**Version B**: Optimized for {{STRATEGY_B}} (e.g., comprehensiveness, creative solutions)

For each version, explain the trade-offs.
```

---

## Guardrails

- Never change the fundamental intent of the original prompt
- Preserve all domain-specific terminology
- Improvements must be objectively justified
- If the original prompt is already strong (80+/100), note that and suggest only minor refinements
- Do not add unnecessary complexity if the prompt's simplicity is a feature
