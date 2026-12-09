using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>SEPA Direct Debit mandate information.</summary>
public class SepaDirectDebitMandate
{
    /// <summary>A unique number used to identify a business paying or receiving money through a SEPA Direct Debit transaction.</summary>
    [JsonProperty("creditor_identifier")]
    public string? CreditorIdentifier { get; set; }

    /// <summary>Reference of the Direct Debit mandate.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }
}
