using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Cards.ListAsync</c>.</summary>
public class CardsListOptions
{
    /// <summary>Current card status One of <c>PENDING</c>, <c>FAILED</c>, <c>INACTIVE</c>, <c>ACTIVE</c>, <c>LOST</c>, <c>STOLEN</c>, <c>CLOSED</c>, <c>BLOCKED</c>, <c>EXPIRED</c>.</summary>
    /// <seealso cref="CardStatus"/>
    public string? CardStatus { get; set; }

    /// <summary>The id of the cardholder for the card, if it is an employee card.</summary>
    public string? CardholderId { get; set; }

    /// <summary>Created_from_date in ISO8601 format (inclusive).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>Updated_from_date in ISO8601 format (inclusive).</summary>
    public string? FromUpdatedAt { get; set; }

    /// <summary>Will be used to return cards whose nickname exactly matches the value of this field.</summary>
    public string? NickName { get; set; }

    /// <summary>Page number, starts from 0.</summary>
    public long? PageNum { get; set; }

    /// <summary>Number of results per page, between 10 and 200. The default is 100.</summary>
    public long? PageSize { get; set; }

    /// <summary>Created_to_date in ISO8601 format (inclusive).</summary>
    public string? ToCreatedAt { get; set; }

    /// <summary>Updated_to_date in ISO8601 format (inclusive).</summary>
    public string? ToUpdatedAt { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("card_status", CardStatus)
            .Add("cardholder_id", CardholderId)
            .Add("from_created_at", FromCreatedAt)
            .Add("from_updated_at", FromUpdatedAt)
            .Add("nick_name", NickName)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Add("to_created_at", ToCreatedAt)
            .Add("to_updated_at", ToUpdatedAt)
            .Values;
}
