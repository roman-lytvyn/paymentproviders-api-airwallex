using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Vendor representing an external supplier or service provider, used for managing accounts payable relationships, purchase orders, and bill payments.</summary>
public class Vendor
{
    /// <summary>Unique identifier of the vendor.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Unique identifiers of the legal entities associated with this vendor.</summary>
    [JsonProperty("legal_entity_ids")]
    public List<string>? LegalEntityIds { get; set; }

    /// <summary>Display name of the vendor.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Business/legal name of the vendor.</summary>
    [JsonProperty("business_name")]
    public string? BusinessName { get; set; }

    /// <summary>Country of the vendor, as an ISO 3166-1 alpha-2 country code.</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Address.</summary>
    [JsonProperty("address")]
    public SpendAddress? Address { get; set; }

    /// <summary>Vendor status.</summary>
    /// <seealso cref="Status"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Sync status for an accounting system.</summary>
    /// <seealso cref="SyncStatus"/>
    [JsonProperty("sync_status")]
    public string? SyncStatus { get; set; }

    /// <summary>Error message describing the sync failure reason, populated when the sync status is updated via the API. Null when no sync error has occurred.</summary>
    [JsonProperty("sync_error_message")]
    public string? SyncErrorMessage { get; set; }

    /// <summary>List of user emails who can approve the vendor.</summary>
    [JsonProperty("approvers")]
    public List<string>? Approvers { get; set; }

    /// <summary>Email of the internal owner responsible for managing this vendor.</summary>
    [JsonProperty("owner_email")]
    public string? OwnerEmail { get; set; }

    /// <summary>Business registration number of the vendor.</summary>
    [JsonProperty("business_registration_number")]
    public string? BusinessRegistrationNumber { get; set; }

    /// <summary>External identifier for this vendor in your system.</summary>
    [JsonProperty("external_id")]
    public string? ExternalId { get; set; }

    /// <summary>Contacts associated with this vendor.</summary>
    [JsonProperty("contacts")]
    public List<VendorContact>? Contacts { get; set; }

    /// <summary>List of file attachments associated with the vendor.</summary>
    [JsonProperty("attachments")]
    public List<Attachment>? Attachments { get; set; }

    /// <summary>List of comments associated with the vendor.</summary>
    [JsonProperty("comments")]
    public List<Comment>? Comments { get; set; }

    /// <summary>Timestamp for when the resource was created in ISO8601 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Timestamp for when the resource was updated in ISO8601 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
