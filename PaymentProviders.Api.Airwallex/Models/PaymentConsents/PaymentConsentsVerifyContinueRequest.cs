using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentConsentsVerifyContinueRequest
{
    /// <summary>The verification request of micro-deposit, required only if type is <c>verify_micro_deposits</c>.</summary>
    [JsonProperty("micro_deposit")]
    public PaymentConsentsVerifyContinueRequestMicroDeposit? MicroDeposit { get; set; }

    /// <summary>Unique request identifier specified by the merchant.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Type of the continue type.</summary>
    /// <seealso cref="PaymentConsentsVerifyContinueRequestType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
