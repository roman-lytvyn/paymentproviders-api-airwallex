using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The order information. Applicable when Payment Dispute stage is <c>RFI</c>.</summary>
public class PaymentDisputesChallengeRequestOrderInfo
{
    /// <summary>Time at which this order was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The order unique identifier.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The invoice number of order.</summary>
    [JsonProperty("invoice_number")]
    public string? InvoiceNumber { get; set; }

    /// <summary>The products of order.</summary>
    [JsonProperty("products")]
    public List<PaymentDisputesChallengeRequestOrderInfoProductsItem>? Products { get; set; }

    /// <summary>The total amount of order. Please refer to supported currencies for supported minor units.</summary>
    [JsonProperty("total_amount")]
    public decimal? TotalAmount { get; set; }

    /// <summary>The currency of total amount in 3-letter ISO 4217 currency code. Please refer to supported currencies.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("total_currency")]
    public string? TotalCurrency { get; set; }
}
