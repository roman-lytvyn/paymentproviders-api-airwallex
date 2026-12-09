using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class FeeRecord
{
    /// <summary>Exchange rate used for converting the fee currency into the settlement currency, if applicable.</summary>
    [JsonProperty("exchange_rate")]
    public decimal? ExchangeRate { get; set; }

    /// <summary>Three-letter ISO code for the fee.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("fee_currency")]
    public string? FeeCurrency { get; set; }

    /// <summary>Fee amount in the fee currency.</summary>
    [JsonProperty("fee_subtotal_amount")]
    public decimal? FeeSubtotalAmount { get; set; }

    /// <summary>Categorisation of fee types.</summary>
    [JsonProperty("fee_type")]
    public string? FeeType { get; set; }

    /// <summary>Timestamp of when the fee was incurred at.</summary>
    [JsonProperty("incurred_at")]
    public string? IncurredAt { get; set; }

    /// <summary>Unique identifier for the payment method used, such as card BIN and last 4 digits or Alipay and WeChat Pay unique identifiers.</summary>
    [JsonProperty("payment_method_number_or_id")]
    public string? PaymentMethodNumberOrId { get; set; }

    /// <summary>Three-letter ISO code for the settlement currency of the fee.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("settlement_currency")]
    public string? SettlementCurrency { get; set; }

    /// <summary>Fee amount in the settlement currency.</summary>
    [JsonProperty("settlement_subtotal_amount")]
    public decimal? SettlementSubtotalAmount { get; set; }

    /// <summary>Taxes associated with the fee in the settlement currency.</summary>
    [JsonProperty("settlement_tax_amount")]
    public decimal? SettlementTaxAmount { get; set; }

    /// <summary>Total amount of the fee after taxes are included, in the settlement currency.</summary>
    [JsonProperty("settlement_total_amount")]
    public decimal? SettlementTotalAmount { get; set; }

    /// <summary>Status of the source, for example: failed, success.</summary>
    [JsonProperty("source_status")]
    public string? SourceStatus { get; set; }
}
