using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Custom charge and credit amounts in the billing currency. Required when <c>proration_mode</c> is <c>CUSTOM</c> and must be omitted otherwise. At least one of <c>charge_amount</c> or <c>credit_amount</c> must be provided.</summary>
public class SubscriptionsUpdateRequestItemsItemProrationValue
{
    /// <summary>Base amount to charge for this item, expressed as a decimal string in the billing currency.</summary>
    [JsonProperty("charge_amount")]
    public string? ChargeAmount { get; set; }

    /// <summary>Base amount to credit for this item, expressed as a decimal string in the billing currency.</summary>
    [JsonProperty("credit_amount")]
    public string? CreditAmount { get; set; }
}
