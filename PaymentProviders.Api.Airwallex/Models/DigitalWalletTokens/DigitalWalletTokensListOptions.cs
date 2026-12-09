using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>DigitalWalletTokens.ListAsync</c>.</summary>
public class DigitalWalletTokensListOptions
{
    /// <summary>Id of the card associated with the token.</summary>
    public string? CardId { get; set; }

    /// <summary>Id of the cardholder associated with the token.</summary>
    public string? CardholderId { get; set; }

    /// <summary>Include tokens created after from_created_at (inclusive) in ISO8601 format.</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>Include tokens that expire after from_token_expires_on (inclusive) in format MMyy.</summary>
    public string? FromTokenExpiresOn { get; set; }

    /// <summary>Page number, starts from 0.</summary>
    public long? PageNum { get; set; }

    /// <summary>Number of results per page.</summary>
    public long? PageSize { get; set; }

    /// <summary>Include tokens created before to_created_at (inclusive) in ISO8601 format.</summary>
    public string? ToCreatedAt { get; set; }

    /// <summary>Include tokens that expire before to_token_expires_on (inclusive) in format MMyy.</summary>
    public string? ToTokenExpiresOn { get; set; }

    /// <summary>Unique identifier of the digital wallet token within the card network.</summary>
    public string? TokenReferenceId { get; set; }

    /// <summary>Token statuses One or more of <c>ACTIVE</c>, <c>INACTIVE</c>, <c>SUSPENDED</c>, <c>DEACTIVATED</c>.</summary>
    public string? TokenStatuses { get; set; }

    /// <summary>Token types One or more of <c>SECURE_ELEMENT</c>, <c>HCE</c>, <c>CARD_ON_FILE</c>, <c>ECOMMERCE</c>, <c>QRC</c>.</summary>
    public string? TokenTypes { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("card_id", CardId)
            .Add("cardholder_id", CardholderId)
            .Add("from_created_at", FromCreatedAt)
            .Add("from_token_expires_on", FromTokenExpiresOn)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Add("to_created_at", ToCreatedAt)
            .Add("to_token_expires_on", ToTokenExpiresOn)
            .Add("token_reference_id", TokenReferenceId)
            .Add("token_statuses", TokenStatuses)
            .Add("token_types", TokenTypes)
            .Values;
}
