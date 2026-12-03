# TaskFlowSuite (.NET 11) — Full-Stack .NET MAUI Blazor Hybrid + Blazor Web + ASP.NET Core API

Upgraded to **.NET 11 (`net11.0`)** and **C# 15**, sharing **100% of UI Razor components, DTOs, validation, state management, and HTTP client logic** across:
- **Android** (.NET MAUI Blazor Hybrid on `net11.0-android`)
- **iOS** (.NET MAUI Blazor Hybrid on `net11.0-ios`)
- **Windows** (.NET MAUI Blazor Hybrid on `net11.0-windows10.0.19041.0`)
- **macOS** (.NET MAUI Blazor Hybrid on `net11.0-maccatalyst`)
- **Web** (ASP.NET Core 11 Blazor Web App)
- **Backend REST API** (ASP.NET Core 11 Minimal API + EF Core 11 SQLite + JWT Auth)

## Prerequisites
- [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0)
- .NET MAUI Workload:
  ```bash
  dotnet workload install maui
  ```

## Quick Start

### 1. Run the Backend API
```bash
dotnet run --project src/TaskFlowSuite.Api/TaskFlowSuite.Api.csproj
```
- **Demo Email:** `demo@taskflow.dev`
- **Demo Password:** `Demo123!`

### 2. Run the Blazor Web App
```bash
dotnet run --project src/TaskFlowSuite.Web/TaskFlowSuite.Web.csproj
```

### 3. Run the .NET MAUI Blazor Hybrid App
```bash
# Windows
dotnet build src/TaskFlowSuite.Maui/TaskFlowSuite.Maui.csproj -t:Run -f net11.0-windows10.0.19041.0

# Android Emulator
dotnet build src/TaskFlowSuite.Maui/TaskFlowSuite.Maui.csproj -t:Run -f net11.0-android
```
