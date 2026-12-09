using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the recipient for this account funding transaction.</summary>
public class PaymentIntentsCreateRequestAdditionalInfoAccountFundingDataRecipient
{
    /// <summary>Account number of the recipient receiving funds. If you are funding a card, provide the first six digits and last four digits of the card number (e.g., "411111xxxxxxxx1111").</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Address of the recipient.</summary>
    [JsonProperty("address")]
    public PaymentIntentsCreateRequestAdditionalInfoAccountFundingDataRecipientAddress? Address { get; set; }

    /// <summary>First name of the recipient.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>Last name of the recipient.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    /// <summary>Middle name of the recipient.</summary>
    [JsonProperty("middle_name")]
    public string? MiddleName { get; set; }
}
