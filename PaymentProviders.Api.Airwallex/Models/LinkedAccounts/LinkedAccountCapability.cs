using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Capabilities of the Linked Account.</summary>
public class LinkedAccountCapability
{
    /// <summary>Whether the Linked Account supports balance checking.</summary>
    [JsonProperty("balance_check")]
    public bool? BalanceCheck { get; set; }

    /// <summary>Whether the Linked Account supports direct debit deposit.</summary>
    [JsonProperty("direct_debit_deposit")]
    public bool? DirectDebitDeposit { get; set; }
}
