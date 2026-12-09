using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationGaDeposit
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

    /// <summary>Type of the transaction, can be one of: <c>DEBIT</c>, <c>CREDIT</c>.</summary>
    [JsonProperty("deposit_type")]
    public string? DepositType { get; set; }

    /// <summary>Fee amount of the transaction in transaction currency.</summary>
    [JsonProperty("fee_amount")]
    public decimal? FeeAmount { get; set; }

    /// <summary>Fee currency of the transaction (3-letter ISO-4217 code).</summary>
    [JsonProperty("fee_currency")]
    public SimulationCurrency? FeeCurrency { get; set; }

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

    /// <summary>Description of the transaction.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>The statement reference of this deposit.</summary>
    [JsonProperty("statement_ref")]
    public string? StatementRef { get; set; }

    /// <summary>Status of the transaction.</summary>
    /// <seealso cref="SimulationGaDepositStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
