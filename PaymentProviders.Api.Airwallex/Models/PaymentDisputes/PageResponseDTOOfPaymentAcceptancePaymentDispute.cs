using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PageResponseDTOOfPaymentAcceptancePaymentDispute
{
    /// <summary>The list of Payment Disputes.</summary>
    [JsonProperty("items")]
    public List<PaymentDispute>? Items { get; set; }

    /// <summary>The BASE 64 encoded resource unique identifier of last Payment Dispute in items and navigation direction. When used in request, the response contains the page of Payment Dispute after it.</summary>
    [JsonProperty("page_after")]
    public string? PageAfter { get; set; }

    /// <summary>The BASE 64 encoded resource unique identifier of first Payment Dispute in items and navigation direction. When used in request, the response contains the page of Payment Dispute before it.</summary>
    [JsonProperty("page_before")]
    public string? PageBefore { get; set; }
}
