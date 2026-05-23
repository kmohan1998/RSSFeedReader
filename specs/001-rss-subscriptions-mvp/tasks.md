# Tasks: RSS Subscription Management (MVP)

**Input**: Design documents from `/specs/001-rss-subscriptions-mvp/`

**Prerequisites**: `plan.md`, `spec.md`, `research.md`, `data-model.md`, `quickstart.md`, `contracts/api-contract.md`

## Phase 1: Setup (Shared Infrastructure)

- [ ] T001 Create backend project scaffold in `backend/RSSFeedReader.Api/`
- [ ] T002 Create frontend Blazor WebAssembly project scaffold in `frontend/RSSFeedReader.UI/`
- [ ] T003 [P] Add `backend/RSSFeedReader.Api/Properties/launchSettings.json` for backend localhost port configuration
- [ ] T004 [P] Add `frontend/RSSFeedReader.UI/wwwroot/appsettings.json` with `ApiBaseUrl` pointing to the backend API
- [ ] T005 [P] Create `backend/RSSFeedReader.Api/Program.cs` with service registration and CORS policy allowing the frontend origin
- [ ] T006 [P] Create `frontend/RSSFeedReader.UI/Program.cs` with HttpClient configured from `ApiBaseUrl`

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Build the shared core API contract and structure that all user stories depend on.

- [ ] T007 Create `specs/001-rss-subscriptions-mvp/contracts/api-contract.md` to document the backend API contract
- [ ] T008 [P] Create `specs/001-rss-subscriptions-mvp/data-model.md` describing the `Subscription` entity and in-memory storage model
- [ ] T009 Create `backend/RSSFeedReader.Api/Models/Subscription.cs` with a required `Url` property and optional `AddedAt` timestamp
- [ ] T010 Create `backend/RSSFeedReader.Api/Services/SubscriptionService.cs` exposing methods to add subscriptions and retrieve the current list
- [ ] T011 Create `backend/RSSFeedReader.Api/Controllers/SubscriptionsController.cs` with GET `/api/subscriptions` and POST `/api/subscriptions`
- [ ] T012 [P] Add request validation in `SubscriptionsController.cs` to reject empty or whitespace-only URLs with `400 Bad Request`
- [ ] T013 Create `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor` as the single root page for subscription management
- [ ] T014 Create `frontend/RSSFeedReader.UI/Shared/MainLayout.razor` or update the existing layout to host the root page if needed

## Phase 3: User Story 1 - Add a feed subscription (Priority: P1)

**Goal**: Allow the user to paste a feed URL and add it to the subscription list.

**Independent Test**: Submit a non-empty URL and verify it appears in the displayed list.

- [ ] T015 [US1] Implement the subscription input field and Add button in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [ ] T016 [US1] Implement frontend logic in `Subscriptions.razor` to POST the URL to `POST /api/subscriptions`
- [ ] T017 [US1] Implement backend response handling for successful subscription creation in `SubscriptionsController.cs`
- [ ] T018 [US1] Add frontend state management in `Subscriptions.razor` to refresh the displayed list after add succeeds
- [ ] T019 [US1] Add visible success or validation feedback when the user submits an empty or whitespace-only URL

## Phase 4: User Story 2 - View subscription list state (Priority: P2)

**Goal**: Display the current subscription list state and show an empty state when no subscriptions exist.

**Independent Test**: Open the app with no subscriptions, verify empty state, then add a subscription and verify the updated list.

- [ ] T020 [US2] Implement `GetSubscriptionsAsync` call in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [ ] T021 [US2] Render the subscription list in `Subscriptions.razor` using the returned array of subscription URLs
- [ ] T022 [US2] Display an empty state message when the subscription list is empty
- [ ] T023 [US2] Ensure the list preserves all previously added subscriptions for the current session

## Phase 5: Polish & Cross-Cutting Concerns

**Purpose**: Clean up UI, verify configuration, and ensure the MVP is stable.

- [ ] T024 [P] Add or update `README.md` with startup instructions for running backend and frontend locally
- [ ] T025 [P] Validate `frontend/RSSFeedReader.UI/wwwroot/appsettings.json` and `backend/RSSFeedReader.Api/launchSettings.json` use matching local ports
- [ ] T026 [P] Remove or disable any Blazor template demo pages that conflict with the root subscription page
- [ ] T027 [P] Run a clean build of both backend and frontend to verify there are no compile or route errors
- [ ] T028 [P] Update `specs/001-rss-subscriptions-mvp/quickstart.md` with the final local run and verification steps
- [ ] T029 [P] Review the implementation against `specs/001-rss-subscriptions-mvp/spec.md` and the constitution in `.specify/memory/constitution.md`

## Dependencies & Execution Order

### Phase Dependencies
- **Setup (Phase 1)**: No dependencies, can start immediately
- **Foundational (Phase 2)**: Depends on Setup completion and blocks user stories
- **User Story phases**: Depend on Foundational phase completion
- **Polish**: Depends on all user story work being complete

### Story Dependencies
- **User Story 1 (P1)**: Requires backend subscription API and frontend subscription page structure from Phase 2
- **User Story 2 (P2)**: Requires UI list rendering and subscription retrieval support from Phase 2

## Parallel Execution Examples

- Phase 1 tasks `T003`, `T004`, `T005`, and `T006` can be completed in parallel because they configure separate files.
- Phase 2 tasks `T009`, `T010`, `T011`, and `T013` can be worked on in parallel after setup.
- User story tasks `T015`, `T016`, `T018`, and `T020` can be executed in parallel if separate team members handle frontend input and backend integration.

## Independent Test Criteria

- **US1**: User can add a subscription URL and see it appear in the list immediately.
- **US2**: The app shows an empty state when there are no subscriptions and displays the current session subscriptions after adds.

## Suggested MVP Scope

Complete `Phase 1` through `Phase 4` and validate user story `US1` first. `Phase 5` is final verification and clean-up.
