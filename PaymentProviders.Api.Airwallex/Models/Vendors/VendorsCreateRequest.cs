using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Vendor Creation Payload.</summary>
public class VendorsCreateRequest
{
    /// <summary>Unique identifier for this request to ensure idempotency. To prevent accidental duplication, clients should generate a random UUID.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>External identifier for this vendor in your system.</summary>
    [JsonProperty("external_id")]
    public string? ExternalId { get; set; }

    /// <summary>Name of the vendor.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>List of unique identifiers of the legal entities associated with the vendor.</summary>
    [JsonProperty("legal_entity_ids")]
    public List<string>? LegalEntityIds { get; set; }

    /// <summary>Vendor status.</summary>
    /// <seealso cref="Status"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Sync status for an accounting system.</summary>
    /// <seealso cref="SyncStatus"/>
    [JsonProperty("sync_status")]
    public string? SyncStatus { get; set; }

    /// <summary>Email of the vendor owner.</summary>
    [JsonProperty("owner_email")]
    public string? OwnerEmail { get; set; }

    /// <summary>Business registration number of the vendor.</summary>
    [JsonProperty("business_registration_number")]
    public string? BusinessRegistrationNumber { get; set; }

    /// <summary>Business/legal name of the vendor.</summary>
    [JsonProperty("business_name")]
    public string? BusinessName { get; set; }

    /// <summary>Country code of the vendor (ISO 3166-1 alpha-2).</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Address.</summary>
    [JsonProperty("address")]
    public VendorsCreateRequestAddress? Address { get; set; }

    /// <summary>List of vendor contacts associated with the vendor.</summary>
    [JsonProperty("contacts")]
    public List<VendorsCreateRequestContactsItem>? Contacts { get; set; }

    /// <summary>List of file IDs to attach to the vendor. Upload each file with Upload a file first, setting <c>purpose</c> to <c>SPEND_ATTACHMENT</c>.</summary>
    [JsonProperty("attachments")]
    public List<string>? Attachments { get; set; }
}
