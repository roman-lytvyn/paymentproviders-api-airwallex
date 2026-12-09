using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>PaymentIntents.ListAsync</c>.</summary>
public class PaymentIntentsListOptions
{
    /// <summary>Airwallex assigned account identifier of the connected entity. Only applicable for platforms.</summary>
    public string? ConnectedAccountId { get; set; }

    /// <summary>Payment Intent currency.</summary>
    public string? Currency { get; set; }

    /// <summary>The start time of <c>created_at</c> in ISO8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>Merchant Order unique identifier.</summary>
    public string? MerchantOrderId { get; set; }

    /// <summary>Page number starting from 0.</summary>
    public long? PageNum { get; set; }

    /// <summary>Number of Payment Intents to be listed per page. Default value is 10. Maximum is 1000. The value greater than the maximum will be capped to the maximum.</summary>
    public long? PageSize { get; set; }

    /// <summary>Payment Consent unique identifier.</summary>
    public string? PaymentConsentId { get; set; }

    /// <summary>Payment Intent status.</summary>
    /// <seealso cref="PaymentIntentStatus"/>
    public string? Status { get; set; }

    /// <summary>The end time of <c>created_at</c> in ISO8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    public string? ToCreatedAt { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("connected_account_id", ConnectedAccountId)
            .Add("currency", Currency)
            .Add("from_created_at", FromCreatedAt)
            .Add("merchant_order_id", MerchantOrderId)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Add("payment_consent_id", PaymentConsentId)
            .Add("status", Status)
            .Add("to_created_at", ToCreatedAt)
            .Values;
}
