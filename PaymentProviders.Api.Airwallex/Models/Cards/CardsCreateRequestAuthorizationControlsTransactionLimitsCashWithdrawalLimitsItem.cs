using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CardsCreateRequestAuthorizationControlsTransactionLimitsCashWithdrawalLimitsItem
{
    /// <summary>Transaction limit amount. This field is mandatory and must be greater than 0. Customer can set perTransaction limit up to a maximum amount (The maximum amount is part of account setting).</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Transaction limit interval. This field is mandatory and must be one of: <c>PER_TRANSACTION</c>, <c>DAILY</c>, <c>WEEKLY</c>, <c>MONTHLY</c>, <c>QUARTERLY</c>, <c>YEARLY</c>, <c>ALL_TIME</c>.</summary>
    [JsonProperty("interval")]
    public string? Interval { get; set; }
}
