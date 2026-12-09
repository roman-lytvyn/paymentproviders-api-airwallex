using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulatedDepositsCreateRequest
{
    /// <summary>Amount to deposit into global account.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Global account unique identifier.</summary>
    [JsonProperty("global_account_id")]
    public string? GlobalAccountId { get; set; }

    /// <summary>Name of the bank that the deposit is made from.</summary>
    [JsonProperty("payer_bankname")]
    public string? PayerBankname { get; set; }

    /// <summary>Payer country code of the transaction (2-letter ISO 3166-2 country code).</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("payer_country")]
    public string? PayerCountry { get; set; }

    /// <summary>Name of the payer making the deposit.</summary>
    [JsonProperty("payer_name")]
    public string? PayerName { get; set; }

    /// <summary>Description of the deposit.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>Custom statement reference for this deposit. If a statement reference is provided, please note that it needs to be unique.</summary>
    [JsonProperty("statement_ref")]
    public string? StatementRef { get; set; }

    /// <summary>Target next_status of this deposit. Default value is SETTLED.</summary>
    /// <seealso cref="SimulatedDepositsCreateRequestStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
