using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Coupons.ListAsync</c>.</summary>
public class CouponsListOptions
{
    /// <summary>Specified how to calculate the discount amount when applied, one of - <c>FLAT</c>: fixed amount off. - <c>PERCENTAGE</c>: percentage off.</summary>
    /// <seealso cref="DiscountModel"/>
    public string? DiscountModel { get; set; }

    /// <summary><c>true</c> if the coupon is available to be applied to objects. <c>false</c> otherwise.</summary>
    public bool? Active { get; set; }

    /// <summary>Determines how long the coupon's discount remains active after being applied. Possible values: - <c>ONCE</c>: Applies only to the first charge of a subscription or a one-off invoice. - <c>CUSTOM</c>: Applies to all charges within a specified number of billing cycles, as defined by duration. - <c>INDEFINITELY</c>: Applies to all future charges for the subscription until it is removed.</summary>
    public string? DurationType { get; set; }

    /// <summary>The start time of expires_at in ISO8601 format (inclusive).</summary>
    public string? FromExpiresAt { get; set; }

    /// <summary>The end time of expires_at in ISO8601 format (exclusive).</summary>
    public string? ToExpiresAt { get; set; }

    /// <summary>The start time of created_at in ISO8601 format (inclusive).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>The end time of created_at in ISO8601 format (exclusive).</summary>
    public string? ToCreatedAt { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve either the next page or the previous page of results. You can fetch the value for this identifier from the response of the previous API call. To retrieve the next page of results, pass the value of <c>page_after</c> (if not <c>null</c>) from the response to a subsequent call. To retrieve the previous page of results, pass the value of <c>page_before</c> (if not <c>null</c>) from the response to a subsequent call.</summary>
    public string? Page { get; set; }

    /// <summary>Number of results per page. Defaults to 20.</summary>
    public long? PageSize { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("discount_model", DiscountModel)
            .Add("active", Active)
            .Add("duration_type", DurationType)
            .Add("from_expires_at", FromExpiresAt)
            .Add("to_expires_at", ToExpiresAt)
            .Add("from_created_at", FromCreatedAt)
            .Add("to_created_at", ToCreatedAt)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Values;
}
