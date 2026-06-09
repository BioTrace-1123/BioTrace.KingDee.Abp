namespace BioTrace.KingDee.Abp.KingDee;

public abstract class KingDeeFormAppServiceBase : AbpAppService
{
    protected IKingDeeApiClientFactory ClientFactory { get; }

    protected KingDeeFormAppServiceBase(IKingDeeApiClientFactory clientFactory)
    {
        ClientFactory = clientFactory;
    }

    protected virtual Task<IKingDeeApiClient> GetClientAsync(CancellationToken cancellationToken = default)
        => ClientFactory.GetClientAsync(cancellationToken);
}
