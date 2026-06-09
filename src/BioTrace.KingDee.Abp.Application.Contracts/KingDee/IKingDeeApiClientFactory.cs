namespace BioTrace.KingDee.Abp.KingDee;

public interface IKingDeeApiClientFactory
{
    Task<IKingDeeApiClient> GetClientAsync(CancellationToken cancellationToken = default);
}
