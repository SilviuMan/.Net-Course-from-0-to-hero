using CleverShop.Api.Models;

namespace CleverShop.Api.Services
{
    public sealed class InMemoryCatalogService : ICatalogService
    {
        private readonly ILogger<InMemoryCatalogService> _logger;

        private readonly List<ProductSummaryDto> _products = new()
           {
               new(Guid.Parse("11111111-1111-1111-1111-111111111111"), "Keyboard", 49.99m, true),
               new(Guid.Parse("22222222-2222-2222-2222-222222222222"), "Mouse", 19.99m, true),
               new(Guid.Parse("33333333-3333-3333-3333-333333333333"), "Monitor", 199.99m, false),
               new(Guid.Parse("44444444-4444-4444-4444-444444444444"), "Headset", 89.99m, true),
               new(Guid.Parse("55555555-5555-5555-5555-555555555555"), "Webcam", 59.99m, true)
           };

        public InMemoryCatalogService(ILogger<InMemoryCatalogService> logger)
        {
            _logger = logger;
        }

        public Task<IReadOnlyList<ProductSummaryDto>> GetProductsAsync(
            string? search,
            int page,
            int pageSize,
            CancellationToken ct)
        {
            _logger.LogInformation(
                "Catalog query Search={Search} Page={Page} PageSize={PageSize}",
                search, page, pageSize);

            var query = _products.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p =>
                    p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            var skip = (page - 1) * pageSize;

            var result = query
                .Skip(skip)
                .Take(pageSize)
                .ToList();

            return Task.FromResult<IReadOnlyList<ProductSummaryDto>>(result);
        }

        public Task<ProductSummaryDto?> GetByIdAsync(Guid id, CancellationToken ct)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            return Task.FromResult(product);
        }
    }

}
