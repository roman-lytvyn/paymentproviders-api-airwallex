using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationIdRequirement
{
    /// <summary>File id of identification file.</summary>
    [JsonProperty("back_file_id")]
    public string? BackFileId { get; set; }

    /// <summary>Error code for what caused this requirement.</summary>
    /// <seealso cref="SimulationIdRequirementErrorCode"/>
    [JsonProperty("error_code")]
    public string? ErrorCode { get; set; }

    /// <summary>First name of person requiring identification.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>File id of identification file.</summary>
    [JsonProperty("front_file_id")]
    public string? FrontFileId { get; set; }

    /// <summary>Last name of person requiring identification.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    /// <summary>Information on requirement for identification.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }

    /// <summary>Middle name of person requiring identification.</summary>
    [JsonProperty("middle_name")]
    public string? MiddleName { get; set; }
}
