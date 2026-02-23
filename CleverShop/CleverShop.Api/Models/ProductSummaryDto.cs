namespace CleverShop.Api.Models
{
    public sealed record ProductSummaryDto(Guid Id,
                                           string Name,
                                           decimal Price,
                                           bool InStock);

}
