using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Prices.ListAsync</c>.</summary>
public class PricesListOptions
{
    /// <summary>ID of the Product object this price is associated with.</summary>
    public string? ProductId { get; set; }

    /// <summary><c>true</c> if the price is available for new purchases, <c>false</c> otherwise.</summary>
    public bool? Active { get; set; }

    /// <summary>The currency of the Price in 3-letter ISO-4217 format.</summary>
    public string? Currency { get; set; }

    /// <summary>The number of period units between subscription billing cycles. For example, the billing cycle is bi-monthly if <c>recurring_period=2</c> and <c>recurring_period_unit=MONTH</c>.</summary>
    public long? RecurringPeriod { get; set; }

    /// <summary>Specifies billing frequency.</summary>
    /// <seealso cref="PeriodUnit"/>
    public string? RecurringPeriodUnit { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve either the next page or the previous page of results. You can fetch the value for this identifier from the response of the previous API call. To retrieve the next page of results, pass the value of <c>page_after</c> (if not <c>null</c>) from the response to a subsequent call. To retrieve the previous page of results, pass the value of <c>page_before</c> (if not <c>null</c>) from the response to a subsequent call.</summary>
    public string? Page { get; set; }

    /// <summary>Number of Prices to be listed per page. Defaults to <c>20</c>.</summary>
    public long? PageSize { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("product_id", ProductId)
            .Add("active", Active)
            .Add("currency", Currency)
            .Add("recurring_period", RecurringPeriod)
            .Add("recurring_period_unit", RecurringPeriodUnit)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Values;
}
