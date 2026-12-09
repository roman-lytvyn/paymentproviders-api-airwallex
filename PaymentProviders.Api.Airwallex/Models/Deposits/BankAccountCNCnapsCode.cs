using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>China cnaps code information.</summary>
public class BankAccountCNCnapsCode
{
    /// <summary>Financial account number.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Cnaps code.</summary>
    [JsonProperty("cnaps_code")]
    public string? CnapsCode { get; set; }
}
