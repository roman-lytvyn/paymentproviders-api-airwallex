using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Contains alert configuration settings for the card.</summary>
public class CardsUpdateRequestAlertSettings
{
    /// <summary>Configures an alert for when the remaining spending limit dips below a specified percentage. When enabled, a webhook notification will be triggered if the remaining limit falls below the defined threshold. Note that: - Only one notification per spend limit interval will be sent. A webhook is triggered only when the threshold is crossed, and further spending below the threshold will not trigger additional notifications. Example: if the percent enabled is 10, a webhook will be sent once the remaining limit is at or less than 10%. - If the spend limit has been updated, a new notification will be sent when the new threshold is crossed. - This alert only applies to multiple use cards. - If not specified, this setting will be enabled by default with `<c>enabled</c><c> set to </c><c>true</c><c> and </c><c>percent</c>` set to an account specific default value.</summary>
    [JsonProperty("low_remaining_transaction_limit")]
    public CardsUpdateRequestAlertSettingsLowRemainingTransactionLimit? LowRemainingTransactionLimit { get; set; }
}
