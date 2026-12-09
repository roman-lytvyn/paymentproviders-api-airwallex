using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>An authorization from shopper to merchant to debit payments from their bank account.</summary>
public class PaymentAcceptanceMandate
{
    /// <summary>The time at which shopper accepts the mandate.</summary>
    [JsonProperty("accepted_at")]
    public string? AcceptedAt { get; set; }

    /// <summary>BACS Direct Debit mandate information.</summary>
    [JsonProperty("bacs_direct_debit")]
    public BacsDirectDebitMandate? BacsDirectDebit { get; set; }

    /// <summary>SEPA Direct Debit mandate information.</summary>
    [JsonProperty("sepa_direct_debit")]
    public SepaDirectDebitMandate? SepaDirectDebit { get; set; }

    /// <summary>The payment method type of the mandate. Can be <c>ach_direct_debit</c>, <c>bacs_direct_debit</c>, <c>becs_direct_debit</c>, <c>sepa_direct_debit</c>, <c>eft_direct_debit</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The version of the mandate.</summary>
    [JsonProperty("version")]
    public string? Version { get; set; }
}
