using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class NonPciCard
{
    /// <summary>Set this to <c>true</c> to activate the physical card when it is created. This will enable use of the card while it’s being delivered to the cardholder. Virtual cards will always be activated upon creation.</summary>
    [JsonProperty("activate_on_issue")]
    public bool? ActivateOnIssue { get; set; }

    /// <summary>The date on which the card is automatically closed, at the start of that day (00:00 GMT). The date is in the format YYYY-MM-DD. Returns <c>null</c> if no automatic closure is scheduled.</summary>
    [JsonProperty("auto_close_date")]
    public string? AutoCloseDate { get; set; }

    /// <summary>The ID of additional cardholders of this card. Only valid if <c>is_personalized</c> is <c>false</c>.</summary>
    [JsonProperty("additional_cardholder_ids")]
    public List<string>? AdditionalCardholderIds { get; set; }

    /// <summary>Contains alert configuration settings for the card.</summary>
    [JsonProperty("alert_settings")]
    public NonPciAlertSettings? AlertSettings { get; set; }

    /// <summary>Contains information about all versions of a card. A version changes with change in PAN.</summary>
    [JsonProperty("all_card_versions")]
    public List<NonPciCardVersion>? AllCardVersions { get; set; }

    /// <summary>Spend controls that determine the rules and restrictions to check for transaction authorizations.</summary>
    [JsonProperty("authorization_controls")]
    public NonPciAuthorizationControls? AuthorizationControls { get; set; }

    /// <summary>Card Brand.</summary>
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    /// <summary>Unique Identifier for the card.</summary>
    [JsonProperty("card_id")]
    public string? CardId { get; set; }

    /// <summary>Masked card number.</summary>
    [JsonProperty("card_number")]
    public string? CardNumber { get; set; }

    /// <summary>Current card status. See Card Status for definitions.</summary>
    /// <seealso cref="CardStatus"/>
    [JsonProperty("card_status")]
    public string? CardStatus { get; set; }

    /// <summary>Current version of the card.</summary>
    [JsonProperty("card_version")]
    public long? CardVersion { get; set; }

    /// <summary>The unique identifier of the cardholder this card is associated with if it is an individual card.</summary>
    [JsonProperty("cardholder_id")]
    public string? CardholderId { get; set; }

    /// <summary>Client data which will be stored against the card record in Airwallex.</summary>
    [JsonProperty("client_data")]
    public string? ClientData { get; set; }

    /// <summary>Creation time of the card.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The creator of the card.</summary>
    [JsonProperty("created_by")]
    public string? CreatedBy { get; set; }

    /// <summary>Delivery detail of the card. Only available for physical cards.</summary>
    [JsonProperty("delivery_details")]
    public NonPciDeliveryDetails? DeliveryDetails { get; set; }

    /// <summary>Form of the card.</summary>
    /// <seealso cref="NonPciCardFormFactor"/>
    [JsonProperty("form_factor")]
    public string? FormFactor { get; set; }

    /// <summary>A unique identifier that links a card to its designated funding source. This unique identifier determines which funding source will be accessed for the deduction of funds during transactions. The <c>funding_source_id</c> can be retrieved from the client's account manager. If <c>funding_source_id</c> is not provided, the default funding source would be the account's wallet.</summary>
    [JsonProperty("funding_source_id")]
    public string? FundingSourceId { get; set; }

    /// <summary>Determines whether the card should be assigned to a singular individual or to the business with multiple cardholders who are authorized to use the card. Note - only personalized cards can be created as physical and added to digital wallet providers.</summary>
    [JsonProperty("is_personalized")]
    public bool? IsPersonalized { get; set; }

    /// <summary>A set of key-value pairs that can be attached to the Card. You can specify up to 20 keys, with key names up to 20 characters long and values up to 150 characters long.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Name to be printed on card.</summary>
    [JsonProperty("name_on_card")]
    public string? NameOnCard { get; set; }

    /// <summary>A nick name for the card.</summary>
    [JsonProperty("nick_name")]
    public string? NickName { get; set; }

    /// <summary>Notes that are to be stored against the card request (for client reference).</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }

    /// <summary>Optional postal address of physical card delivery.</summary>
    [JsonProperty("postal_address")]
    public NonPciAddress? PostalAddress { get; set; }

    /// <summary>Details of the primary contact of the card.</summary>
    [JsonProperty("primary_contact_details")]
    public NonPciPrimaryContactDetail? PrimaryContactDetails { get; set; }

    /// <summary>Card program.</summary>
    [JsonProperty("program")]
    public NonPciCardProgram? Program { get; set; }

    /// <summary>The purpose of the card's usage. Only available for expense cards.</summary>
    /// <seealso cref="NonPciCardPurpose"/>
    [JsonProperty("purpose")]
    public string? Purpose { get; set; }

    /// <summary>A unique request identifier specified by the client. Requests with the same request_id will be ignored. This allows requests to be replayed if client is unsure of the outcome, e.g. due to network issues, system failures, etc. Note: Can be non-UUID as long as it is unique between requests.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Last update time of the card.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
