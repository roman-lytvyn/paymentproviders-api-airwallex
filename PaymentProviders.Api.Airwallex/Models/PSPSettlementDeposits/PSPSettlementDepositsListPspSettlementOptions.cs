using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>PSPSettlementDeposits.ListPspSettlementAsync</c>.</summary>
public class PSPSettlementDepositsListPspSettlementOptions
{
    /// <summary>Unique identifier of the deposit.</summary>
    public string? DepositId { get; set; }

    /// <summary>The start date of <c>deposited_at</c> in ISO8601 format (inclusive).</summary>
    public string? FromDepositedAt { get; set; }

    /// <summary>Global account unique identifier to which the funds were sent.</summary>
    public string? GlobalAccountId { get; set; }

    /// <summary>Holding account unique identifier into which the funds were deposited.</summary>
    public string? HoldingAccountId { get; set; }

    /// <summary>Page number, starts from 0.</summary>
    public long? PageNum { get; set; }

    /// <summary>Number of results per page. Default value is 100, minimum 10, maximum 100.</summary>
    public long? PageSize { get; set; }

    /// <summary>PSP Settlement Deposit status. One of <c>NEW</c>, <c>MATCHED</c>, or <c>ACTION_REQUIRED</c>.</summary>
    public string? Status { get; set; }

    /// <summary>The end date of <c>deposited_at</c> in ISO8601 format (inclusive).</summary>
    public string? ToDepositedAt { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("deposit_id", DepositId)
            .Add("from_deposited_at", FromDepositedAt)
            .Add("global_account_id", GlobalAccountId)
            .Add("holding_account_id", HoldingAccountId)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Add("status", Status)
            .Add("to_deposited_at", ToDepositedAt)
            .Values;
}
