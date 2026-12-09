using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class QueryParam
{
    /// <summary>The key of the request parameter in the new API endpoint, e.g., <c>country_code</c>.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Format requirement in regular expression.</summary>
    [JsonProperty("pattern")]
    public string? Pattern { get; set; }

    /// <summary>Whether this parameter is mandatory.</summary>
    [JsonProperty("required")]
    public bool? Required { get; set; }

    /// <summary>The path to a field in this current API, e.g., <c>beneficiary.bank_details.bank_country_code</c>. Specify the value of this field in your request to the new API.</summary>
    [JsonProperty("value_of")]
    public string? ValueOf { get; set; }
}
