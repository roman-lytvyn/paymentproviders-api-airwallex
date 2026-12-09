using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Spend controls that determine the rules and restrictions to check for transaction authorizations.</summary>
public class CardsCreateRequestAuthorizationControls
{
    /// <summary>If provided, authorizations prior to this time will be rejected.</summary>
    [JsonProperty("active_from")]
    public string? ActiveFrom { get; set; }

    /// <summary>If provided, authorizations after this time will be rejected.</summary>
    [JsonProperty("active_to")]
    public string? ActiveTo { get; set; }

    /// <summary>Allowed Currencies for transactions. Please note if this field is absent from request payload, or has a value of <c>null</c> or empty array <c>[]</c>, then all transaction currencies will be allowed.</summary>
    [JsonProperty("allowed_currencies")]
    public List<string>? AllowedCurrencies { get; set; }

    /// <summary>Allowed Merchant Brands rules for transactions. Please note if this field is absent from request payload, then transactions from all merchant brands will be allowed.</summary>
    [JsonProperty("allowed_merchant_brands")]
    public CardsCreateRequestAuthorizationControlsAllowedMerchantBrands? AllowedMerchantBrands { get; set; }

    /// <summary>Allowed Merchant Category Codes. Please note if this field is absent from request payload, or has a value of <c>null</c> or empty array <c>[]</c>, then all merchant categories will be allowed.</summary>
    [JsonProperty("allowed_merchant_categories")]
    public List<string>? AllowedMerchantCategories { get; set; }

    /// <summary>Allowed Merchant Countries for transactions. Please note if this field is absent from request payload, or has a value of <c>null</c> or empty array <c>[]</c>, then transactions from all merchant countries will be allowed (although some may still be blocked by our risk team).</summary>
    [JsonProperty("allowed_merchant_countries")]
    public List<string>? AllowedMerchantCountries { get; set; }

    /// <summary>Specifies whether this card is a Single or Multiple Use card. Single Use means that the card can only be used for 1 successful debit transaction.</summary>
    /// <seealso cref="CardsCreateRequestAuthorizationControlsAllowedTransactionCount"/>
    [JsonProperty("allowed_transaction_count")]
    public string? AllowedTransactionCount { get; set; }

    /// <summary>List of disabled transaction usages, based on transaction_scope and usage_scope values. Please note if this field is absent from request payload or has a value of <c>null</c>, then all transaction usages will be allowed unless a default configration is added. You can add multiple transaction_scope and usage_scope values. The most restrictive scope(s) would apply.</summary>
    [JsonProperty("blocked_transaction_usages")]
    public List<CardsCreateRequestAuthorizationControlsBlockedTransactionUsagesItem>? BlockedTransactionUsages { get; set; }

    /// <summary>Transaction limits for the card. Multiple transaction limits can be configured based on single currency. Each transaction will be checked against the limits with interval after currency conversion rate applied.</summary>
    [JsonProperty("transaction_limits")]
    public CardsCreateRequestAuthorizationControlsTransactionLimits? TransactionLimits { get; set; }
}
