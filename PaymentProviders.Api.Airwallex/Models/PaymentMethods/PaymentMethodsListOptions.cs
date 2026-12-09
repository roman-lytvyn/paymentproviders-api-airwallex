using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>PaymentMethods.ListAsync</c>.</summary>
public class PaymentMethodsListOptions
{
    /// <summary>Customer unique identifier of the Payment Methods.</summary>
    public string? CustomerId { get; set; }

    /// <summary>The start time of <c>created_at</c> in ISO8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>Page number starting from 0.</summary>
    public long? PageNum { get; set; }

    /// <summary>Number of Payment Methods to be listed per page. Default value is 10. Maximum is 1000. The value greater than the maximum will be capped to the maximum.</summary>
    public long? PageSize { get; set; }

    /// <summary>Payment Method status. One of <c>CREATED</c>, <c>DISABLED</c>.</summary>
    public string? Status { get; set; }

    /// <summary>The end time of <c>created_at</c> in ISO8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    public string? ToCreatedAt { get; set; }

    /// <summary>Payment Method type, can be <c>card</c>, <c>ach_direct_debit</c>.</summary>
    public string? Type { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("customer_id", CustomerId)
            .Add("from_created_at", FromCreatedAt)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Add("status", Status)
            .Add("to_created_at", ToCreatedAt)
            .Add("type", Type)
            .Values;
}
