<!--
Sync Impact Report
Version change: placeholder → 1.0.0
Modified principles: I. Secure by Design; II. Maintain a Minimal, Testable MVP; III. Code Quality and Readability; IV. Explicit Validation and Error Handling; V. Incremental Architecture with Clear Boundaries
Added sections: Quality & Security Constraints; Development Workflow
Removed sections: none
Template review: .specify/templates/plan-template.md ✅ no changes needed, .specify/templates/spec-template.md ✅ no changes needed, .specify/templates/tasks-template.md ✅ no changes needed
Follow-up TODOs: none
-->

# RSSFeedReader Constitution

## Core Principles

### I. Secure by Design
All external data is untrusted. The backend and frontend must treat RSS feed data, user input, and configuration values as potentially hostile.
- The API must enforce origin and CORS rules for the frontend origin.
- The frontend must render feed content as plain text or safe links, not raw HTML.
- Any future persistence or networked sharing feature must include an explicit security review before merge.

### II. Maintain a Minimal, Testable MVP
Build only what is needed for the subscription management proof of concept.
- MVP implementation must store subscription state in memory and avoid persistence complexity.
- The initial feature set must be limited to adding a feed URL and displaying the subscription list.
- Additional capabilities such as feed fetching, deletion, or persistence must be deferred to Extended-MVP or later phases.

### III. Code Quality and Readability
Code must be easy to understand, maintain, and extend.
- Public APIs, services, and UI components must use descriptive names and clear responsibilities.
- Non-trivial logic must be extracted into small methods or service classes with focused tests.
- Comments may explain intent, but the preferred pattern is self-documenting code.

### IV. Explicit Validation and Error Handling
The app must behave predictably when input or external operations deviate from expectations.
- For MVP, subscription entry must reject empty or whitespace-only input.
- The app must not crash from malformed input or missing values.
- In Extended-MVP, feed refresh failures and parse errors must show a user-facing message such as "Failed to load feed" while preserving app responsiveness.

### V. Incremental Architecture with Clear Boundaries
Separate UI responsibilities from backend behavior and preserve room for future evolution.
- Frontend must focus on user interaction and display logic only.
- Backend must manage subscription state and isolated feed operations.
- The app must preserve a single root Blazor page for subscription management and avoid ambiguous routes before adding new pages.
- Future enhancements such as persistence, feed polling, or website-to-feed discovery must be implemented behind explicit service abstractions.

## Quality & Security Constraints
- Use ASP.NET Core Web API for backend operations and Blazor WebAssembly for frontend UI.
- Backend configuration and API base URL must come from configuration, not hard-coded values.
- CORS policies must explicitly allow the frontend origin and deny broad wildcard origins.
- Treat all RSS feed source content as untrusted by default.
- Keep the project structure simple and avoid adding cross-cutting frameworks before MVP completion.

## Development Workflow
- Work in feature branches and include a clear scope description in each PR.
- Before implementation, verify that template cleanup and routing validation are complete for the Blazor frontend.
- Every code change must be validated with build and test execution before merge.
- Use incremental delivery: finish MVP subscription management first, then extend with feed refresh, and only after that add persistence or advanced features.

## Governance
This constitution defines the non-negotiable engineering constraints for RSSFeedReader.
- All work must align with these principles.
- Any exception requires documentation in the PR and explicit team agreement.
- Amendments require an updated constitution file, a summary of the change, and review by the project maintainer.
- Versioning follows semantic versioning: major for principle redefinitions, minor for added guidance, patch for wording or clarification changes.
- PR reviewers should verify that their changes do not violate these principles.

**Version**: 1.0.0 | **Ratified**: 2026-05-23 | **Last Amended**: 2026-05-23
