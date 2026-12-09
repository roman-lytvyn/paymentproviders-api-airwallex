using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Configuration for the Airwallex-hosted completion page. Only applicable when <c>ui_mode</c> is <c>HOSTED</c>.</summary>
public class BillingHostedCompletionPage
{
    /// <summary>Whether to display the Airwallex-hosted completion page after checkout is completed and before the customer is redirected to <c>success_url</c>.</summary>
    [JsonProperty("display")]
    public bool? Display { get; set; }
}
