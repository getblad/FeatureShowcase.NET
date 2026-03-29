using Microsoft.AspNetCore.Mvc;
using FeatureShowcase.Api;

var builder = WebApplication.CreateBuilder(args);

// =====================================================================
// OPENAPI — Built-in (.NET 9+) vs Swashbuckle (old)
// =====================================================================

// 1-new) Built-in OpenAPI: lightweight, no third-party package, doc only (no UI).
builder.Services.AddOpenApi();

// 1-old) Swashbuckle: third-party package for OpenAPI doc + Swagger UI.
builder.Services.AddSwaggerGen();

// =====================================================================
// NEW WAY registrations
// =====================================================================

// 2) Keyed services (.NET 8): two implementations resolved by key.
builder.Services.AddKeyedSingleton<IQuoteService, FunQuoteService>("fun");
builder.Services.AddKeyedSingleton<IQuoteService, SeriousQuoteService>("serious");

// 3) TimeProvider (.NET 8): injectable & testable abstraction.
builder.Services.AddSingleton(TimeProvider.System);

// 4) Primary constructor (C# 12): no boilerplate field/ctor.
builder.Services.AddSingleton(new GreetingService(prefix: "Hello"));

// 5) ValueTask cache: sync-fast-path avoids Task allocation.
builder.Services.AddSingleton<FastCacheService>();

// =====================================================================
// OLD WAY registrations (for comparison)
// =====================================================================

// 2-old) Factory pattern: resolve implementations via dictionary.
builder.Services.AddSingleton<QuoteServiceFactory>();

// 3-old) No TimeProvider — DateTime.UtcNow is used directly (see endpoint).

// 4-old) Traditional constructor + explicit field.
builder.Services.AddSingleton(new OldGreetingService(prefix: "Hello"));

// 5-old) Task<T> cache: Task.FromResult allocated even on cache hit.
builder.Services.AddSingleton<OldFastCacheService>();

var app = builder.Build();

app.MapGet("/demo", () => new
{
    info = "Each feature has a /new and /old endpoint for side-by-side comparison.",

    // --- OpenAPI: Built-in (.NET 9+) vs Swashbuckle ---
    OpenApi_New = "/openapi/v1.json (built-in, doc only, no UI)",
    OpenApi_Old_Doc = "/swagger/v1/swagger.json (Swashbuckle-generated)",
    OpenApi_Old_UI = "/swagger (Swagger UI — interactive, included in package)",

    // --- Keyed services (.NET 8) vs Factory pattern ---
    QuoteFun_New = "/new/quote/fun",
    QuoteFun_Old = "/old/quote/fun",
    QuoteSerious_New = "/new/quote/serious",
    QuoteSerious_Old = "/old/quote/serious",

    // --- TimeProvider (.NET 8) vs DateTime.UtcNow ---
    Time_New = "/new/time/now",
    Time_Old = "/old/time/now",

    // --- Primary constructor (C# 12) vs traditional ctor ---
    Greet_New = "/new/greet/Ada",
    Greet_Old = "/old/greet/Ada",

    // --- Extension members (C# 14) vs classic extension methods ---
    StringExt_New = "/new/string/demo",
    StringExt_Old = "/old/string/demo",

    // --- field keyword (C# 14) vs explicit backing field ---
    Person_New = "/new/person/demo?name=%20%20Ada%20%20",
    Person_Old = "/old/person/demo?name=%20%20Ada%20%20",

    // --- ValueTask vs Task<T> ---
    Cache_New = "/new/cache/abc",
    Cache_Old = "/old/cache/abc",
});

// =====================================================================
// OPENAPI — Built-in (.NET 9+) vs Swashbuckle (old)
// =====================================================================

// NEW: Built-in OpenAPI document endpoint — no third-party dependency.
// Serves the JSON doc only; pair with Scalar or similar for UI.
app.MapOpenApi("/openapi/v1.json");

// OLD: Swashbuckle middleware — generates its own OpenAPI doc AND ships a UI.
// Requires the Swashbuckle.AspNetCore NuGet package.
app.UseSwagger();    // serves /swagger/v1/swagger.json
app.UseSwaggerUI();  // serves /swagger (interactive Swagger UI)

// =====================================================================
// KEYED SERVICES — .NET 8 (new) vs Factory pattern (old)
// =====================================================================

// NEW: [FromKeyedServices] resolves the right implementation by key at DI level.
app.MapGet("/new/quote/fun", ([FromKeyedServices("fun")] IQuoteService svc) =>
    Results.Ok(new { way = "new", feature = "Keyed DI services (.NET 8)", kind = "fun", quote = svc.GetQuote() }));

app.MapGet("/new/quote/serious", ([FromKeyedServices("serious")] IQuoteService svc) =>
    Results.Ok(new { way = "new", feature = "Keyed DI services (.NET 8)", kind = "serious", quote = svc.GetQuote() }));

app.MapGet("/new/quote/{kind}", (string kind, IServiceProvider sp) =>
{
    var svc = sp.GetKeyedService<IQuoteService>(kind);
    return svc is null
        ? Results.NotFound(new { error = $"Unknown kind '{kind}'. Try: fun | serious" })
        : Results.Ok(new { way = "new", kind, quote = svc.GetQuote() });
});

