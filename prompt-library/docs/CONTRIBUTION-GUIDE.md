# Contribution Guide

---

**Version**: 1.0.0  
**Last Updated**: March 20, 2026  
**Status**: Open to contributions

---

## Welcome Contributors!

The AI-DLC Prompt Library is a community effort. Your contributions help improve the framework for everyone.

---

## Types of Contributions

### 1. New Prompts
Add prompts for:
- New programming languages
- Additional SDLC phases
- New project types
- Specialized use cases
- Framework-specific patterns

### 2. Prompt Improvements
- Fix/clarify existing prompts
- Add examples or patterns
- Improve readability
- Update for new versions

### 3. Documentation
- User guides
- Troubleshooting guides
- Best practices
- Quick start tutorials

### 4. Examples
- Real-world project examples
- Use case walkthroughs
- Integration examples
- Complete working samples

### 5. Bug Reports
- Incorrect information
- Broken patterns
- Outdated frameworks
- AI tool incompatibilities

### 6. Suggestions
- Improvements to structure
- New capabilities
- Better organization
- Performance optimizations

---

## Getting Started

### 1. Fork the Repository
```bash
git clone <your-fork>
cd prompt-library
git checkout -b feature/my-contribution
```

### 2. Understand the Structure
Review [README.md](README.md) and [prompt-index.md](prompt-index.md) to understand organization.

### 3. Pick Your Contribution
Choose from:
- Improve existing prompt
- Add new prompt in established category
- Create new category (discuss first)
- Fix documentation

