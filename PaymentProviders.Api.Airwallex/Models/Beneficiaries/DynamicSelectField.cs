using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>A dynamic single-select field (<c>type</c> = <c>DYNAMIC_SELECT</c>) whose options are retrieved from a dedicated API endpoint.</summary>
public class DynamicSelectField
{
    /// <summary>Default value of the field.</summary>
    [JsonProperty("default")]
    public string? Default { get; set; }

    /// <summary>Description of the field.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Example of the field.</summary>
    [JsonProperty("example")]
    public string? Example { get; set; }

    /// <summary>Key of the field.</summary>
    [JsonProperty("key")]
    public string? Key { get; set; }

    /// <summary>Label of the field.</summary>
    [JsonProperty("label")]
    public string? Label { get; set; }

    /// <summary>Placeholder of the filed.</summary>
    [JsonProperty("placeholder")]
    public string? Placeholder { get; set; }

    /// <summary>Whether updating this field triggers UI reload event.</summary>
    [JsonProperty("refresh")]
    public bool? Refresh { get; set; }

    /// <summary>Tip is the information prompted for mouse hover.</summary>
    [JsonProperty("tip")]
    public string? Tip { get; set; }

    /// <summary>UI type of the field.</summary>
    /// <seealso cref="DynamicSelectFieldType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The definition of a dedicated API endpoint for searching and retrieving the options of this field. See Get supported financial institutions.</summary>
    [JsonProperty("dynamic_options")]
    public DynamicOptions? DynamicOptions { get; set; }
}