// OLD: Manually resolve via a factory/dictionary — the pre-.NET 8 pattern.
app.MapGet("/old/quote/fun", (QuoteServiceFactory factory) =>
{
    var svc = factory.GetService("fun")!;
    return Results.Ok(new { way = "old", feature = "Factory pattern (pre-.NET 8)", kind = "fun", quote = svc.GetQuote() });
});

app.MapGet("/old/quote/serious", (QuoteServiceFactory factory) =>
{
    var svc = factory.GetService("serious")!;
    return Results.Ok(new { way = "old", feature = "Factory pattern (pre-.NET 8)", kind = "serious", quote = svc.GetQuote() });
});

app.MapGet("/old/quote/{kind}", (string kind, QuoteServiceFactory factory) =>
{
    var svc = factory.GetService(kind);
    return svc is null
        ? Results.NotFound(new { error = $"Unknown kind '{kind}'. Try: fun | serious" })
        : Results.Ok(new { way = "old", kind, quote = svc.GetQuote() });
});

// =====================================================================
// TIMEPROVIDER — .NET 8 (new) vs DateTime.UtcNow (old)
// =====================================================================

// NEW: Injectable TimeProvider — easy to mock/fake in tests.
app.MapGet("/new/time/now", (TimeProvider tp) =>
    Results.Ok(new { way = "new", feature = "TimeProvider (.NET 8)", utcNow = tp.GetUtcNow().ToString("O") }));

// OLD: DateTime.UtcNow is a static call — hard to fake in tests.
app.MapGet("/old/time/now", () =>
    Results.Ok(new { way = "old", feature = "DateTime.UtcNow (static, not testable)", utcNow = DateTime.UtcNow.ToString("O") }));

// =====================================================================
// PRIMARY CONSTRUCTOR — C# 12 (new) vs traditional ctor (old)
// =====================================================================

// NEW: Primary constructor captures `prefix` — no field declaration needed.
app.MapGet("/new/greet/{name}", (string name, GreetingService greeter) =>
    Results.Ok(new { way = "new", feature = "Primary constructor (C# 12)", message = greeter.Greet(name) }));

// OLD: Traditional constructor with explicit private readonly field.
app.MapGet("/old/greet/{name}", (string name, OldGreetingService greeter) =>
    Results.Ok(new { way = "old", feature = "Traditional constructor + field", message = greeter.Greet(name) }));

// =====================================================================
// EXTENSION MEMBERS — C# 14 (new) vs classic extension methods (old)
// =====================================================================

// NEW: C# 14 extension members — supports extension properties (not just methods).
app.MapGet("/new/string/demo", () =>
{
    var s = "  Hello, World  ";
    return Results.Ok(new
    {
        way = "new",
        feature = "Extension members (C# 14) — properties + methods",
        original = s,
        isBlank = s.IsBlank,       // extension property
        trimmed = s.Trimmed,       // extension property
        reversed = s.ReverseChars() // extension method
    });
});

// OLD: Classic extension methods with `this` — no extension properties possible.
app.MapGet("/old/string/demo", () =>
{
    var s = "  Hello, World  ";
    return Results.Ok(new
    {
        way = "old",
        feature = "Classic extension methods — methods only, no properties",
        original = s,
        isBlank = s.IsBlankOld(),       // must be a method call
        trimmed = s.TrimmedOld(),       // must be a method call
        reversed = s.ReverseCharsOld()
    });
});

// =====================================================================
// FIELD KEYWORD — C# 14 (new) vs explicit backing field (old)
// =====================================================================

// NEW: `field` keyword lets the setter reference the compiler-generated backing field.
app.MapGet("/new/person/demo", ([FromQuery] string? name) =>
{
    var p = new Person { Name = name ?? "  Jane  " };
    return Results.Ok(new { way = "new", feature = "field keyword (C# 14)", input = name, normalized = p.Name });
});

// OLD: Explicit private backing field declared manually.
app.MapGet("/old/person/demo", ([FromQuery] string? name) =>
{
    var p = new OldPerson { Name = name ?? "  Jane  " };
    return Results.Ok(new { way = "old", feature = "Explicit backing field", input = name, normalized = p.Name });
});

// =====================================================================
// VALUETASK — (new) vs Task<T> (old)
// =====================================================================

// NEW: ValueTask<T> avoids heap allocation on synchronous cache-hit path.
app.MapGet("/new/cache/{key}", async (string key, FastCacheService cache) =>
{
    var value = await cache.GetOrComputeAsync(key);
    return Results.Ok(new { way = "new", feature = "ValueTask<T> — no alloc on cache hit", key, value });
});

// OLD: Task<T> — Task.FromResult still allocates on cache hit.
app.MapGet("/old/cache/{key}", async (string key, OldFastCacheService cache) =>
{
    var value = await cache.GetOrComputeAsync(key);
    return Results.Ok(new { way = "old", feature = "Task<T> — allocates even on cache hit", key, value });
});

app.Run();

public partial class Program { }
