namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The reason the event was declined. Only present when <c>process_result</c> is <c>DECLINED</c>. Learn more about transaction failure reasons.</summary>
public static class SimulationTransactionFailureReason
{
    public const string AccountInvalid = "ACCOUNT_INVALID";

    public const string CardholderVerificationFailed = "CARDHOLDER_VERIFICATION_FAILED";

    public const string CardClosed = "CARD_CLOSED";

    public const string CardInactive = "CARD_INACTIVE";

    public const string CardInvalid = "CARD_INVALID";

    public const string CardLostStolen = "CARD_LOST_STOLEN";

    public const string CardNotActivated = "CARD_NOT_ACTIVATED";

    public const string CardReissuedToNewNumber = "CARD_REISSUED_TO_NEW_NUMBER";

    public const string CurrencyNotAllowed = "CURRENCY_NOT_ALLOWED";

    public const string CvvInvalid = "CVV_INVALID";

    public const string ExpiryMissing = "EXPIRY_MISSING";

    public const string InsufficientAvailableCredit = "INSUFFICIENT_AVAILABLE_CREDIT";

    public const string InsufficientFunds = "INSUFFICIENT_FUNDS";

    public const string InternalError = "INTERNAL_ERROR";

    public const string InvalidExpiryDate = "INVALID_EXPIRY_DATE";

    public const string LimitExceeded = "LIMIT_EXCEEDED";

    public const string MerchantCategoryNotAllowed = "MERCHANT_CATEGORY_NOT_ALLOWED";

    public const string MerchantCountryNotAllowed = "MERCHANT_COUNTRY_NOT_ALLOWED";

    public const string MerchantBrandNotAllowed = "MERCHANT_BRAND_NOT_ALLOWED";

    public const string MerchantBrandCategoryNotAllowed = "MERCHANT_BRAND_CATEGORY_NOT_ALLOWED";

    public const string MerchantBrandSubcategoryNotAllowed = "MERCHANT_BRAND_SUBCATEGORY_NOT_ALLOWED";

    public const string NotSupported = "NOT_SUPPORTED";

    public const string OutOfAllowedTimeRange = "OUT_OF_ALLOWED_TIME_RANGE";

    public const string PinInvalid = "PIN_INVALID";

    public const string PinRetriesExceeded = "PIN_RETRIES_EXCEEDED";

    public const string RemoteAuthDeclined = "REMOTE_AUTH_DECLINED";

    public const string RestrictedCountry = "RESTRICTED_COUNTRY";

    public const string SuspectedFraud = "SUSPECTED_FRAUD";

    public const string TransactionBlocked = "TRANSACTION_BLOCKED";

    public const string TransactionBlockedAtTerminal = "TRANSACTION_BLOCKED_AT_TERMINAL";

    public const string TransactionUsageDisabled = "TRANSACTION_USAGE_DISABLED";
}
