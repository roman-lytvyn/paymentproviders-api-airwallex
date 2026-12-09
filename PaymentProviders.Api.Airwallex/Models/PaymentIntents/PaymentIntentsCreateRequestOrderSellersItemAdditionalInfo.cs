using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The additional information of the seller in the merchant's system for risk analysis.</summary>
public class PaymentIntentsCreateRequestOrderSellersItemAdditionalInfo
{
    /// <summary>The timestamp of the latest address change. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    [JsonProperty("address_updated_at")]
    public string? AddressUpdatedAt { get; set; }

    /// <summary>The timestamp of the latest email change. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    [JsonProperty("email_updated_at")]
    public string? EmailUpdatedAt { get; set; }

    /// <summary>The timestamp of the latest password change. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    [JsonProperty("password_updated_at")]
    public string? PasswordUpdatedAt { get; set; }

    /// <summary>The timestamp of the latest change of product listing details. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    [JsonProperty("products_updated_at")]
    public string? ProductsUpdatedAt { get; set; }

    /// <summary>The sales summary of this seller during the last period.</summary>
    [JsonProperty("sales_summary")]
    public PaymentIntentsCreateRequestOrderSellersItemAdditionalInfoSalesSummary? SalesSummary { get; set; }
}
