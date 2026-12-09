using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The payer of this transfer deposit.</summary>
public class DepositPayer
{
    /// <summary>The bank account of the payer.</summary>
    [JsonProperty("bank_account")]
    public DepositPayerBankAccount? BankAccount { get; set; }

    /// <summary>Country of the payer (2-letter ISO 3166-2 country code).</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>The digital wallet of the payer.</summary>
    [JsonProperty("digital_wallet")]
    public DepositPayerDigitalWallet? DigitalWallet { get; set; }

    /// <summary>The name of the payer.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The stablecoin wallet of the payer.</summary>
    [JsonProperty("stablecoin_wallet")]
    public DepositStablecoinWallet? StablecoinWallet { get; set; }
}
