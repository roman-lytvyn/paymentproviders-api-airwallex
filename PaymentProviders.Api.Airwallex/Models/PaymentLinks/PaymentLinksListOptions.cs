using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>PaymentLinks.ListAsync</c>.</summary>
public class PaymentLinksListOptions
{
    /// <summary>The payment link's active status, either <c>true</c> or <c>false</c>.</summary>
    public bool? Active { get; set; }

    /// <summary>Specifies start time (inclusive) in ISO 8601 for a range query by created timestamp.</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>Page number starting from 0.</summary>
    public long? PageNum { get; set; }

    /// <summary>Number of payment links to be listed per page.</summary>
    public long? PageSize { get; set; }

    /// <summary>Specifies whether the payment link can be used once or multiple times.</summary>
    public bool? Reusable { get; set; }

    /// <summary>Status of the payment link, one of <c>UNPAID</c> or <c>PAID</c>.</summary>
    public string? Status { get; set; }

    /// <summary>Specifies end time (exclusive) in ISO 8601 for a range query by created timestamp.</summary>
    public string? ToCreatedAt { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("active", Active)
            .Add("from_created_at", FromCreatedAt)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Add("reusable", Reusable)
            .Add("status", Status)
            .Add("to_created_at", ToCreatedAt)
            .Values;
}
