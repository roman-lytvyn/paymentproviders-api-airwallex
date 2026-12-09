using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentIntentsUpdateRequestAdditionalInfoEnhancedSchemeDataProductsItem
{
    /// <summary>Merchant’s product identifier code. Maximum of 12 characters.</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>The UNSPSC Commodity Code for the product. Maximum of 12 characters.</summary>
    [JsonProperty("commodity_code")]
    public string? CommodityCode { get; set; }

    /// <summary>Product description. Maximum of 26 characters.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The discount amount for the product. This amount must be expressed in the original currency of the transaction.</summary>
    [JsonProperty("discount_amount")]
    public decimal? DiscountAmount { get; set; }

    /// <summary>Product quantity.</summary>
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    /// <summary>The tax rate percentage for the product. Should be less than 100, up to 2 decimal places.</summary>
    [JsonProperty("tax_percent")]
    public decimal? TaxPercent { get; set; }

    /// <summary>The total amount for the product. This amount must be expressed in the original currency of the transaction.</summary>
    [JsonProperty("total_amount")]
    public decimal? TotalAmount { get; set; }

    /// <summary>The total amount of tax for the product. This amount must be expressed in the original currency of the transaction.</summary>
    [JsonProperty("total_tax_amount")]
    public decimal? TotalTaxAmount { get; set; }

    /// <summary>The unit of measure code used for the product. Maximum of 12 characters.</summary>
    [JsonProperty("unit")]
    public string? Unit { get; set; }

    /// <summary>Product unit price. This amount must be expressed in the original currency of the transaction.</summary>
    [JsonProperty("unit_price")]
    public decimal? UnitPrice { get; set; }
}
