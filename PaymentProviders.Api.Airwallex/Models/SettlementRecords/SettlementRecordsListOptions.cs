using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>SettlementRecords.ListAsync</c>.</summary>
public class SettlementRecordsListOptions
{
    /// <summary>Value from page_after.</summary>
    public string? Page { get; set; }

    /// <summary>The number of items requested by page (default and max is 50).</summary>
    public long? PageSize { get; set; }

    /// <summary>The payment intent unique identifier of the settlement records.</summary>
    public string? PaymentIntentId { get; set; }

    /// <summary>The settlement(batch) unique identifier of the settlement records.</summary>
    public string? SettlementId { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Add("payment_intent_id", PaymentIntentId)
            .Add("settlement_id", SettlementId)
            .Values;
}
