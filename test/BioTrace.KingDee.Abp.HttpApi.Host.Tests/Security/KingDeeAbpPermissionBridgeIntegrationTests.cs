using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using BioTrace.KingDee.Abp.Fixtures;
using BioTrace.KingDee.Abp.Helpers;
using BioTrace.KingDee.Abp.KingDee;
using Shouldly;
using Xunit;

namespace BioTrace.KingDee.Abp.Security;

[Trait("Category", "Integration")]
public class KingDeeAbpPermissionBridgeIntegrationTests : IClassFixture<KingDeeAbpWebApplicationFactory>
{
    private readonly KingDeeAbpWebApplicationFactory _factory;

    public KingDeeAbpPermissionBridgeIntegrationTests(KingDeeAbpWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task T0_Unauthenticated_request_should_return_401()
    {
        await KingDeeAbpWebApplicationFactory.EnsurePostgresReadyAsync();

        var client = _factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/abp/kingdee/dynamic-form/execute-bill-query")
        {
            Content = JsonContent.Create(new KingDeeBillQueryInput
            {
                FormId = "BD_MATERIAL",
                FieldKeys = "FNumber,FName"
            })
        };

        var response = await client.SendAsync(request);
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task T1_Query_user_without_token_should_not_access_api()
    {
        await KingDeeAbpWebApplicationFactory.EnsurePostgresReadyAsync();

        var client = _factory.CreateClient();
        var tokenClient = new OpenIddictTokenClient(client);
        var token = await tokenClient.RequestPasswordTokenAsync("query");

        using var request = CreateAuthorizedRequest(
            HttpMethod.Post,
            "/api/abp/kingdee/dynamic-form/execute-bill-query",
            token);
        request.Content = JsonContent.Create(new KingDeeBillQueryInput
        {
            FormId = "BD_MATERIAL",
            FieldKeys = "FNumber,FName"
        });

        var response = await client.SendAsync(request);
        response.StatusCode.ShouldNotBe(HttpStatusCode.Unauthorized);
        response.StatusCode.ShouldNotBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task T2_Query_user_should_be_forbidden_to_save()
    {
        await KingDeeAbpWebApplicationFactory.EnsurePostgresReadyAsync();

        var client = _factory.CreateClient();
        var tokenClient = new OpenIddictTokenClient(client);
        var token = await tokenClient.RequestPasswordTokenAsync("query");

        using var request = CreateAuthorizedRequest(
            HttpMethod.Post,
            "/api/abp/kingdee/dynamic-form/save",
            token);
        request.Content = JsonContent.Create(new KingDeeFormOperationInput
        {
            FormId = "BD_MATERIAL",
            Data = "{}"
        });

        var response = await client.SendAsync(request);
        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task T3_Query_user_should_be_forbidden_to_push()
    {
        await KingDeeAbpWebApplicationFactory.EnsurePostgresReadyAsync();

        var client = _factory.CreateClient();
        var tokenClient = new OpenIddictTokenClient(client);
        var token = await tokenClient.RequestPasswordTokenAsync("query");

        using var request = CreateAuthorizedRequest(
            HttpMethod.Post,
            "/api/abp/kingdee/dynamic-form/push",
            token);
        request.Content = JsonContent.Create(new KingDeeFormOperationInput
        {
            FormId = "SAL_SaleOrder",
            Data = "{}"
        });

        var response = await client.SendAsync(request);
        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task T4_Query_user_should_be_forbidden_to_un_audit()
    {
        await KingDeeAbpWebApplicationFactory.EnsurePostgresReadyAsync();

        var client = _factory.CreateClient();
        var tokenClient = new OpenIddictTokenClient(client);
        var token = await tokenClient.RequestPasswordTokenAsync("query");

        using var request = CreateAuthorizedRequest(
            HttpMethod.Post,
            "/api/abp/kingdee/dynamic-form/un-audit",
            token);
        request.Content = JsonContent.Create(new KingDeeFormOperationInput
        {
            FormId = "SAL_SaleOrder",
            Data = "{}"
        });

        var response = await client.SendAsync(request);
        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    private static HttpRequestMessage CreateAuthorizedRequest(HttpMethod method, string path, string token)
    {
        var request = new HttpRequestMessage(method, path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return request;
    }
}
