namespace _6.DescuentoTransversal.Interface
{
    public interface IAwsParameterStoreService
    {
        Task<string> GetParameterCacheAsync(string parameterName);
        Task<string> GetParameterAsync(string parameterName, CancellationToken cancellationToken);
        Task PutParameterAsync(string parameterName, string value);
    }
}
