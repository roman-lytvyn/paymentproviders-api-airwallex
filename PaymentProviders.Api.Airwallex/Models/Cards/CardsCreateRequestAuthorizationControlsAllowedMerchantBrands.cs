using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Allowed Merchant Brands rules for transactions. Please note if this field is absent from request payload, then transactions from all merchant brands will be allowed.</summary>
public class CardsCreateRequestAuthorizationControlsAllowedMerchantBrands
{
    /// <summary>Allowed Merchant Brands Categories for transactions. These must be provided using the codes defined in the Merchant Brands Controls product page. Please note if this field is absent from request payload, or has a value of <c>null</c> or empty array <c>[]</c>, then transactions from all merchant brand categories will be allowed.</summary>
    [JsonProperty("categories")]
    public List<string>? Categories { get; set; }

    /// <summary>Allowed Merchant Brand identifiers for transactions. Please note if this field is absent from request payload, or has a value of <c>null</c> or empty array <c>[]</c>, then transactions from all merchant brand ids will be allowed. You can search for Merchant Brands ids using the Merchant Brands API.</summary>
    [JsonProperty("ids")]
    public List<string>? Ids { get; set; }

    /// <summary>Allowed Merchant Brands Subcategories for transactions. These must be provided using the codes defined in the Merchant Brands Controls product page. Please note if this field is absent from request payload, or has a value of <c>null</c> or empty array <c>[]</c>, then transactions from all merchant brand subcategories will be allowed.</summary>
    [JsonProperty("subcategories")]
    public List<string>? Subcategories { get; set; }
}
