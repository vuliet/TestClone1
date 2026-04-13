using TestClone1.Models;

namespace TestClone1.Resolver
{
    public interface ITenantResolver
    {
        Task<Tenant?> ResolveAsync(string host);
        Task InvalidateCacheAsync(string host);
    }
}
