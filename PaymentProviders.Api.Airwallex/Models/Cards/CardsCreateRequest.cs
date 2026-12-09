using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CardsCreateRequest
{
    /// <summary>Set this to <c>true</c> to activate the physical card when it is created. This will enable use of the card while it’s being delivered to the cardholder. Virtual cards will always be activated upon creation.</summary>
    [JsonProperty("activate_on_issue")]
    public bool? ActivateOnIssue { get; set; }

    /// <summary>If provided, the card is automatically closed at the start of the specified day (00:00 GMT). The date must be in the format YYYY-MM-DD and must be at least 1 day and no more than 5 years after the card is created. If not provided, the card is not automatically closed and follows the standard expiry and reissue behavior.</summary>
    [JsonProperty("auto_close_date")]
    public string? AutoCloseDate { get; set; }

    /// <summary>The IDs of additional cardholders to associate this card with. Only valid if <c>is_personalized</c> is <c>false</c>.</summary>
    [JsonProperty("additional_cardholder_ids")]
    public List<string>? AdditionalCardholderIds { get; set; }

    /// <summary>Contains alert configuration settings for the card.</summary>
    [JsonProperty("alert_settings")]
    public CardsCreateRequestAlertSettings? AlertSettings { get; set; }

    /// <summary>Spend controls that determine the rules and restrictions to check for transaction authorizations.</summary>
    [JsonProperty("authorization_controls")]
    public CardsCreateRequestAuthorizationControls? AuthorizationControls { get; set; }

    /// <summary>Scheme for Issuance. Default <c>VISA</c>.</summary>
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    /// <summary>The unique identifier of the cardholder to associate this card with.</summary>
    [JsonProperty("cardholder_id")]
    public string? CardholderId { get; set; }

    /// <summary>Client data which will be stored against the card record in Airwallex.</summary>
    [JsonProperty("client_data")]
    public string? ClientData { get; set; }

    /// <summary>Full legal name of user requesting new card.</summary>
    [JsonProperty("created_by")]
    public string? CreatedBy { get; set; }

    /// <summary>Delivery detail of the card. Only available for physical cards.</summary>
    [JsonProperty("delivery_details")]
    public CardsCreateRequestDeliveryDetails? DeliveryDetails { get; set; }

    /// <summary>Form of the card - <c>PHYSICAL</c> or <c>VIRTUAL</c>.</summary>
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

    /// <summary>A nick name for the card.</summary>
    [JsonProperty("nick_name")]
    public string? NickName { get; set; }

    /// <summary>Notes that are to be stored against the card request (for client reference).</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }

    /// <summary>Optional postal address of physical card delivery. The card will be issued to the cardholder's postal address if this value is not set. The cardholder's address will be used instead if cardholder's postal address does not exist.</summary>
    [JsonProperty("postal_address")]
    public CardsCreateRequestPostalAddress? PostalAddress { get; set; }

    /// <summary>Card program.</summary>
    [JsonProperty("program")]
    public CardsCreateRequestProgram? Program { get; set; }

    /// <summary>Optional purpose for card's usage when card <c>issueTo</c> is <c>ORGANISATION</c>. Can be one of - <c>BUSINESS_EXPENSES</c>, <c>CLIENT_EXPENSES</c>, <c>MARKETING_EXPENSES</c>, <c>OFFICE_SUPPLIES</c>, <c>ONLINE_PURCHASING</c>, <c>OTHER</c>, <c>SUBSCRIPTIONS</c>, <c>TEAM_EXPENSES</c>, <c>TRAVEL_EXPENSES</c>. Default value is <c>BUSINESS_EXPENSES</c>.</summary>
    [JsonProperty("purpose")]
    public string? Purpose { get; set; }

    /// <summary>A unique request identifier specified by the client. Requests with the same request_id will be ignored. This allows requests to be replayed if client is unsure of the outcome, e.g. due to network issues, system failures, etc. Note: Can be non-UUID as long as it is unique between requests.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
