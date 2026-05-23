# Research: RSS Subscription Management (MVP)

**Feature**: RSS Subscription Management (MVP)

**Date**: 2026-05-23

## Decision

Use an ASP.NET Core Web API backend with a Blazor WebAssembly frontend for the MVP.

Subscriptions will be stored in memory on the backend and exposed to the UI through a simple API. The frontend will provide a root subscription management page for adding URLs and displaying the current list.

## Rationale

- The stakeholder TechStack explicitly targets ASP.NET Core and Blazor WebAssembly.
- A backend API separates state management from the UI and supports future extensions.
- In-memory storage keeps the MVP simple, aligned with the project constitution and scope.
- Skipping feed fetching and parsing avoids unnecessary production complexity for the proof of concept.

## Alternatives Considered

- Pure frontend-only implementation: rejected because the architecture and future extension path benefit from a backend API.
- Adding persistence in MVP: rejected due to scope and the stakeholder requirement to keep MVP simple.
- Validating RSS/Atom feed contents in MVP: rejected to minimize feature creep and keep the initial implementation stable.

## Conclusion

The chosen architecture supports the MVP goals and preserves a clear upgrade path to Extended-MVP features such as feed refresh, item display, persistence, and richer error handling.
