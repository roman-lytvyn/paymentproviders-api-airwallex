using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Terminals.ListAsync</c>.</summary>
public class TerminalsListOptions
{
    /// <summary>Optional Airwallex-assigned connected account identifier to filter by. Only applicable to platforms.</summary>
    public string? ConnectedAccountId { get; set; }

    /// <summary>Optional device model filter.</summary>
    public string? DeviceModel { get; set; }

    /// <summary>Optional nickname filter of the Terminal.</summary>
    public string? Nickname { get; set; }

    /// <summary>Page for pagination.</summary>
    public string? Page { get; set; }

    /// <summary>Number of Terminals to be listed per page. Default value is 10. Maximum is 1000. The value greater than the maximum will be capped to the maximum.</summary>
    public long? PageSize { get; set; }

    /// <summary>Optional serial number of the Terminal.</summary>
    public string? SerialNumber { get; set; }

    /// <summary>Optional operational status filter of the Terminal.</summary>
    public string? Status { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("connected_account_id", ConnectedAccountId)
            .Add("device_model", DeviceModel)
            .Add("nickname", Nickname)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Add("serial_number", SerialNumber)
            .Add("status", Status)
            .Values;
}
