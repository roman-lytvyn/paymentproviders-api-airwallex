using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The verification request of micro-deposit.</summary>
public class PaymentIntentsConfirmContinueRequestMicroDeposit
{
    /// <summary>The amounts of the micro-deposit in the shopper’s bank statement. Please refer to supported currencies for supported minor units.</summary>
    [JsonProperty("amounts")]
    public List<decimal>? Amounts { get; set; }
}
