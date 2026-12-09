using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the beneficiary.</summary>
public class PayoutsBeneficiary
{
    /// <summary>Additional information about the beneficiary.</summary>
    [JsonProperty("additional_info")]
    public BeneficiaryAdditionalInfo? AdditionalInfo { get; set; }

    /// <summary>Beneficiary's address details.</summary>
    [JsonProperty("address")]
    public BeneficiaryAddress? Address { get; set; }

    /// <summary>Beneficiary's bank account details where the payment will be credited.</summary>
    [JsonProperty("bank_details")]
    public BankDetails? BankDetails { get; set; }

    /// <summary>Beneficiary's card details where the payment will be credited.</summary>
    [JsonProperty("card")]
    public PayoutsCard? Card { get; set; }

    /// <summary>Company name of the beneficiary.</summary>
    [JsonProperty("company_name")]
    public string? CompanyName { get; set; }

    /// <summary>beneficiary date of birth.</summary>
    [JsonProperty("date_of_birth")]
    public string? DateOfBirth { get; set; }

    /// <summary>Beneficiary's digital wallet details where the payment will be credited.</summary>
    [JsonProperty("digital_wallet")]
    public DigitalWallet? DigitalWallet { get; set; }

    /// <summary>Entity type of the beneficiary.</summary>
    [JsonProperty("entity_type")]
    public string? EntityType { get; set; }

    /// <summary>First name of the beneficiary.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>Last name of the beneficiary.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    /// <summary>Beneficiary's stablecoin wallet details where the payment will be credited.</summary>
    [JsonProperty("stablecoin_wallet")]
    public StablecoinWallet? StablecoinWallet { get; set; }

    /// <summary>Type of the beneficiary, indicating the type of account or method through which the beneficiary receives funds.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
