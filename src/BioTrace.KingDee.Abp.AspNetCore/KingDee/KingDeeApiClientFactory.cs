using Microsoft.Extensions.Logging;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Timing;

namespace BioTrace.KingDee.Abp.KingDee;

public class KingDeeApiClientFactory : IKingDeeApiClientFactory, ITransientDependency
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IKingDeeConnectionResolver _connectionResolver;
    private readonly IKingDeeSessionCache _sessionCache;
    private readonly ILoggerFactory _loggerFactory;
    private readonly IClock _clock;

    public KingDeeApiClientFactory(
        IHttpClientFactory httpClientFactory,
        IKingDeeConnectionResolver connectionResolver,
        IKingDeeSessionCache sessionCache,
        ILoggerFactory loggerFactory,
        IClock clock)
    {
        _httpClientFactory = httpClientFactory;
        _connectionResolver = connectionResolver;
        _sessionCache = sessionCache;
        _loggerFactory = loggerFactory;
        _clock = clock;
    }

    public virtual async Task<IKingDeeApiClient> GetClientAsync(CancellationToken cancellationToken = default)
    {
        var settings = await _connectionResolver.ResolveAsync(cancellationToken);
        var httpClient = _httpClientFactory.CreateClient("KingDee.Api");

        var authService = new KingDeeAuthenticationService(
            httpClient,
            settings,
            _sessionCache,
            _loggerFactory.CreateLogger<KingDeeAuthenticationService>(),
            _clock);

        return new KingDeeApiClient(
            httpClient,
            settings,
            authService,
            _loggerFactory.CreateLogger<KingDeeApiClient>(),
            _clock);
    }
}
