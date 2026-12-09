using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>PaymentAcceptanceConfig.ListBanksAsync</c>.</summary>
public class PaymentAcceptanceConfigListBanksOptions
{
    /// <summary>Country code to filter the available banks. Use the two-character ISO Standard Country Codes. For payment method type like <c>online_banking</c> and <c>bank_transfer</c>, the available bank list differs by different countries and <c>country_code</c> is needed to get the bank list. For other payment method types, <c>country_code</c> will be ignored.</summary>
    public string? CountryCode { get; set; }

    /// <summary>Page number starting from 0.</summary>
    public long? PageNum { get; set; }

    /// <summary>Number of banks to be listed per page. Default value is 100. Maximum is 1000. The value greater than the maximum will be capped to the maximum.</summary>
    public long? PageSize { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("country_code", CountryCode)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Values;
}
