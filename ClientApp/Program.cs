// ============================================================================
// COPILOT-OPTIMIZED: ClientApp Bootstrap Configuration
// ============================================================================
// 
// KEY COPILOT CONTRIBUTIONS:
// 
// 1. DEPENDENCY INJECTION SETUP FOR CACHING
//    Line: builder.Services.AddScoped<ProductCacheService>()
//    - Copilot suggested registering ProductCacheService in DI container
//    - Impact: Enables automatic injection into Razor components
//    - Efficiency: Reduces boilerplate code for service instantiation
// 
// 2. SERVICE LIFETIME OPTIMIZATION
//    - Used AddScoped (not AddSingleton) for caching service
//    - Copilot reasoning: Each user session gets own cache instance
//    - Benefit: Prevents cache pollution across different sessions
//    - Memory: Caches disposed automatically with component lifecycle
// 
// 3. HTTP CLIENT CONFIGURATION
//    - BaseAddress setup enables relative URLs in components
//    - Copilot tip: Use "/api/productlist" instead of full URL
//    - Improves readability and maintainability
// ============================================================================

using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ClientApp;
using ClientApp.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// *** COPILOT ADDITION: Client-Side Caching Service Registration ***
// Enables ProductCacheService dependency injection in components
// Scoped lifetime ensures each component instance has its own cache
builder.Services.AddScoped<ProductCacheService>();

await builder.Build().RunAsync();
