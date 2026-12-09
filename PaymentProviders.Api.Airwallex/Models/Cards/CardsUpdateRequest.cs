using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CardsUpdateRequest
{
    /// <summary>The IDs of additional cardholders to associate this card with. Only valid if <c>is_personalized</c> is <c>false</c>.</summary>
    [JsonProperty("additional_cardholder_ids")]
    public List<string>? AdditionalCardholderIds { get; set; }

    /// <summary>Contains alert configuration settings for the card.</summary>
    [JsonProperty("alert_settings")]
    public CardsUpdateRequestAlertSettings? AlertSettings { get; set; }

    /// <summary>Spend controls that determine the rules and restrictions to check for transaction authorizations.</summary>
    [JsonProperty("authorization_controls")]
    public CardsUpdateRequestAuthorizationControls? AuthorizationControls { get; set; }

    /// <summary>If provided, the card is automatically closed at the start of the specified day (00:00 GMT). The date must be in the format YYYY-MM-DD and must be at least 1 day and no more than 5 years after the update request is made. Set the field to null to clear the scheduled closure. If not provided, the current value is maintained.</summary>
    [JsonProperty("auto_close_date")]
    public string? AutoCloseDate { get; set; }

    /// <summary>Card status, Allowed values are <c>INACTIVE</c>, <c>ACTIVE</c>, <c>CLOSED</c>.</summary>
    [JsonProperty("card_status")]
    public string? CardStatus { get; set; }

    /// <summary>The unique identifier of the cardholder to associate this card with.</summary>
    [JsonProperty("cardholder_id")]
    public string? CardholderId { get; set; }

    /// <summary>A set of key-value pairs that can be attached to the Card. You can specify up to 20 keys, with key names up to 20 characters long and values up to 150 characters long.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>A nick name for the card.</summary>
    [JsonProperty("nick_name")]
    public string? NickName { get; set; }

    /// <summary>Optional purpose for card's usage when card <c>issueTo</c> value is <c>ORGANISATION</c>. Can be one of - <c>BUSINESS_EXPENSES</c>, <c>CLIENT_EXPENSES</c>, <c>MARKETING_EXPENSES</c>, <c>OFFICE_SUPPLIES</c>, <c>ONLINE_PURCHASING</c>, <c>OTHER</c>, <c>SUBSCRIPTIONS</c>, <c>TEAM_EXPENSES</c>, <c>TRAVEL_EXPENSES</c>. Default value is <c>BUSINESS_EXPENSES</c>.</summary>
    [JsonProperty("purpose")]
    public string? Purpose { get; set; }
}
