using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Information of the individual's employer.</summary>
public class AccountsUpdateRequestAccountDetailsIndividualDetailsEmployer
{
    /// <summary>Local business registration number i.e. an official signal of identification for the business.</summary>
    [JsonProperty("business_identifiers")]
    public List<AccountsUpdateRequestAccountDetailsIndividualDetailsEmployerBusinessIdentifiersItem>? BusinessIdentifiers { get; set; }

    /// <summary>Name of the employer.</summary>
    [JsonProperty("business_name")]
    public string? BusinessName { get; set; }

    /// <summary>The code of the industry category most aligned with the individual's employer. Please navigate to the 'Supporting Services' &gt; 'Reference Data' &gt; 'Industry categories' section for an endpoint to pull a tree of categories.</summary>
    [JsonProperty("industry_category_code")]
    public string? IndustryCategoryCode { get; set; }
}
