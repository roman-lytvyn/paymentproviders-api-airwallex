using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Payers.ListAsync</c>.</summary>
public class PayersListOptions
{
    /// <summary>Filter on entity type of COMPANY or PERSONAL.</summary>
    public string? EntityType { get; set; }

    /// <summary>The start date of <c>created_at</c> in ISO8601 format (inclusive).</summary>
    public string? FromDate { get; set; }

    /// <summary>Filter on name of payer.</summary>
    public string? Name { get; set; }

    /// <summary>Filter on nickname of payer.</summary>
    public string? NickName { get; set; }

    /// <summary>Page number, starts from 0.</summary>
    public long? PageNum { get; set; }

    /// <summary>Number of results per page. Default value is 100.</summary>
    public long? PageSize { get; set; }

    /// <summary>The end date of <c>created_at</c> in ISO8601 format (inclusive).</summary>
    public string? ToDate { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("entity_type", EntityType)
            .Add("from_date", FromDate)
            .Add("name", Name)
            .Add("nick_name", NickName)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Add("to_date", ToDate)
            .Values;
}
