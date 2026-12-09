using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class DirectDebitOutMandate
{
    /// <summary>Time when the mandate was created in Airwallex.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Creditor who receives the direct debit payout under the mandate.</summary>
    [JsonProperty("creditor_name")]
    public string? CreditorName { get; set; }

    /// <summary>Currency supported by the mandate.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Debtor who pays the direct debit payout under the mandate.</summary>
    [JsonProperty("debtor_name")]
    public string? DebtorName { get; set; }

    /// <summary>The unique identifier of the Global Account with the mandate.</summary>
    [JsonProperty("global_account_id")]
    public string? GlobalAccountId { get; set; }

    /// <summary>The unique identifier of the mandate.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Payment scheme associated with the mandate.</summary>
    [JsonProperty("payment_scheme")]
    public string? PaymentScheme { get; set; }

    /// <summary>The time when the mandate was lodged, format should be “yyyy-MM-dd’T’HH:mm:ssXXX”.</summary>
    [JsonProperty("setup_time")]
    public string? SetupTime { get; set; }

    /// <summary>Status of the mandate, possible values should be <c>ACTIVE</c>, <c>CANCELLED</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
