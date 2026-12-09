using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>ReferenceData.UploadOrderItemsAsync</c>.</summary>
public class ReferenceDataUploadOrderItemsOptions
{
    /// <summary>Allow any order items that pass validation to be used for increasing the limit. If <c>false</c>, all order items must pass validation or the request will be rejected. Defaults to <c>false</c>.</summary>
    public bool? AllowPartialSuccess { get; set; }

    /// <summary>Type of limit(s) to increase. Support any of <c>CN_INBOUND</c>, <c>ID_OUTBOUND</c>, defaults to <c>CN_INBOUND</c>.</summary>
    /// <seealso cref="ReferenceDataUploadOrderItemsTypes"/>
    public IEnumerable<string>? Types { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("allow_partial_success", AllowPartialSuccess)
            .AddEach("types", Types)
            .Values;
}