### 4. Follow Template
See [Prompt Template](#prompt-template) below.

### 5. Test Your Contribution
- Use your prompt with at least one AI tool
- Verify outputs are production-quality
- Check for accuracy and completeness

### 6. Commit & Push
```bash
git add .
git commit -m "Add: [Description of contribution]"
git push origin feature/my-contribution
```

### 7. Submit Pull Request
Include:
- What you added/improved
- Why it's valuable
- How you tested it
- Any additional context

---

## Prompt Template

Use this template for **all new prompts**:

```markdown
# [Descriptive Prompt Title]

---

**Version**: 1.0.0  
**Owner**: [Your name/team]  
**Compatible**: [List AI tools: GitHub Copilot, Cursor, Claude, OpenAI, Bedrock]  
**Use Case**: [When to use this prompt]  
**Last Updated**: [Date]  
**Category**: [SDLC Phase / Language / Project Type]

---

## Instructions

[Detailed system prompt explaining what the AI should do]

### Code Standards
[Language/framework specific standards to follow]

### Key Patterns
[Important design patterns for this context]

### Example/Template
[Concrete example the user can copy and modify]

---

## Notes

[Optional: Additional context, gotchas, tips]

---

## See Also
- [Related prompt 1](path/to/prompt.md)
- [Related prompt 2](path/to/prompt.md)
```

### Required Sections

- ✅ **Title**: Descriptive and searchable
- ✅ **Metadata**: Version, owner, compatibility, use case
- ✅ **Instructions**: Clear system prompt
- ✅ **Standards**: Language/framework specifics
- ✅ **Example**: Copy-paste template
- ✅ **Links**: References to related prompts

### Quality Checklist

Before submitting:

- [ ] Prompt is clear and actionable
- [ ] All code examples are tested and working
- [ ] No proprietary information included
- [ ] Language is professional yet accessible
- [ ] Accurate links to related prompts
- [ ] Follows existing prompt style
- [ ] Metadata is complete
- [ ] No duplication with existing prompts

---

## Style Guide

### Language

- **Use**: Clear, direct, actionable language
- **Avoid**: Jargon without explanation
- **Format**: Markdown with proper headers
- **Headers**: Use H2 (##) as top level

### Code Examples

- **Best Practices**: Show production-ready code
- **Comments**: Explain non-obvious decisions
- **Tested**: All examples must be tested
- **Language-specific**: Use idiomatic patterns
- **Complete**: Include necessary imports/setup

### Tone

- Professional but approachable
- Empowering (agent can do this)
- No absolutes (unless truly necessary)
- Respectful of different approaches

---

## Naming Conventions

### File Names
- Use kebab-case: `code-generation-python.md`
- Descriptive: `user-story-generation.md`
- No spaces or special characters
- Include context: `code-review-checklist.md`

### Folders
- Keep consistent with existing structure
- Use singular form: `requirement/` not `requirements/`
- Use dash for multi-word: `legacy-modernization/`

### Prompt Titles
- Clear and searchable
- Include context: "Code Generation: Python / FastAPI"
- No version in title (goes in metadata)

---

## File Location Guide

### Adding a New Prompt?

**For code generation in new language:**
```
languages/[new-language]/code-generation-[language].md
```

**For new SDLC phase:**
```
sdlc/[phase-name]/[specific-prompt].md
```

**For project-type specific:**
```
project-types/[type]/[specific-prompt].md
```

**For core/general use:**
```
core-prompts/[prompt-name].md
```

**For examples:**
```
examples/[use-case]/README.md
```

---

## Testing Your Prompt

### Step 1: Test with AI Tool
Use prompt with:
- [ ] GitHub Copilot
- [ ] Cursor
- [ ] Claude
- [ ] Or [note which tool you used]

### Step 2: Verify Output
- [ ] Output is production-ready
- [ ] Code is syntactically correct
- [ ] Examples work as described
- [ ] No security issues

### Step 3: Check Against Standards
- [ ] Follows AI-DLC principles
- [ ] Aligns with existing patterns
- [ ] Consistent with similar prompts
- [ ] Complete and clear

### Step 4: Share Results
In PR, include:
- Which tool you tested with
- Example output you got
- Whether output met expectations

---

## PR Review Process

### Automated Checks
- ✅ Markdown syntax
- ✅ File naming
- ✅ Metadata fields
- ✅ Link validity

### Manual Review
- Code reviewer will check:
  - Accuracy of prompt
  - Quality of examples
  - Consistency with library
  - Completeness
  - Testing evidence

### Possible Feedback
- "Please clarify section X"
- "Example doesn't work as shown"
- "This duplicates prompt Y"
- "Add example for error case"

### Process
1. Submit PR
2. Automated checks run
3. Human review (2-3 days)
4. Feedback or approval
5. Merge to main

---

## Common Mistakes to Avoid

### ❌ Incomplete Metadata
Don't:
```yaml
Version: TBD
Owner: Someone
```

Do:
```yaml
Version: 1.0.0
Owner: Your Team
Compatible: GitHub Copilot, Cursor, Claude
```

### ❌ Vague Instructions
Don't: "Generate good code"

Do: "Generate production-ready FastAPI endpoints with 80%+ test coverage, following the existing repository pattern"

### ❌ Untested Examples
Don't: Include code snippets you haven't verified

Do: Test all examples in actual IDE/editor

### ❌ Broken Links
Don't: Link to non-existent prompts

Do: Verify all links work

### ❌ Poor Formatting
Don't: One giant paragraph

Do: Use headers, code blocks, bullet points

### ❌ Duplicating Content
Don't: Recreate existing prompts

Do: Check prompt-index.md first, link to existing if useful

---

## How to Update Existing Prompts

### Minor Updates (typos, clarity)
- Edit file directly
- Submit PR with clear description
- Bump PATCH version (1.0.0 → 1.0.1)

### Feature Additions
- Add new section with examples
- Update "Last Updated" date
- Bump MINOR version (1.0.0 → 1.1.0)

### Breaking Changes
- Only if truly necessary
- Document migration path
- Bump MAJOR version (1.0.0 → 2.0.0)

---

## Adding Your Prompt to The Index

After adding a prompt:

1. **Update** `prompt-index.md`
   ```markdown
   | Your Prompt | path/to/your-prompt.md | Purpose |
   ```

2. **Add Section** if new category
   ```markdown
   ### New Category
   | Name | Path | Purpose |
   ```

3. **Update README.md** if major addition
   Recount total prompts, update statistics

---

## Becoming a Maintainer

### Requirements
- 5+ quality contributions
- Active in last 3 months
- Clear judgment and taste
- Time for reviews

### Benefits
- Merge your own PRs
- Review others' PRs
- Shape library direction
- Recognition in docs

### Responsibilities
- Help new contributors
- Maintain code quality
- Update documentation
- Keep library current

### How to Apply
Comment on an issue or open discussion: "Interested in becoming maintainer"

---

## Community Standards

### Be Respectful
- Assume good intent
- Constructive feedback
- Patient with new contributors
- Help before criticizing

### Keep it Professional
- No spam or self-promotion
- Stay on topic
- Focus on ideas, not people
- Respect others' time

### Help Each Other
- Answer questions
- Share knowledge
- Celebrate wins
- Learn together

---

## Getting Help

### Questions?
- Open an issue with [QUESTION] tag
- Ask in PR comments
- Request `help-wanted` label

### Want to Discuss?
- Start a discussion
- Tag relevant maintainers
- Share your idea early

### Found a Bug?
- Open issue with [BUG] tag
- Include example
- Describe expected vs. actual

---

## Recognition

All contributors will be recognized:
- Listed in CONTRIBUTORS.md
- Mentioned in release notes
- Credited in affected prompts
- Featured in community spotlight

---

## License

By contributing, you agree your work can be:
- Used by the organization
- Adapted by other contributors
- Shared across teams
- Included in documentation

---

## Code of Conduct

This project uses the Contributor Covenant Code of Conduct.

We are committed to providing a welcoming and inspiring community for all.

Please read [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) before contributing.

---

## FAQs

**Q: Can I add a prompt for a language not in the library?**  
A: Yes! Check the template and contribution process above.

**Q: How do I update a prompt I created?**  
A: Submit a PR with improvements. Update version number appropriately.

**Q: Can I suggest a prompt idea without writing it?**  
A: Yes, open an issue with `[IDEA]` tag. Someone may implement it.

**Q: What if my PR is rejected?**  
A: Feedback will explain why. You can discuss, revise, and resubmit.

**Q: Who owns the prompts after I contribute?**  
A: The organization. You retain credit as original author.

**Q: Can I use prompts from the library in my company?**  
A: Yes, they're designed for organizational use. Customize freely.

---

## Next Steps

1. ✅ Read this guide
2. ✅ Review [prompt-index.md](prompt-index.md)
3. ✅ Choose your contribution
4. ✅ Follow the template
5. ✅ Test thoroughly
6. ✅ Submit PR
7. ✅ Engage with feedback
8. ✅ Celebrate acceptance!

---

**Thank you for contributing to the AI-DLC Prompt Library!**

Your contributions help accelerate software development for the entire team.

---

**Questions?** Open an issue or start a discussion!

