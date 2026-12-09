using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CreditNotesUpdateRequest
{
    /// <summary>An explanation for issuing the credit note when the reason enum is set to <c>OTHER</c>. This field is required if reason is <c>OTHER</c> and must be omitted or null for all other reason values.</summary>
    [JsonProperty("custom_reason")]
    public string? CustomReason { get; set; }

    /// <summary>Customer-facing text that appears on the credit note PDF.</summary>
    [JsonProperty("memo")]
    public string? Memo { get; set; }

    /// <summary>A set of key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Reason for issuing this credit note, one of: <c>PRODUCT_RETURN</c>, <c>ORDER_CHANGE</c>, <c>PRODUCT_OR_SERVICE_UNSATISFACTORY</c>, <c>BILLING_ERROR</c>, <c>GOODWILL_GESTURE</c>, <c>OTHER</c>.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
