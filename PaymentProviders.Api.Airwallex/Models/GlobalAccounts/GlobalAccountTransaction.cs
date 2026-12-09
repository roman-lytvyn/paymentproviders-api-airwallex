using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class GlobalAccountTransaction
{
    /// <summary>Amount of the transaction in <c>transaction currency</c>.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The time of the transaction created.</summary>
    [JsonProperty("create_time")]
    public string? CreateTime { get; set; }

    /// <summary>Currency of the transaction (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Description of the transaction.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Fee amount of the transaction in <c>transaction currency</c>.</summary>
    [JsonProperty("fee_amount")]
    public decimal? FeeAmount { get; set; }

    /// <summary>Fee currency of the transaction (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("fee_currency")]
    public string? FeeCurrency { get; set; }

    /// <summary>Unique id of the transaction.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Payer country code of the transaction (2-letter ISO 3166-2 country code).</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("payer_country")]
    public string? PayerCountry { get; set; }

    /// <summary>Payer name of the transaction.</summary>
    [JsonProperty("payer_name")]
    public string? PayerName { get; set; }

    /// <summary>Status of the transaction.</summary>
    /// <seealso cref="GlobalAccountTransactionStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Type of the transaction.</summary>
    /// <seealso cref="GlobalAccountTransactionType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
