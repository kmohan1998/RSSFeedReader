# Quickstart: RSS Subscription Management (MVP)

## Goal

Run the local RSS subscription manager MVP and verify that users can add feed URLs and see the updated subscription list.

## Prerequisites

- .NET 8 SDK installed
- A modern browser
- Local development tools for ASP.NET Core and Blazor

## Intended Workflow

1. Create the backend project under `backend/RSSFeedReader.Api/`.
2. Create the frontend Blazor WebAssembly project under `frontend/RSSFeedReader.UI/`.
3. Configure the backend API origin and CORS policy to allow the frontend origin.
4. Configure `frontend/RSSFeedReader.UI/wwwroot/appsettings.json` with the backend API base URL.
5. Run the backend and frontend locally.

## Expected Commands

```powershell
cd backend/RSSFeedReader.Api
dotnet run
```

```powershell
cd frontend/RSSFeedReader.UI
dotnet run
```

After the frontend starts, open the displayed application URL in your browser. The default local HTTP URL is typically `http://localhost:5039`.

## Validation Steps

1. Open the frontend app in the browser.
2. Enter a non-empty feed URL in the subscription input field.
3. Click Add.
4. Confirm the URL appears immediately in the subscription list.
5. Refresh the browser and confirm the list is empty again, showing that state is stored in memory only.

## Notes

- If the frontend cannot reach the backend, verify that `appsettings.json` matches the backend port and that backend CORS allows the frontend origin.
- The MVP intentionally does not fetch or display feed content.
