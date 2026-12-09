using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>SWIFT information.</summary>
public class BankAccountSwiftCode
{
    /// <summary>Financial account number.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>SWIFT code.</summary>
    [JsonProperty("swift_code")]
    public string? SwiftCode { get; set; }
}
