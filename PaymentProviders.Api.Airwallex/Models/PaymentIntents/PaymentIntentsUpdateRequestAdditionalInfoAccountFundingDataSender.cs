using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the sender for this account funding transaction.</summary>
public class PaymentIntentsUpdateRequestAdditionalInfoAccountFundingDataSender
{
    /// <summary>Address of the sender.</summary>
    [JsonProperty("address")]
    public PaymentIntentsUpdateRequestAdditionalInfoAccountFundingDataSenderAddress? Address { get; set; }

    /// <summary>The sender’s date of birth. Format: YYYY-MM-DD (e.g., "1989-07-15").</summary>
    [JsonProperty("date_of_birth")]
    public string? DateOfBirth { get; set; }

    /// <summary>First name of the sender.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>Last name of the sender.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    /// <summary>Middle name of the sender.</summary>
    [JsonProperty("middle_name")]
    public string? MiddleName { get; set; }
}
