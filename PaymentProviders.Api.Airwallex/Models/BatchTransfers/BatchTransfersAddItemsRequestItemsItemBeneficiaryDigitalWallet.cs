using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Beneficiary's digital wallet details where the payment will be credited.</summary>
public class BatchTransfersAddItemsRequestItemsItemBeneficiaryDigitalWallet
{
    /// <summary>Account holder name of the beneficiary’s digital wallet.</summary>
    [JsonProperty("account_name")]
    public string? AccountName { get; set; }

    /// <summary>Digital wallet country code (2-letter ISO 3166-2 country code).</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Account identifier type of the beneficiary’s digital wallet.</summary>
    [JsonProperty("id_type")]
    public string? IdType { get; set; }

    /// <summary>Account identifier value of the beneficiary’s digital wallet.</summary>
    [JsonProperty("id_value")]
    public string? IdValue { get; set; }

    /// <summary>Service provider of the beneficiary's digital wallet.</summary>
    [JsonProperty("provider")]
    public string? Provider { get; set; }
}
