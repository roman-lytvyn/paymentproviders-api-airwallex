using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details for the payer in the transfer request. If payer_id provided in the transfer request then payer should be empty.</summary>
public class BatchTransfersAddItemsRequestItemsItemPayer
{
    /// <summary>Additional information about the payer.</summary>
    [JsonProperty("additional_info")]
    public BatchTransfersAddItemsRequestItemsItemPayerAdditionalInfo? AdditionalInfo { get; set; }

    /// <summary>Payer's address details.</summary>
    [JsonProperty("address")]
    public BatchTransfersAddItemsRequestItemsItemPayerAddress? Address { get; set; }

    /// <summary>Company name of the payer.</summary>
    [JsonProperty("company_name")]
    public string? CompanyName { get; set; }

    /// <summary>Payer's date of birth.</summary>
    [JsonProperty("date_of_birth")]
    public string? DateOfBirth { get; set; }

    /// <summary>Entity type of the payer.</summary>
    [JsonProperty("entity_type")]
    public string? EntityType { get; set; }

    /// <summary>First name of the payer.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>Last name of the payer.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }
}
