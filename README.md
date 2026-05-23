# RSSFeedReader

This repository contains the MVP for RSS subscription management using a .NET 8 backend and a Blazor WebAssembly frontend.

## Local Run Instructions

1. Start the backend API:

```powershell
cd backend\RSSFeedReader.Api
dotnet run
```

The backend will listen on `http://localhost:5000` by default.

2. Start the frontend app:

```powershell
cd frontend\RSSFeedReader.UI
dotnet run
```

3. Open the frontend URL shown in the terminal and add a feed URL to verify that subscriptions appear instantly.

## Notes

- The backend stores subscriptions in memory only.
- Empty or whitespace-only feed URLs are rejected.
- The API base URL is configured in `frontend/RSSFeedReader.UI/wwwroot/appsettings.json`.
