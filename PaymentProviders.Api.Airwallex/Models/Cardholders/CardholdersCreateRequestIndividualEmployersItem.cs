using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CardholdersCreateRequestIndividualEmployersItem
{
    /// <summary>Local business registration number i.e. an official signal of identification for the business.</summary>
    [JsonProperty("business_identifiers")]
    public List<CardholdersCreateRequestIndividualEmployersItemBusinessIdentifiersItem>? BusinessIdentifiers { get; set; }

    /// <summary>Name of the employer.</summary>
    [JsonProperty("business_name")]
    public string? BusinessName { get; set; }
}
