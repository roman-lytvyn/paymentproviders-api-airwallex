using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Purchase order related to this Payment Intent.</summary>
public class PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataOrder
{
    /// <summary>Indicates if the booking is cancellable.</summary>
    [JsonProperty("cancellable")]
    public bool? Cancellable { get; set; }

    /// <summary>The time of the order was made, in ISO8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The model of payment. One of <c>FULL</c>, <c>PARTIAL</c>.</summary>
    [JsonProperty("prepayment_model")]
    public string? PrepaymentModel { get; set; }
}
