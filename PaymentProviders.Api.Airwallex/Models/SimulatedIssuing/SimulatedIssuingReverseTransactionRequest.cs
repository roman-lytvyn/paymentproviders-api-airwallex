using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulatedIssuingReverseTransactionRequest
{
    /// <summary>Amount to reverse. Providing an amount smaller than the full authorised amount will result in a partial reversal of the indicated amount only. When not present, the full authorised amount will be reversed.</summary>
    [JsonProperty("transaction_amount")]
    public decimal? TransactionAmount { get; set; }
}
