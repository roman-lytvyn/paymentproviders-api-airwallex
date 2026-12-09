using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CreditNotesFinalizeRequest
{
    /// <summary>Amount credited outside of Airwallex. Only applicable when the <c>type</c> is <c>AFTER_PAYMENT</c>.</summary>
    [JsonProperty("out_of_band_amount")]
    public decimal? OutOfBandAmount { get; set; }

    /// <summary>Amount credited with refund. Only applicable when the <c>type</c> is <c>AFTER_PAYMENT</c>.</summary>
    [JsonProperty("refund_amount")]
    public decimal? RefundAmount { get; set; }
}
