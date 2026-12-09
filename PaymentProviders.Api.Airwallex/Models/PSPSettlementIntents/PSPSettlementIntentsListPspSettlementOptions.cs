using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>PSPSettlementIntents.ListPspSettlementAsync</c>.</summary>
public class PSPSettlementIntentsListPspSettlementOptions
{
    /// <summary>The start date of <c>created_at</c> in ISO8601 format (inclusive).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>Global account unique identifier of the PSP settlement intents.</summary>
    public string? GlobalAccountId { get; set; }

    /// <summary>Page number, starts from 0.</summary>
    public long? PageNum { get; set; }

    /// <summary>Number of results per page. Default value is 100, minimum 10, maximum 100.</summary>
    public long? PageSize { get; set; }

    /// <summary>Settlement reference that has been specified while creating PSP settlement intents.</summary>
    public string? SettlementReference { get; set; }

    /// <summary>PSP Settlement Intent status. One of <c>NEW</c>, <c>SUBMITTED</c>, <c>MATCHED</c>, <c>ACTION_REQUIRED</c>, <c>SETTLED</c>, <c>CANCELLED</c>.</summary>
    public string? Status { get; set; }

    /// <summary>The end date of <c>created_at</c> in ISO8601 format (inclusive).</summary>
    public string? ToCreatedAt { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("from_created_at", FromCreatedAt)
            .Add("global_account_id", GlobalAccountId)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Add("settlement_reference", SettlementReference)
            .Add("status", Status)
            .Add("to_created_at", ToCreatedAt)
            .Values;
}
