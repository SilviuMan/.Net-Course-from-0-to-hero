using CleverShop.Api.Models;

namespace CleverShop.Api.Services
{
    public interface ICatalogService
    {
        Task<IReadOnlyList<ProductSummaryDto>> GetProductsAsync(
            string? search,
            int page,
            int pageSize,
            CancellationToken ct);

        Task<ProductSummaryDto?> GetByIdAsync(Guid id, CancellationToken ct);
    }

}
