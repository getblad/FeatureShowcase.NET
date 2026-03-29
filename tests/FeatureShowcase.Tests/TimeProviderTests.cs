using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace FeatureShowcase.Tests;

public sealed class TimeProviderTests
{
    [Fact]
    public async Task TimeEndpoint_New_UsesInjectedTimeProvider()
    {
        var fake = new FakeTimeProvider();
        fake.SetUtcNow(new DateTimeOffset(2030, 01, 02, 03, 04, 05, TimeSpan.Zero));

        await using var app = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Replace the default TimeProvider.System registration.
                    services.AddSingleton<TimeProvider>(fake);
                });
            });

        var client = app.CreateClient();
        var payload = await client.GetFromJsonAsync<NowResponse>("/new/time/now");

        Assert.NotNull(payload);
        Assert.StartsWith("2030-01-02T03:04:05", payload!.utcNow);
    }

    [Fact]
    public async Task TimeEndpoint_Old_IgnoresInjectedTimeProvider()
    {
        // The old endpoint uses DateTime.UtcNow directly,
        // so injecting a fake TimeProvider has no effect.
        var fake = new FakeTimeProvider();
        fake.SetUtcNow(new DateTimeOffset(2030, 01, 02, 03, 04, 05, TimeSpan.Zero));

        await using var app = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    services.AddSingleton<TimeProvider>(fake);
                });
            });

        var client = app.CreateClient();
        var payload = await client.GetFromJsonAsync<NowResponse>("/old/time/now");

        Assert.NotNull(payload);
        // The old way returns the real time, NOT the fake — proving it's not testable.
        Assert.DoesNotMatch("2030-01-02T03:04:05.*", payload!.utcNow);
    }

    private sealed record NowResponse(string utcNow);
}
