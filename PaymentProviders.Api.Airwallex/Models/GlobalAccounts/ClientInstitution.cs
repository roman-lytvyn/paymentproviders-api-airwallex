using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the Financial institution of your global account.</summary>
public class ClientInstitution
{
    /// <summary>Financial institution address line.</summary>
    [JsonProperty("address")]
    public string? Address { get; set; }

    /// <summary>Financial institution branch name.</summary>
    [JsonProperty("branch_name")]
    public string? BranchName { get; set; }

    /// <summary>Financial institution city/town.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>Financial institution in which your account is domiciled.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Financial institution zip code.</summary>
    [JsonProperty("zip_code")]
    public string? ZipCode { get; set; }
}
