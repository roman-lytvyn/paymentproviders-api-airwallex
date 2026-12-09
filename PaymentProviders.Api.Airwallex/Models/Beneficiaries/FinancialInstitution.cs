using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class FinancialInstitution
{
    /// <summary>Unpaginated results.</summary>
    [JsonProperty("items")]
    public List<BankItem>? Items { get; set; }

    /// <summary>Whether all relevant results are returned. Refine the <c>keyword</c> in the request to narrow down results when this is <c>true</c>.</summary>
    [JsonProperty("truncated")]
    public bool? Truncated { get; set; }
}
