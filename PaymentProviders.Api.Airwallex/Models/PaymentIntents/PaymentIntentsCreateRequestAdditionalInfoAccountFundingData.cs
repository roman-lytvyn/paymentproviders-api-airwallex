using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Additional info for account funding transactions to ensure compliance with card networks.</summary>
public class PaymentIntentsCreateRequestAdditionalInfoAccountFundingData
{
    /// <summary>Details of the recipient for this account funding transaction.</summary>
    [JsonProperty("recipient")]
    public PaymentIntentsCreateRequestAdditionalInfoAccountFundingDataRecipient? Recipient { get; set; }

    /// <summary>Details of the sender for this account funding transaction.</summary>
    [JsonProperty("sender")]
    public PaymentIntentsCreateRequestAdditionalInfoAccountFundingDataSender? Sender { get; set; }

    /// <summary>Indicates whether the transfer is between the customer's own accounts. If true, Airwallex will compare the cardholder's name and the recipient's name, and will trigger 3DS if the names do not match.</summary>
    [JsonProperty("transfer_between_own_accounts")]
    public bool? TransferBetweenOwnAccounts { get; set; }

    /// <summary>Account funding transaction type. Possible values: - ACCOUNT_TO_ACCOUNT_TRANSFER: An account-to-account transfer, either within the same financial institution or to a different one. - STORED_VALUE_DIGITAL_WALLET_TRANSFER: Adding funds to or cashing out a Stored Value Digital Wallet (SVDW) account. - STAGED_DIGITAL_WALLET_TRANSFER: Funding a Staged Digital Wallet before the cardholder makes a purchase. - PREPAID_CARD_TOP_UP: Prepaid card or gift card top-up (adding value to an eligible reloadable prepaid card or funding the cardholder’s own prepaid account). - LIQUID_ASSET_PURCHASE: Funds transfer for the acquisition of liquid assets (for example, stocks, shares, foreign currency and cryptocurrency).</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
