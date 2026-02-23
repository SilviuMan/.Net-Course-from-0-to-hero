using CleverShop.Api.Options;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace CleverShop.Api.Diagnostics
{
    public sealed class StoreConfigurationHealthCheck : IHealthCheck
    {
        private readonly IOptions<StoreOptions> _storeOptions;
        private readonly IOptions<CatalogOptions> _catalogOptions;

        public StoreConfigurationHealthCheck(
            IOptions<StoreOptions> storeOptions,
            IOptions<CatalogOptions> catalogOptions)
        {
            _storeOptions = storeOptions;
            _catalogOptions = catalogOptions;
        }

        public Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            var store = _storeOptions.Value;
            var catalog = _catalogOptions.Value;

            if (string.IsNullOrWhiteSpace(store.Name))
                return Task.FromResult(HealthCheckResult.Unhealthy("Store:Name is missing."));

            if (catalog.DefaultPageSize <= 0)
                return Task.FromResult(HealthCheckResult.Unhealthy("Catalog:DefaultPageSize must be > 0."));

            if (catalog.MaxPageSize < catalog.DefaultPageSize)
                return Task.FromResult(HealthCheckResult.Unhealthy("Catalog:MaxPageSize must be >= DefaultPageSize."));

            return Task.FromResult(HealthCheckResult.Healthy("Configuration is valid."));
        }
    }

}
