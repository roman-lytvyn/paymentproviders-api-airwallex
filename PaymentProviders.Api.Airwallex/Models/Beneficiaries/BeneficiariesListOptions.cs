using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Beneficiaries.ListAsync</c>.</summary>
public class BeneficiariesListOptions
{
    /// <summary>Filter on bank account number of beneficiary.</summary>
    public string? BankAccountNumber { get; set; }

    /// <summary>Filter on company name of beneficiary.</summary>
    public string? CompanyName { get; set; }

    /// <summary>Filter on entity type of COMPANY or PERSONAL.</summary>
    public string? EntityType { get; set; }

    /// <summary>The start date of <c>created_at</c> in ISO8601 format (inclusive).</summary>
    public string? FromDate { get; set; }

    /// <summary>Filter on name of beneficiary.</summary>
    public string? Name { get; set; }

    /// <summary>Filter on nickname of beneficiary.</summary>
    public string? NickName { get; set; }

    /// <summary>Page number, starts from 0.</summary>
    public long? PageNum { get; set; }

    /// <summary>Number of results per page. Default value is 100.</summary>
    public long? PageSize { get; set; }

    /// <summary>Filter on SCA exemptible beneficiaries.</summary>
    public bool? ScaExemptible { get; set; }

    /// <summary>The end date of <c>created_at</c> in ISO8601 format (inclusive).</summary>
    public string? ToDate { get; set; }

    /// <summary>Type of the beneficiary, indicating the type of account or method through which the beneficiary receives funds, i.e., BANK_ACCOUNT, DIGITAL_WALLET, CARD, STABLECOIN_WALLET.</summary>
    public IEnumerable<string>? Type { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("bank_account_number", BankAccountNumber)
            .Add("company_name", CompanyName)
            .Add("entity_type", EntityType)
            .Add("from_date", FromDate)
            .Add("name", Name)
            .Add("nick_name", NickName)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Add("sca_exemptible", ScaExemptible)
            .Add("to_date", ToDate)
            .AddEach("type", Type)
            .Values;
}
