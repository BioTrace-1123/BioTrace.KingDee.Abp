namespace BioTrace.KingDee.Abp.KingDee;

public interface IKingDeeSessionCache
{
    Task<KingDeeToken?> GetTokenAsync(string key);

    Task SetSessionAsync(string key, KingDeeToken token, TimeSpan slidingExpiration, TimeSpan absoluteExpiration);

    Task RemoveTokenAsync(string key);
}
