using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>PaymentAcceptanceConfig.ListMethodTypesAsync</c>.</summary>
public class PaymentAcceptanceConfigListMethodTypesOptions
{
    /// <summary>Indicate whether the payment method type is active.</summary>
    public bool? Active { get; set; }

    /// <summary>The supported country code of the shopper.</summary>
    public string? CountryCode { get; set; }

    /// <summary>Page number starting from 0.</summary>
    public long? PageNum { get; set; }

    /// <summary>Number of payment method types to be listed per page. Default value is 100. Maximum is 1000. The value greater than the maximum will be capped to the maximum.</summary>
    public long? PageSize { get; set; }

    /// <summary>The supported transaction currency. <c>transaction_currency</c> is required when <c>country_code</c> is given.</summary>
    public string? TransactionCurrency { get; set; }

    /// <summary>The supported transaction mode. One of <c>oneoff</c>, <c>recurring</c>.</summary>
    public string? TransactionMode { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("active", Active)
            .Add("country_code", CountryCode)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Add("transaction_currency", TransactionCurrency)
            .Add("transaction_mode", TransactionMode)
            .Values;
}
