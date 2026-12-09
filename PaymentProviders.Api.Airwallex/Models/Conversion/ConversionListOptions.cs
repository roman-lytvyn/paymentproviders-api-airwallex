using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Conversion.ListAsync</c>.</summary>
public class ConversionListOptions
{
    /// <summary>Currency that the client bought (in 3-letter ISO-4217 format).</summary>
    public string? BuyCurrency { get; set; }

    /// <summary>The starting value for specifying a date range for results to be returned. The date range is specific to conversion creation (a conversion's <c>created_at</c> date). Specify a starting <c>created_at</c> date (in ISO-8601 format). This starting date is inclusive of the range.</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>Page number, starts from 0.</summary>
    public long? PageNum { get; set; }

    /// <summary>Number of results per page. Default value is 100.</summary>
    public long? PageSize { get; set; }

    /// <summary>Client-supplied conversion <c>request_id</c> (idempotency key).</summary>
    public string? RequestId { get; set; }

    /// <summary>Currency that the client sold (in 3-letter ISO-4217 format).</summary>
    public string? SellCurrency { get; set; }

    /// <summary>Status of the conversion. Can be one of<c>SCHEDULED</c>, <c>OVERDUE</c>, <c>CANCELLED</c>, <c>SETTLED</c>.</summary>
    public string? Status { get; set; }

    /// <summary>The ending value for specifying a date range for results to be returned. The date range is specific to conversion creation (a conversion's <c>created_at</c> date). Specify an ending <c>created_at</c> date (in ISO-8601 format). This ending date is inclusive of the range.</summary>
    public string? ToCreatedAt { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("buy_currency", BuyCurrency)
            .Add("from_created_at", FromCreatedAt)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Add("request_id", RequestId)
            .Add("sell_currency", SellCurrency)
            .Add("status", Status)
            .Add("to_created_at", ToCreatedAt)
            .Values;
}
