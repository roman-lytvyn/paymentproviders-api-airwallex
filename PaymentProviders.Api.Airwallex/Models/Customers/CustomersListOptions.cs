using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Customers.ListAsync</c>.</summary>
public class CustomersListOptions
{
    /// <summary>The start time of <c>created_at</c> in ISO8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>The customer unique identifier on merchant side.</summary>
    public string? MerchantCustomerId { get; set; }

    /// <summary>Page number starting from 0.</summary>
    public long? PageNum { get; set; }

    /// <summary>Number of Customers to be listed per page. Default value is 10. Maximum is 1000. The value greater than the maximum will be capped to the maximum.</summary>
    public long? PageSize { get; set; }

    /// <summary>The end time of <c>created_at</c> in ISO8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    public string? ToCreatedAt { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("from_created_at", FromCreatedAt)
            .Add("merchant_customer_id", MerchantCustomerId)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Add("to_created_at", ToCreatedAt)
            .Values;
}
