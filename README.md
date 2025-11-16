# FullStackApp — Copilot Integration Notes

This repository contains a sample full-stack app built with Blazor WebAssembly (`ClientApp`) and a minimal ASP.NET Core backend (`ServerApp`).

**Quick Start (PowerShell)**

```powershell
# Build and run the server
cd "FullStackApp\ServerApp"
dotnet build
dotnet run

# In a separate terminal, run the client
cd "FullStackApp\ClientApp"
dotnet run
```

**What Copilot Assisted With**

- **Integration code generation**: Implemented the API call logic in `ClientApp/Pages/FetchProducts.razor`:

  - Injected `HttpClient` and a small `ProductCacheService`.
  - Added `OnInitializedAsync` → `LoadProductsAsync()` flow, with cancellation token support and clear UI states (`isLoading`, `errorMessage`).

- **Debugging and fixes**:

  - Identified and fixed a missing `AddCors()` registration that caused the server to fail on startup with a DI error (ICorsService unresolved).
  - Fixed a client-side caching initialization bug (invalid `[]` literal) in `ClientApp/Services/ProductCacheService.cs`.
  - Resolved a JSON serialization/deserialization mismatch: the server originally used primary-constructor fields which were not serialized. Copilot guided converting these to standard POCO auto-properties so `System.Text.Json` serializes `Product` and nested `Category` properly.

- **JSON response structuring**:

  - Ensured `Product` and `Category` are POCOs with public properties so JSON serialization/deserialization works by default.
  - Added case-insensitive JSON options on the client when deserializing to be resilient to property naming differences.
  - Hardened the client deserializer to detect empty/non-JSON responses and report clearer errors instead of swallowing parsing problems.

- **Performance and reliability optimizations**:
  - Implemented a simple **client-side cache** (`ProductCacheService`) to avoid redundant API calls for a configurable duration.
  - Implemented **server-side caching** using `IMemoryCache` with sliding expiration to minimize repeated allocations and serialization.
  - Added timeout handling (30s cancellation) for HTTP requests to avoid hanging requests.

**Challenges Encountered**

- The server startup failed with: `Unable to resolve service for type 'ICorsService' while attempting to activate 'CorsMiddleware'` — caused by calling `UseCors()` before registering `AddCors()` (fixed by adding a default policy).

- The API endpoint name changed during iteration (`/api/products` vs `/api/productlist`) which caused the client to request the wrong URL. The client and server were aligned on `/api/productlist`.

**Files Changed / Added**

- `ClientApp/Pages/FetchProducts.razor` — API call logic, deserialization, error handling, UI state
- `ClientApp/Services/ProductCacheService.cs` — client-side caching service
- `ServerApp/Program.cs` — CORS registration, server-side caching, endpoint `/api/productlist`
- `README.md` — this file
- `.gitignore` files (root, `ServerApp`, `ClientApp`) — ignore common build artifacts