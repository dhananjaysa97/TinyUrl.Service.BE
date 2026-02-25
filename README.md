# TinyUrl Backend API

A high-performance URL shortening service built with .NET 10. This service handles URL redirection, link management, and click analytics.

# Technologies
* Framework: .NET 10 (Minimal APIs)
* Architecture: Clean Architecture (Core/Tool separation)
* Testing: xUnit, Moq, Microsoft.AspNetCore.Mvc.Testing
* Data: InMemory (easily swappable for SQL/Redis)

# Getting Started

# Prerequisites
* .NET 10 SDK
* Visual Studio 2022 or VS Code

### Run the API
1. Navigate to this directory:
   cd TinyUrl.Tool

2. Run the app
   dotnet run

# app runs at http://localhost:5243 - specified in launchSettings.json

3. Unit Tests
    dotnet test ../TinyUrl.Tests/TinyUrl.Tests.csproj

4. API Endpoints
    POST /api/Url/shorten - Create a tiny URL.
    GET /{code} - Redirect to the original long URL.
    GET /api/Url/{code}/stats-by-tiny - Get click counts.
    DELETE /api/Url/{code} - Remove a mapping.

