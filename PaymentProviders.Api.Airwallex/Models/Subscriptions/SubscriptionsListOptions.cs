using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Subscriptions.ListAsync</c>.</summary>
public class SubscriptionsListOptions
{
    /// <summary>ID of the Billing Customer who subscribes to this subscription.</summary>
    public string? BillingCustomerId { get; set; }

    /// <summary>Status of the subscription, one of <c>PENDING</c>, <c>IN_TRIAL</c>, <c>ACTIVE</c>, <c>UNPAID</c> or <c>CANCELLED</c>.</summary>
    public string? Status { get; set; }

    /// <summary>The start date of <c>created_at</c> in ISO8601 format (inclusive).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>The end date of <c>created_at</c> in ISO8601 format (exclusive).</summary>
    public string? ToCreatedAt { get; set; }

    /// <summary>The number of period units between subscription billing cycles.</summary>
    public long? RecurringPeriod { get; set; }

    /// <summary>Specifies billing frequency. One of <c>DAY</c>, <c>WEEK</c>, <c>MONTH</c> or <c>YEAR</c>.</summary>
    public string? RecurringPeriodUnit { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve either the next page or the previous page of results. You can fetch the value for this identifier from the response of the previous API call. To retrieve the next page of results, pass the value of <c>page_after</c> (if not <c>null</c>) from the response to a subsequent call. To retrieve the previous page of results, pass the value of <c>page_before</c> (if not <c>null</c>) from the response to a subsequent call.</summary>
    public string? Page { get; set; }

    /// <summary>Number of Subscriptions per page. Defaults to <c>20</c>.</summary>
    public long? PageSize { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("billing_customer_id", BillingCustomerId)
            .Add("status", Status)
            .Add("from_created_at", FromCreatedAt)
            .Add("to_created_at", ToCreatedAt)
            .Add("recurring_period", RecurringPeriod)
            .Add("recurring_period_unit", RecurringPeriodUnit)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Values;
}
