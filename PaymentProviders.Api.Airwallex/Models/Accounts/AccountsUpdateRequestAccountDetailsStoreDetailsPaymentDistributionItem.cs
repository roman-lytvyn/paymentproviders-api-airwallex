using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AccountsUpdateRequestAccountDetailsStoreDetailsPaymentDistributionItem
{
    /// <summary>Type of payment methods.</summary>
    /// <seealso cref="PaymentType"/>
    [JsonProperty("payment_type")]
    public string? PaymentType { get; set; }

    /// <summary>Percentage of anticipated transaction volume.</summary>
    [JsonProperty("percentage")]
    public string? Percentage { get; set; }
}
