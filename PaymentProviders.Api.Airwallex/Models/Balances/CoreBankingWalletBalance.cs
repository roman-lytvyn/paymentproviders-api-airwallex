using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CoreBankingWalletBalance
{
    /// <summary>Account Type. One of: <c>cash</c>, <c>yield</c>, or <c>credit</c>.</summary>
    [JsonProperty("account_type")]
    public string? AccountType { get; set; }

    /// <summary>For account type CASH, Available balance. Customer deposits will be added to the available balance once processed, including any settled conversions bought in this currency For account type CREDIT, the Available amount reflects the remaining credit you can use. For account type YIELD, Total market value of all holdings.</summary>
    [JsonProperty("available_amount")]
    public decimal? AvailableAmount { get; set; }

    /// <summary>Currency of the account balance.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>For account type CASH, amount that will become available once currency conversion(s) have been settled. For account type YIELD, amount that will become available once Yield order(s) have been settled.</summary>
    [JsonProperty("pending_amount")]
    public decimal? PendingAmount { get; set; }

    /// <summary>Prepayment balance. Amount of money that is held in your Airwallex account as collateral for future transfer/conversion. For account type CASH only.</summary>
    [JsonProperty("prepayment_amount")]
    public decimal? PrepaymentAmount { get; set; }

    /// <summary>Reserved balance. Amount of money that is held in your Airwallex account. For account type CASH, consist of pending outbound payment. For account type CREDIT, consist of card transactions authorized but not yet captured.</summary>
    [JsonProperty("reserved_amount")]
    public decimal? ReservedAmount { get; set; }

    /// <summary>For account type CASH, Total account balance (Available + Pending + Reserved). For account type CREDIT, the total outstanding balance on the credit account. Negative sign indicates the amount owed. For account type YIELD, Total market value of all holdings. Equal to available amount.</summary>
    [JsonProperty("total_amount")]
    public decimal? TotalAmount { get; set; }
}
