using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class NonPciRemainingLimit
{
    /// <summary>Transaction limit amount.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Transaction limit interval. One of: <c>PER_TRANSACTION</c>, <c>DAILY</c>, <c>WEEKLY</c>, <c>MONTHLY</c>, <c>QUARTERLY</c>, <c>YEARLY</c>, <c>ALL_TIME</c>.</summary>
    [JsonProperty("interval")]
    public string? Interval { get; set; }

    /// <summary>Remaining amount of transaction limit for that interval. Refunds are always restored to active limits (each refund will increase the limit balance). Please check product doc for more details.</summary>
    [JsonProperty("remaining")]
    public decimal? Remaining { get; set; }
}
