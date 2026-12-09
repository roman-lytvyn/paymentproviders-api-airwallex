using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Supplemental details providing richer context on the merchant and its brand. Learn more about merchant brand controls.</summary>
public class NonPciAdditionalMerchantInfo
{
    /// <summary>The unique identifier associated with the merchant category.</summary>
    [JsonProperty("merchant_brand_category_id")]
    public long? MerchantBrandCategoryId { get; set; }

    /// <summary>The unique identifier for the merchant brand.</summary>
    [JsonProperty("merchant_brand_id")]
    public string? MerchantBrandId { get; set; }

    /// <summary>The full legal or common name of the merchant.</summary>
    [JsonProperty("merchant_brand_name")]
    public string? MerchantBrandName { get; set; }

    /// <summary>The unique identifier associated with the merchant's sub-category.</summary>
    [JsonProperty("merchant_brand_subcategory_id")]
    public long? MerchantBrandSubcategoryId { get; set; }

    /// <summary>URL of the merchant's logo for display purposes.</summary>
    [JsonProperty("merchant_logo_url")]
    public string? MerchantLogoUrl { get; set; }
}
