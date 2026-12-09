using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Spending limit settings. The default and maximum limits can be modified by reaching out to an Account Services team member.</summary>
public class NonPciSpendingLimitSettings
{
    /// <summary>PerTransaction Limit settings for all supported base currency.</summary>
    [JsonProperty("per_transaction_limits")]
    public List<NonPciSpendingLimitSetting>? PerTransactionLimits { get; set; }
}
