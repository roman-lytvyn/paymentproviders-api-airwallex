using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class InvoicesPayRequest
{
    /// <summary>ID of an existing Payment Source that belongs to the customer and will be used to pay the Invoice. This is a one-time payment instruction and does not change the Payment Source saved on the Subscription. The Payment Source's <c>linked_payment_account_id</c> must match the Invoice's <c>linked_payment_account_id</c>.</summary>
    [JsonProperty("payment_source_id")]
    public string? PaymentSourceId { get; set; }
}
