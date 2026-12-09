using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>PSPSettlementSplits.ListPspSettlementAsync</c>.</summary>
public class PSPSettlementSplitsListPspSettlementOptions
{
    /// <summary>The start date of <c>created_at</c> in ISO8601 format (inclusive).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>Global account unique identifier that accepted the deposit for the splits.</summary>
    public string? GlobalAccountId { get; set; }

    /// <summary>Airwallex holding account unique identifier.</summary>
    public string? HoldingAccountId { get; set; }

    /// <summary>The value you select to identify while creating the split.</summary>
    public string? Identifier { get; set; }

    /// <summary>Page number, starts from 0.</summary>
    public long? PageNum { get; set; }

    /// <summary>Number of results per page. Default value is 100, minimum 10, maximum 100.</summary>
    public long? PageSize { get; set; }

    /// <summary>Unique identifier of the PSP settlement intent associated with the PSP settlement splits.</summary>
    public string? PspSettlementIntentId { get; set; }

    /// <summary>PSP Settlement Split settlement type. Could be either <c>CREDIT</c> or <c>DEBIT</c>.</summary>
    public string? SettlementType { get; set; }

    /// <summary>PSP Settlement Split status. One of <c>NEW</c>, <c>RELEASED</c>, <c>PENDING</c>, <c>FAILED</c>, <c>SETTLED</c> or <c>CANCELLED</c>.</summary>
    public string? Status { get; set; }

    /// <summary>Airwallex target account unique identifier.</summary>
    public string? TargetAccountId { get; set; }

    /// <summary>The end date of <c>created_at</c> in ISO8601 format (inclusive).</summary>
    public string? ToCreatedAt { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("from_created_at", FromCreatedAt)
            .Add("global_account_id", GlobalAccountId)
            .Add("holding_account_id", HoldingAccountId)
            .Add("identifier", Identifier)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Add("psp_settlement_intent_id", PspSettlementIntentId)
            .Add("settlement_type", SettlementType)
            .Add("status", Status)
            .Add("target_account_id", TargetAccountId)
            .Add("to_created_at", ToCreatedAt)
            .Values;
}
