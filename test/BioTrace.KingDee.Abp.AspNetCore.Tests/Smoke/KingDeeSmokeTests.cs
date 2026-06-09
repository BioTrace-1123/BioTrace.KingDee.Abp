using System.Text.Json;
using BioTrace.KingDee.Abp.KingDee;
using BioTrace.KingDee.Abp.KingDee.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;
using Volo.Abp.Timing;
using Xunit;

namespace BioTrace.KingDee.Abp.Smoke;

[Trait("Category", "Smoke")]
public class KingDeeSmokeTests
{
    [Fact]
    public async Task Should_ExecuteBillQuery_Material_happy_path()
    {
        var skip = KingDeeSmokeSettings.GetSkipReason();
        if (skip != null)
        {
            return;
        }

        var client = CreateClient();
        var response = await client.ExecuteBillQueryAsync(new KingDeeBillQueryRequest
        {
            FormId = "BD_MATERIAL",
            FieldKeys = "FNumber,FName",
            TopRowCount = 1,
            Limit = 1
        });

        response.ShouldNotBeNullOrWhiteSpace();
        using var doc = JsonDocument.Parse(response);
        doc.RootElement.ValueKind.ShouldBeOneOf(JsonValueKind.Array, JsonValueKind.Object);
    }

    private static KingDeeApiClient CreateClient()
    {
        var settings = KingDeeSmokeSettings.BuildConnectionSettings();
        var httpClient = new HttpClient
        {
            BaseAddress = new Uri(settings.ServerUrl),
            Timeout = TimeSpan.FromMinutes(2)
        };

        var sessionCache = new KingDeeSessionCache(new MemoryCache(new MemoryCacheOptions()), new Clock());
        var auth = new KingDeeAuthenticationService(
            httpClient,
            settings,
            sessionCache,
            NullLogger<KingDeeAuthenticationService>.Instance,
            new Clock());

        return new KingDeeApiClient(
            httpClient,
            settings,
            auth,
            NullLogger<KingDeeApiClient>.Instance,
            new Clock());
    }

    private sealed class Clock : IClock
    {
        public DateTime Now => DateTime.UtcNow;
        public DateTimeKind Kind => DateTimeKind.Utc;
        public bool SupportsMultipleTimezone => false;
        public DateTime Normalize(DateTime dateTime) => dateTime;
        public DateTime ConvertToUserTime(DateTime clockNow) => clockNow;
        public DateTimeOffset ConvertToUserTime(DateTimeOffset clockNow) => clockNow;
        public DateTime ConvertToUtc(DateTime clockNow) => clockNow.ToUniversalTime();
    }
}
