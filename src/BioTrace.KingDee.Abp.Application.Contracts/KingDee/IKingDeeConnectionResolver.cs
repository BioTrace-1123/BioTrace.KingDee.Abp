namespace BioTrace.KingDee.Abp.KingDee;

public interface IKingDeeConnectionResolver
{
    Task<KingDeeConnectionSettings> ResolveAsync(CancellationToken cancellationToken = default);
}
