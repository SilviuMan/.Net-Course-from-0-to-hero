namespace CleverShop.Api.Options
{
    public sealed class StoreOptions
    {
        public const string SectionName = "Store";

        public string Name { get; set; } = "CleverShop";
        public string Currency { get; set; } = "USD";
        public string SupportEmail { get; set; } = "support@example.com";
    }

}
