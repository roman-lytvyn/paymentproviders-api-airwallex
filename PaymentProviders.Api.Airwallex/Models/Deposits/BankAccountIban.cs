using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>IBAN information.</summary>
public class BankAccountIban
{
    /// <summary>International Bank Account Number.</summary>
    [JsonProperty("iban")]
    public string? Iban { get; set; }
}
