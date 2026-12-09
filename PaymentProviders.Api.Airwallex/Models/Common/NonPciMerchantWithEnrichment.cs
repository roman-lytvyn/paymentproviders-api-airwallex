using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details about the merchant where the transaction occurred, including enriched brand information.</summary>
public class NonPciMerchantWithEnrichment
{
    /// <summary>Supplemental details providing richer context on the merchant and its brand. Learn more about merchant brand controls.</summary>
    [JsonProperty("additional_merchant_info")]
    public NonPciAdditionalMerchantInfo? AdditionalMerchantInfo { get; set; }

    /// <summary>The Merchant Category Code (MCC).</summary>
    [JsonProperty("category_code")]
    public string? CategoryCode { get; set; }

    /// <summary>The city of the merchant.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>The country of the merchant.</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>Unique identifier for the merchant.</summary>
    [JsonProperty("identifier")]
    public string? Identifier { get; set; }

    /// <summary>The short name of the merchant.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The postal code of the merchant.</summary>
    [JsonProperty("postcode")]
    public string? Postcode { get; set; }

    /// <summary>The state or province of the merchant.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }
}
