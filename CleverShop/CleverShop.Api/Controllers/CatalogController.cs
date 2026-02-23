using CleverShop.Api.Options;
using CleverShop.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace CleverShop.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class CatalogController : ControllerBase
    {
        private readonly ICatalogService _catalogService;
        private readonly ILogger<CatalogController> _logger;
        private readonly CatalogOptions _catalogOptions;

        public CatalogController(
            ICatalogService catalogService,
            ILogger<CatalogController> logger,
            IOptions<CatalogOptions> catalogOptions)
        {
            _catalogService = catalogService;
            _logger = logger;
            _catalogOptions = catalogOptions.Value;
        }

        // GET /api/catalog/products?search=mouse&page=1&pageSize=2
        [HttpGet("products")]
        public async Task<IActionResult> GetProducts(
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int? pageSize = null,
            CancellationToken ct = default)
        {
            if (page <= 0)
                return BadRequest("Page must be greater than 0.");

            var effectivePageSize = pageSize ?? _catalogOptions.DefaultPageSize;
            effectivePageSize = Math.Min(effectivePageSize, _catalogOptions.MaxPageSize);

            _logger.LogInformation(
                "GET products Search={Search} Page={Page} PageSize={PageSize}",
                search, page, effectivePageSize);

            var items = await _catalogService.GetProductsAsync(search, page, effectivePageSize, ct);

            return Ok(items);
        }

        // GET /api/catalog/products/{id}
        [HttpGet("products/{id:guid}")]
        public async Task<IActionResult> GetProductById(Guid id, CancellationToken ct = default)
        {
            var item = await _catalogService.GetByIdAsync(id, ct);

            if (item is null)
            {
                _logger.LogWarning("Product not found ProductId={ProductId}", id);
                return NotFound();
            }

            return Ok(item);
        }
    }

}
