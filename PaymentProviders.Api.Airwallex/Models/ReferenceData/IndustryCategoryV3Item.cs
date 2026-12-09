using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class IndustryCategoryV3Item
{
    /// <summary>The answer to the question. Only for CODE items under QUESTION items.</summary>
    [JsonProperty("answer")]
    public string? Answer { get; set; }

    /// <summary>Name of the industry category item. It's null for CODE items under QUESTION items.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The question to determine a industry category code. Only for QUESTION items.</summary>
    [JsonProperty("question")]
    public string? Question { get; set; }

    /// <summary>Type of the industry category item.</summary>
    /// <seealso cref="IndustryCategoryV3ItemType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The code identifying this industry category. Only for CODE items.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }

    /// <summary>Industry category items under the current item. Only for LIST items and QUESTION items.</summary>
    [JsonProperty("values")]
    public List<IndustryCategoryV3Item>? Values { get; set; }
}
