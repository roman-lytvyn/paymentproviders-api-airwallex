using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>PaymentConsents.ListAsync</c>.</summary>
public class PaymentConsentsListOptions
{
    /// <summary>The unique identifier of a customer.</summary>
    public string? CustomerId { get; set; }

    /// <summary>The start time of <c>created_at</c> in ISO8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>One of <c>scheduled</c>, <c>unscheduled</c>.</summary>
    public string? MerchantTriggerReason { get; set; }

    /// <summary>One of <c>merchant</c>, <c>customer</c>.</summary>
    public string? NextTriggeredBy { get; set; }

    /// <summary>Page number starting from 0.</summary>
    public long? PageNum { get; set; }

    /// <summary>Number of Payment Consents to be listed per page. Default value is 10. Maximum is 1000. The value greater than the maximum will be capped to the maximum.</summary>
    public long? PageSize { get; set; }

    /// <summary>The unique identifier of a Payment Method.</summary>
    public string? PaymentMethodId { get; set; }

    /// <summary>Status of Payment Consent.</summary>
    public string? Status { get; set; }

    /// <summary>The end time of <c>created_at</c> in ISO8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    public string? ToCreatedAt { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("customer_id", CustomerId)
            .Add("from_created_at", FromCreatedAt)
            .Add("merchant_trigger_reason", MerchantTriggerReason)
            .Add("next_triggered_by", NextTriggeredBy)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Add("payment_method_id", PaymentMethodId)
            .Add("status", Status)
            .Add("to_created_at", ToCreatedAt)
            .Values;
}
