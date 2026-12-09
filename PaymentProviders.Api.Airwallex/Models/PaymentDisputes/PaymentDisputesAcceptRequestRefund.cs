using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The Refund to be created. It is applicable when accepting a dispute at the <c>RFI</c> stage.</summary>
public class PaymentDisputesAcceptRequestRefund
{
    /// <summary>The refund amount when accepting <c>RFI</c>. If not specified, it will be same as the remaining amount that has been captured but not yet refunded. Please refer to supported currencies for supported minor units.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The refund reason when accepting <c>RFI</c>. <c>OTHERS</c> is used by default. One of <c>REQUESTED_BY_CUSTOMER</c>, <c>DUPLICATE</c>, <c>FRAUDULENT</c>, <c>ABANDONED</c>, and <c>OTHERS</c>.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
