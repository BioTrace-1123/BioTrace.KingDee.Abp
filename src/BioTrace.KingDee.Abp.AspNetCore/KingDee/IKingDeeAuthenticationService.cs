namespace BioTrace.KingDee.Abp.KingDee;

public interface IKingDeeAuthenticationService
{
    Task<KingDeeToken> GetSessionAsync(CancellationToken cancellationToken = default);

    Task<KingDeeToken> RefreshSessionAsync(CancellationToken cancellationToken = default);

    Task InvalidateSessionCacheAsync(CancellationToken cancellationToken = default);
}
