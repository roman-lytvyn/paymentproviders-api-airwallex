using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Beneficiaries.ListSupportedFinancialInstitutionsAsync</c>.</summary>
public class BeneficiariesListSupportedFinancialInstitutionsOptions
{
    /// <summary>A valid bank code. When specified, this bank’s branches will be returned instead of a list of banks. Note that this is available only in regions where branch-level information is supported.</summary>
    public string? BankIdentifier { get; set; }

    /// <summary>A substring to filter the financial institutions with. When a keyword is specified, financial institutions will only be returned in the response if this substring is contained in their label (bank name) or value (bank code).</summary>
    public string? Keyword { get; set; }

    /// <summary>Local clearing systems are available for selection when making local transfers to the following countries and currencies: US USD, AU AUD, HK HKD, HK USD, HK CNY, SG SGD. Without specification, it will be set to the default value. To learn more, please visit: https://www.airwallex.com/guides/payout.</summary>
    public string? LocalClearingSystem { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("bank_identifier", BankIdentifier)
            .Add("keyword", Keyword)
            .Add("local_clearing_system", LocalClearingSystem)
            .Values;
}
