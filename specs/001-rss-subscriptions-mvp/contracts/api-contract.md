# API Contract: RSS Subscription Management (MVP)

## Base URL

`/api/`

## Endpoints

### GET /api/subscriptions

Returns the current list of subscriptions stored in memory for the session.

Response:

```json
[
  {
    "url": "https://example.com/feed"
  }
]
```

### POST /api/subscriptions

Adds a new subscription URL to the in-memory list.

Request body:

```json
{
  "url": "https://example.com/feed"
}
```

Response:

- `201 Created` with the created subscription object on success.
- `400 Bad Request` when the URL field is missing, empty, or whitespace only.

Response body on success:

```json
{
  "url": "https://example.com/feed"
}
```

## Notes

- The API accepts any non-empty string as the URL. RSS/Atom format validation is intentionally out of scope for MVP.
- The list is stored in memory and cleared when the app restarts.
