using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CardsCreateRequestAuthorizationControlsBlockedTransactionUsagesItem
{
    /// <summary>Types of transaction scope. It can be one of: <c>ALL_TRANSACTIONS</c>, <c>ONLINE_TRANSACTION</c>, <c>CONTACTLESS_TRANSACTION</c>, <c>CONTACT_CHIP_TRANSACTION</c>, <c>MAGSTRIPE</c>, <c>CASH_WITHDRAWAL</c>, <c>BILL_PAYMENT</c>, <c>ACCOUNT_FUNDING</c>.</summary>
    [JsonProperty("transaction_scope")]
    public string? TransactionScope { get; set; }

    /// <summary>Determines if a transaction can be made domestically and/or internationally. It can be one of: <c>ALL</c>, <c>INTERNATIONAL</c>, <c>DOMESTIC</c>.</summary>
    [JsonProperty("usage_scope")]
    public string? UsageScope { get; set; }
}
