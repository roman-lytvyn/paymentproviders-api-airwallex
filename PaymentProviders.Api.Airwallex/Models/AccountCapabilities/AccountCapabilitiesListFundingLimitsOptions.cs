using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>AccountCapabilities.ListFundingLimitsAsync</c>.</summary>
public class AccountCapabilitiesListFundingLimitsOptions
{
    /// <summary>Specify the currency the limit will be displayed in. A single limit is applied for the entire customer, regardless of the display currency.</summary>
    public string? Ccy { get; set; }

    /// <summary>The timestamp at which the customer's funding limit becomes effective.</summary>
    public string? EffectiveAt { get; set; }

    /// <summary>The settlement method or clearing system.</summary>
    public string? MandateType { get; set; }

    /// <summary>Page number.</summary>
    public long? PageNum { get; set; }

    /// <summary>Page size.</summary>
    public long? PageSize { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("ccy", Ccy)
            .Add("effective_at", EffectiveAt)
            .Add("mandate_type", MandateType)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Values;
}
