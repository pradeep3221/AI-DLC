# AI-DLC Code Review Checklist

This checklist ensures consistency and quality across all AI-DLC projects while respecting framework-specific requirements.

---

## General Code Quality

### Structure & Organization
- [ ] Code is organized into logical modules/components
- [ ] Naming conventions are consistent
- [ ] No dead code or commented-out sections
- [ ] Imports/dependencies are organized and clean
- [ ] Files are appropriate size (not too long)

### Readability
- [ ] Code is easy to understand
- [ ] Complex logic has explanatory comments
- [ ] Variable/function names are descriptive
- [ ] Magic numbers are extracted to constants
- [ ] Code follows the established style guide

### Error Handling
- [ ] All error cases are handled
- [ ] Error messages are meaningful
- [ ] No silent failures
- [ ] Errors are logged appropriately
- [ ] Exception types are specific

---

## Testing

### Test Coverage
- [ ] Unit tests pass
- [ ] Test coverage meets minimum (80%+)
- [ ] Critical paths are tested
- [ ] Edge cases are covered
- [ ] Tests verify behavior, not implementation

### Test Quality
- [ ] Tests are well-organized
- [ ] Test names clearly describe what they test
- [ ] Tests use Arrange-Act-Assert pattern
- [ ] Mock objects are used appropriately
- [ ] Tests are independent and repeatable

### Integration Tests (if applicable)
- [ ] Integration tests exist for API interactions
- [ ] External dependencies are properly mocked
- [ ] Test data is properly set up and cleaned up
- [ ] Tests verify end-to-end workflows

---

## Performance & Optimization

### Performance
- [ ] No obvious performance issues
- [ ] Key operations meet performance targets
- [ ] Database queries are optimized (no N+1 queries)
- [ ] Unnecessary loops are eliminated
- [ ] Caching is used appropriately

### Memory & Resources
- [ ] No memory leaks or unbounded memory growth
- [ ] Resources are properly released
- [ ] Connections are properly managed
- [ ] No excessive object creation in loops

### Scalability
- [ ] Code can handle increased load
- [ ] No hardcoded limits
- [ ] Threading/async patterns are correct
- [ ] No single points of failure

---

## Security

### Input Validation
- [ ] All user inputs are validated
- [ ] Validation rules are documented
- [ ] Invalid inputs are rejected
- [ ] Error messages don't leak sensitive info

### Authentication & Authorization
- [ ] Authentication is properly implemented
- [ ] Authorization checks are in place
- [ ] Tokens/credentials are handled securely
- [ ] No hardcoded credentials

### Data Protection
- [ ] Sensitive data isn't logged
- [ ] Sensitive data is encrypted at rest
- [ ] Sensitive data is encrypted in transit
- [ ] PII is masked appropriately

### Dependencies
- [ ] Dependencies are from trusted sources
- [ ] No known security vulnerabilities
- [ ] Dependencies are up-to-date (reasonable frequency)

---

## Documentation

### Code Documentation
- [ ] Public APIs have documentation
- [ ] Complex algorithms are documented
- [ ] Business logic is explained
- [ ] Configuration options are documented

### README/Setup
- [ ] Development setup is documented
- [ ] Build/test/run commands are included
- [ ] Dependencies are listed
- [ ] Known issues are documented

### Architecture (if changed)
- [ ] Architecture decisions are documented
- [ ] Data flows are explained
- [ ] Component responsibilities are clear

---

## Framework-Specific Checks

### Backend (.NET)
- [ ] Async/await used appropriately
- [ ] Dependency injection configured correctly
- [ ] SOLID principles followed
- [ ] Entity Framework usage is efficient
- [ ] API endpoints follow REST conventions
- [ ] Validation using FluentValidation or Data Annotations

### Backend (Node.js)
- [ ] Promises/async-await used properly
- [ ] Callbacks are avoided
- [ ] Error handling is consistent
- [ ] No callback hell
- [ ] Module exports are clear
- [ ] Environment variables are used for config

### Frontend (Angular)
- [ ] Components follow OnPush change detection when possible
- [ ] RxJS observables are properly managed
- [ ] No memory leaks in subscriptions
- [ ] Services are injectable
- [ ] Templates are clean and don't contain logic
- [ ] Form validation is consistent

### Frontend (React)
- [ ] Hooks are used correctly
- [ ] useEffect cleanup is proper
- [ ] Props are validated or typed
- [ ] State updates are immutable
- [ ] Component re-renders are optimized
- [ ] No direct DOM manipulation

### Mobile (Flutter)
- [ ] Widgets are properly composed
- [ ] State management is consistent
- [ ] Hot reload doesn't cause issues
- [ ] Performance is adequate (no jank)
- [ ] Proper lifecycle management
- [ ] Platform channels used when needed

### Integrations
- [ ] Error handling for external systems
- [ ] Retry logic with backoff
- [ ] Dead letter queue for failed messages
- [ ] Data transformation logic is testable
- [ ] Monitoring/logging is comprehensive
- [ ] Idempotency is ensured

---

## Deployment & Release

### Backwards Compatibility
- [ ] Breaking changes are documented
- [ ] Migrations are included (if needed)
- [ ] Old code is deprecated gracefully
- [ ] Version compatibility is clear

### Configuration
- [ ] All environment-specific config is externalized
- [ ] Secrets are not included in code
- [ ] Configuration is documented
- [ ] Defaults are sensible

### Deployment Checklist
- [ ] Code is ready for production
- [ ] Database migrations are prepared
- [ ] Rollback plan exists (if needed)
- [ ] Monitoring is configured
- [ ] Alerting is set up

---

## Code Review Decision

### Approved ✅
- [x] Code meets all quality standards
- [x] Tests are comprehensive
- [x] Documentation is complete
- [x] No security issues
- [x] Ready for merge

### Changes Requested 🔄
- [ ] Specific feedback provided
- [ ] Path to approval is clear
- [ ] Author to resubmit after changes

### Rejected ❌
- [ ] Major issues found
- [ ] Recommendation to rewrite
- [ ] Detailed feedback provided
- [ ] Expected resubmission timeline

---

## Reviewer Information

**Reviewer**: [Name/Role]
**Date**: [DATE]
**Review Time**: [Duration]

---

## Comments & Feedback

### Strengths
- [What was done well]
- [What was done well]

### Items to Address
1. [Specific feedback]
   - Priority: High/Medium/Low
   - Required: Yes/No

2. [Specific feedback]
   - Priority: High/Medium/Low
   - Required: Yes/No

### Questions for Author
- [Question]
- [Question]

---

## Context

**PR/Merge Request**: [Link]
**Related Issue**: [Link]
**Sprint**: [Sprint name or number]

---

**Review Sign-Off**

Approved by: [Name] | Date: [DATE]

Or

Changes Requested - Please resubmit after addressing feedback.

---

**Tips for Authors**:
- Address all feedback before resubmitting
- Explain any feedback you disagreed with
- Ask for clarification if needed
- Update this checklist as you address items
