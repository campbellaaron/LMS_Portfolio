using LMS.Web.Client.Auth;
using LMS.Web.Client.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://localhost:7254") });

// 1. EXISTING: Your Storage Service
builder.Services.AddScoped<ILocalStorageService, LocalStorageService>();

// 2. NEW: Register the Authorization System (Fixes the "PolicyProvider" crash)
builder.Services.AddAuthorizationCore();

// 3. NEW: Register the Authentication State (Allows AuthorizeView to work)
builder.Services.AddCascadingAuthenticationState();

// 4. NEW: Register YOUR Custom Brain (Connects Login logic to the App)
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();

// -------------------------

await builder.Build().RunAsync();