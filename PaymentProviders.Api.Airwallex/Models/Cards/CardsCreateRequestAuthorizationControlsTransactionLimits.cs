using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Transaction limits for the card. Multiple transaction limits can be configured based on single currency. Each transaction will be checked against the limits with interval after currency conversion rate applied.</summary>
public class CardsCreateRequestAuthorizationControlsTransactionLimits
{
    /// <summary>Cash withdrawal transaction limits are based on interval and amount. If the daily limit is not set, the default daily limit amount for the selected limit currency will be used. The default daily limit amount is part of the account setting. To change the default daily limit amount, please reach out to your account manager. Please note that the cash withdrawal transaction limits apply exclusively to cash withdrawals and are imposed to help manage potential liability for the account holder and for Airwallex. The account holder may be liable for any unauthorised spending on the card, so please apply the limits responsibly. Important: This limit will only appear if you have cash withdrawals enabled. Please speak to your account manager if you would like to enable cash withdrawals.</summary>
    [JsonProperty("cash_withdrawal_limits")]
    public List<CardsCreateRequestAuthorizationControlsTransactionLimitsCashWithdrawalLimitsItem>? CashWithdrawalLimits { get; set; }

    /// <summary>Currency for transaction limits (3-letter ISO-4217 code). Will use USD if not set. Examples of valid base currencies are USD, AUD, GBP, EUR, CNY, HKD, SGD, NZD, JPY, CAD, CHF. More currencies may be available for your account: you may query the full list by calling the Get issuing config endpoint.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Transaction limits are based on interval and amount. If the per transaction limit is not set, the default per transaction limit amount for the selected limit currency will be used. The default per transaction amount is part of account settings. To change the default per transaction limit, please reach out to your account manager. The account holder may be liable for any unauthorised spending on the card, so please apply limits responsibly.</summary>
    [JsonProperty("limits")]
    public List<CardsCreateRequestAuthorizationControlsTransactionLimitsLimitsItem>? Limits { get; set; }
}
