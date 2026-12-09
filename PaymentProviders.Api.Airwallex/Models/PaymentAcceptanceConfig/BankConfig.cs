using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class BankConfig
{
    /// <summary>The code name of the bank. Pass it to confirm Payment Intent if <c>bank_name</c> is needed.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    /// <summary>The bank name for display.</summary>
    [JsonProperty("display_name")]
    public string? DisplayName { get; set; }

    /// <summary>The resources provided to render your bank list.</summary>
    [JsonProperty("resources")]
    public BankResources? Resources { get; set; }
}
