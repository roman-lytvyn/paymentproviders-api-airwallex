using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Purchase order related to this Payment Intent.</summary>
public class PaymentAcceptancePurchaseOrder
{
    /// <summary>Discount used by the customer.</summary>
    [JsonProperty("discount")]
    public Discount? Discount { get; set; }

    /// <summary>The total amount from all foreign retailers in a marketplace transaction. Must be greater than or equal to 0 and less than or equal to the payment intent amount.</summary>
    [JsonProperty("foreign_retailer_amount")]
    public decimal? ForeignRetailerAmount { get; set; }

    /// <summary>Product list.</summary>
    [JsonProperty("products")]
    public List<Product>? Products { get; set; }

    /// <summary>Seller list.</summary>
    [JsonProperty("sellers")]
    public List<Seller>? Sellers { get; set; }

    /// <summary>Shipping information.</summary>
    [JsonProperty("shipping")]
    public PaymentAcceptanceShipping? Shipping { get; set; }

    /// <summary>Surcharge Information.</summary>
    [JsonProperty("surcharge")]
    public SurchargeRes? Surcharge { get; set; }

    /// <summary>Tip information.</summary>
    [JsonProperty("tip")]
    public Tip? Tip { get; set; }

    /// <summary>Industry category of the order. Maximum of 128 characters.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
