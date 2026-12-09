using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulatedIssuingCaptureTransactionRequest
{
    /// <summary>Merchant description.</summary>
    [JsonProperty("merchant_info")]
    public string? MerchantInfo { get; set; }

    /// <summary>Amount to capture. Providing an amount smaller than the full authorised amount will result in a partial capture of the indicated amount only. When not present, the full authorised amount will be captured.</summary>
    [JsonProperty("transaction_amount")]
    public decimal? TransactionAmount { get; set; }
}
