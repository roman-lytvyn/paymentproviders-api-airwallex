using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Additional information about the payer.</summary>
public class BatchTransfersAddItemsRequestItemsItemPayerAdditionalInfo
{
    /// <summary>Business registration number.</summary>
    [JsonProperty("business_registration_number")]
    public string? BusinessRegistrationNumber { get; set; }

    /// <summary>Type of business as registered with the local government authority.</summary>
    [JsonProperty("business_registration_type")]
    public string? BusinessRegistrationType { get; set; }

    /// <summary>Unique identifier of the person in your company.</summary>
    [JsonProperty("external_id")]
    public string? ExternalId { get; set; }

    /// <summary>Personal email.</summary>
    [JsonProperty("personal_email")]
    public string? PersonalEmail { get; set; }

    /// <summary>Personal unique identifier number.</summary>
    [JsonProperty("personal_id_number")]
    public string? PersonalIdNumber { get; set; }
}
