using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details for the beneficiary in the transfer request. If beneficiary_id provided in the transfer request then beneficiary should be empty.</summary>
public class TransfersCreateRequestBeneficiary
{
    /// <summary>Additional information about the beneficiary.</summary>
    [JsonProperty("additional_info")]
    public TransfersCreateRequestBeneficiaryAdditionalInfo? AdditionalInfo { get; set; }

    /// <summary>Beneficiary's address details.</summary>
    [JsonProperty("address")]
    public TransfersCreateRequestBeneficiaryAddress? Address { get; set; }

    /// <summary>Beneficiary's bank account details where the payment will be credited.</summary>
    [JsonProperty("bank_details")]
    public TransfersCreateRequestBeneficiaryBankDetails? BankDetails { get; set; }

    /// <summary>Beneficiary's card details where the payment will be credited.</summary>
    [JsonProperty("card")]
    public TransfersCreateRequestBeneficiaryCard? Card { get; set; }

    /// <summary>Company name of the beneficiary.</summary>
    [JsonProperty("company_name")]
    public string? CompanyName { get; set; }

    /// <summary>beneficiary date of birth.</summary>
    [JsonProperty("date_of_birth")]
    public string? DateOfBirth { get; set; }

    /// <summary>Beneficiary's digital wallet details where the payment will be credited.</summary>
    [JsonProperty("digital_wallet")]
    public TransfersCreateRequestBeneficiaryDigitalWallet? DigitalWallet { get; set; }

    [JsonProperty("stablecoin_wallet")]
    public TransfersCreateRequestBeneficiaryStablecoinWallet? StablecoinWallet { get; set; }

    /// <summary>Entity type of the beneficiary.</summary>
    [JsonProperty("entity_type")]
    public string? EntityType { get; set; }

    /// <summary>First name of the beneficiary.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>Last name of the beneficiary.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    /// <summary>Type of the beneficiary, indicating the type of account or method through which the beneficiary receives funds. Possible values: <c>BANK_ACCOUNT</c>, <c>DIGITAL_WALLET</c>, <c>CARD</c>, <c>STABLECOIN_WALLET</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
