using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class LinkedAccountsVerifyMicrodepositsRequest
{
    /// <summary>Amounts of the two microdeposits received in the Linked Account (order agnostic).</summary>
    [JsonProperty("amounts")]
    public List<decimal>? Amounts { get; set; }
}
