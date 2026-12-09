namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The type of failure to simulate.</summary>
public static class SimulatedTransfersTransitionRequestFailureType
{
    public const string AccountClosed = "ACCOUNT_CLOSED";

    public const string AccountCurrencyMismatch = "ACCOUNT_CURRENCY_MISMATCH";

    public const string AccountInactiveOrDormant = "ACCOUNT_INACTIVE_OR_DORMANT";

    public const string AccountUnderRestriction = "ACCOUNT_UNDER_RESTRICTION";

    public const string BeneficiaryBankReturned = "BENEFICIARY_BANK_RETURNED";

    public const string BeneficiaryNameMismatch = "BENEFICIARY_NAME_MISMATCH";

    public const string BeneficiaryRequested = "BENEFICIARY_REQUESTED";

    public const string CardIssuerError = "CARD_ISSUER_ERROR";

    public const string ChannelPolicy = "CHANNEL_POLICY";

    public const string ChannelTimeout = "CHANNEL_TIMEOUT";

    public const string ClientRequested = "CLIENT_REQUESTED";

    public const string DuplicationReturn = "DUPLICATION_RETURN";

    public const string ExceededTransactionAmountOrLimit = "EXCEEDED_TRANSACTION_AMOUNT_OR_LIMIT";

    public const string Inbound2bCardNotSupported = "INBOUND_2B_CARD_NOT_SUPPORTED";

    public const string InboundBenficiaryValidationError = "INBOUND_BENFICIARY_VALIDATION_ERROR";

    public const string InboundCompanyRegistrationNumberError = "INBOUND_COMPANY_REGISTRATION_NUMBER_ERROR";

    public const string InboundOrderError = "INBOUND_ORDER_ERROR";

    public const string InsufficientFunds = "INSUFFICIENT_FUNDS";

    public const string InvalidAccountNameOrNumber = "INVALID_ACCOUNT_NAME_OR_NUMBER";

    public const string InvalidBankInformation = "INVALID_BANK_INFORMATION";

    public const string InvalidBankOrBranchCode = "INVALID_BANK_OR_BRANCH_CODE";

    public const string InvalidBeneficiaryDetails = "INVALID_BENEFICIARY_DETAILS";

    public const string InvalidCorrespondentBankInformation = "INVALID_CORRESPONDENT_BANK_INFORMATION";

    public const string InvalidPaymentPurpose = "INVALID_PAYMENT_PURPOSE";

    public const string InvalidSpecialCharacter = "INVALID_SPECIAL_CHARACTER";

    public const string InvalidSwiftBicCode = "INVALID_SWIFT_BIC_CODE";

    public const string Other = "OTHER";

    public const string RecallRequested = "RECALL_REQUESTED";

    public const string SystemError = "SYSTEM_ERROR";

    public const string TmSuspended = "TM_SUSPENDED";

    public const string TransactionAmountNotCoveringFee = "TRANSACTION_AMOUNT_NOT_COVERING_FEE";

    public const string UnableToApply = "UNABLE_TO_APPLY";
}
