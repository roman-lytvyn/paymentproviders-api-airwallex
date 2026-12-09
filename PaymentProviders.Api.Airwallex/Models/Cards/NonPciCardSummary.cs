using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class NonPciCardSummary
{
    /// <summary>Unique Identifiers for additional cardholders.</summary>
    [JsonProperty("additional_cardholder_ids")]
    public List<string>? AdditionalCardholderIds { get; set; }

    /// <summary>Card Brand.</summary>
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    /// <summary>Unique Identifier for the card.</summary>
    [JsonProperty("card_id")]
    public string? CardId { get; set; }

    /// <summary>Masked card number.</summary>
    [JsonProperty("card_number")]
    public string? CardNumber { get; set; }

    /// <summary>Current card status, one of:</summary>
    /// <seealso cref="CardStatus"/>
    [JsonProperty("card_status")]
    public string? CardStatus { get; set; }

    /// <summary>Unique Identifier for the cardholder, if this is an employee card.</summary>
    [JsonProperty("cardholder_id")]
    public string? CardholderId { get; set; }

    /// <summary>Date card was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Nickname on the card.</summary>
    [JsonProperty("nick_name")]
    public string? NickName { get; set; }

    /// <summary>Last update time of the card.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
