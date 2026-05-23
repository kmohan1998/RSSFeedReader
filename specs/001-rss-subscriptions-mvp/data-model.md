# Data Model: RSS Subscription Management (MVP)

## Key Entity

- **Subscription**
  - `Url`: string (required, non-empty)
  - `AddedAt`: `DateTime` (optional, useful for future sorting or audit; not required for MVP)

## In-Memory State

The backend maintains a session-only collection of subscriptions:

- `List<Subscription>` or equivalent in-memory collection
- Exposed through a simple API to the frontend
- Reset when the application restarts

## Notes

- The model is intentionally minimal to keep the MVP focused on core subscription management.
- Future extension could add fields such as `Title`, `FeedId`, `IsActive`, or read/unread state, but those are out of scope for MVP.
