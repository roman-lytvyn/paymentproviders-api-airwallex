using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>United States wire information.</summary>
public class BankAccountUSWire
{
    /// <summary>Financial account number.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Wire routing number.</summary>
    [JsonProperty("wire")]
    public string? Wire { get; set; }
}
