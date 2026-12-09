using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Greate Britain sort code information.</summary>
public class BankAccountGBSortCode
{
    /// <summary>Financial account number.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Sort code.</summary>
    [JsonProperty("sort_code")]
    public string? SortCode { get; set; }
}
