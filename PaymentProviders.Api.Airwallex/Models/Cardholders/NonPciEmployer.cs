using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class NonPciEmployer
{
    /// <summary>Local business registration number i.e. an official signal of identification for the business.</summary>
    [JsonProperty("business_identifiers")]
    public List<NonPciBusinessIdentifier>? BusinessIdentifiers { get; set; }

    /// <summary>Name of the employer.</summary>
    [JsonProperty("business_name")]
    public string? BusinessName { get; set; }
}
