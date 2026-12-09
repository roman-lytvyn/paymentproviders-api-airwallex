namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The validation function identifier. This can be mapped to a custom error translation or client side validation function.</summary>
public static class ValidationFunctionName
{
    public const string AccountCurrencyMatchesPaymentCurrency = "AccountCurrencyMatchesPaymentCurrency";

    public const string Alphanumeric = "Alphanumeric";

    public const string AlphanumericIncludingPunctuation = "AlphanumericIncludingPunctuation";

    public const string AlphanumericIncludingSpaces = "AlphanumericIncludingSpaces";

    public const string LengthOneOf = "LengthOneOf";

    public const string Boolean = "Boolean";

    public const string BPayAlphanumeric = "BPayAlphanumeric";

    public const string ChineseCharacters = "ChineseCharacters";

    public const string ChineseCharactersIncludingPunctuation = "ChineseCharactersIncludingPunctuation";

    public const string CNAccountNameMatchesFirstLastNameInChinese = "CNAccountNameMatchesFirstLastNameInChinese";

    public const string CNAccountNameNotFI = "CNAccountNameNotFI";

    public const string Date = "Date";

    public const string DateTime = "DateTime";

    public const string DigitsOnly = "DigitsOnly";

    public const string NotDigitsOnly = "NotDigitsOnly";

    public const string Email = "Email";

    public const string Equal = "Equal";

    public const string IbanCountryOneOf = "IbanCountryOneOf";

    public const string IbanOrAccountNumberIsMandatory = "IbanOrAccountNumberIsMandatory";

    public const string Length = "Length";

    public const string MayNotSpecifyPayer = "MayNotSpecifyPayer";

    public const string MaxLength = "MaxLength";

    public const string MinItems = "MinItems";

    public const string MinLength = "MinLength";

    public const string MinMaxLength = "MinMaxLength";

    public const string NumberOfDecimalPlaces = "NumberOfDecimalPlaces";

    public const string OneOf = "OneOf";

    public const string PaymentAmountOrSourceAmountIsSpecified = "PaymentAmountOrSourceAmountIsSpecified";

    public const string PositiveNumber = "PositiveNumber";

    public const string SwiftCodeMatchesCountry = "SwiftCodeMatchesCountry";

    public const string NoPOBoxAddress = "NoPOBoxAddress";

    public const string EmojisIsNotSupported = "EmojisIsNotSupported";

    public const string ShouldNotTransferToSameAccountWithFXForward = "ShouldNotTransferToSameAccountWithFXForward";

    public const string ShouldNotFXForwardWithInvalidReason = "ShouldNotFXForwardWithInvalidReason";

    public const string AccountNumberIsNotVaild = "AccountNumberIsNotVaild";

    public const string PEPersonalNumberIsVaild = "PEPersonalNumberIsVaild";

    public const string BOPersonalNumberIsVaild = "BOPersonalNumberIsVaild";

    public const string AlphanumericIncludingDotHyphen = "AlphanumericIncludingDotHyphen";

    public const string ValidPostCode = "ValidPostCode";

    public const string ShouldNotContainSpace = "ShouldNotContainSpace";

    public const string BRBranchNameIsVaildForBancodoBrasilSA = "BRBranchNameIsVaildForBancodoBrasilSA";

    public const string BRBranchNameIsVaildForBancoSantanderBrasilSAORItauUnibancoSA = "BRBranchNameIsVaildForBancoSantanderBrasilSAORItauUnibancoSA";

    public const string BRBranchNameIsVaildForCaixaCEFORBancoBradescoSA = "BRBranchNameIsVaildForCaixaCEFORBancoBradescoSA";

    public const string BRBranchNameIsVaild = "BRBranchNameIsVaild";

    public const string BRCheckingsAccountNumberIsValidForCaixaCEF = "BRCheckingsAccountNumberIsValidForCaixaCEF";

    public const string BRSavingsAccountNumberIdValidForCaixaCEF = "BRSavingsAccountNumberIdValidForCaixaCEF";

    public const string BRAccountNumberIsValidForBancodoBrasilSA = "BRAccountNumberIsValidForBancodoBrasilSA";

    public const string BRAccountNumberIsValidForBancoSantanderBrasilSA = "BRAccountNumberIsValidForBancoSantanderBrasilSA";

    public const string BRAccountNumberIsValidForBancoBradescoSA = "BRAccountNumberIsValidForBancoBradescoSA";

    public const string BRAccountNumberIsValidForItauUnibancoSA = "BRAccountNumberIsValidForItauUnibancoSA";

    public const string BRAccountNumberIsValidForHSBCBankBrasilSA = "BRAccountNumberIsValidForHSBCBankBrasilSA";

    public const string PhoneNumberFormat = "PhoneNumberFormat";

    public const string PhoneNumberCountryCode = "PhoneNumberCountryCode";

    public const string PhoneNumberLength = "PhoneNumberLength";

    public const string BankAccountNumberIsValid = "BankAccountNumberIsValid";

    public const string AccountRoutingValue1IsReal = "AccountRoutingValue1IsReal";

    public const string MAMXNZAccountPrefixIsReal = "MAMXNZAccountPrefixIsReal";

    public const string HKAccountPrefixIsReal = "HKAccountPrefixIsReal";

    public const string BeneficiaryContactExists = "BeneficiaryContactExists";

    public const string BeneficiaryContactIsValid = "BeneficiaryContactIsValid";

    public const string BeneficiaryContactStreetAddressIsValid = "BeneficiaryContactStreetAddressIsValid";

    public const string BeneficiaryContactSupportsPaymentMethod = "BeneficiaryContactSupportsPaymentMethod";

    public const string BillerIdIsReal = "BillerIdIsReal";

    public const string CNAreaCodeIsReal = "CNAreaCodeIsReal";

    public const string CNBankCodeIsReal = "CNBankCodeIsReal";

    public const string NepaleseBankCodeIsReal = "NepaleseBankCodeIsReal";

    public const string GteToday = "GteToday";

    public const string IbanIsValid = "IbanIsValid";

    public const string IbanBankIsValid = "IbanBankIsValid";

    public const string LocalClearingSystemIrrelevant = "LocalClearingSystemIrrelevant";

    public const string MaxAmount = "MaxAmount";

    public const string MinAmount = "MinAmount";

    public const string MinMaxAge = "MinMaxAge";

    public const string PayerContactExists = "PayerContactExists";

    public const string PayerContactIsValid = "PayerContactIsValid";

    public const string PayerFromAccountIsValid = "PayerFromAccountIsValid";

    public const string PaymentChannelNotSupported = "PaymentChannelNotSupported";

    public const string PaymentOrderInfoItemTotalCorrect = "PaymentOrderInfo_ItemTotalCorrect";

    public const string PaymentOrderInfoOrdersAllSameCurrency = "PaymentOrderInfo_OrdersAllSameCurrency";

    public const string PaymentOrderInfoTotalEqualsPaymentAmount = "PaymentOrderInfo_TotalEqualsPaymentAmount";

    public const string PaymentOrderInfoTotalEqualsSourceAmount = "PaymentOrderInfo_TotalEqualsSourceAmount";

    public const string ScenarioIsNotSubmit = "ScenarioIsNotSubmit";

    public const string SwiftCodeIsReal = "SwiftCodeIsReal";

    public const string SwiftCodeIsSupported = "SwiftCodeIsSupported";

    public const string WhitespaceTrimmed = "WhitespaceTrimmed";

    public const string MinCNPersonalIdAge = "MinCNPersonalIdAge";

    public const string PersonalIdAgeRange = "PersonalIdAgeRange";

    public const string CNPersonalIdIsValid = "CNPersonalIdIsValid";

    public const string CNBankNumberIsQualify = "CNBankNumberIsQualify";

    public const string MetadataSizeIsValid = "MetadataSizeIsValid";

    public const string PaperCheckEnabled = "PaperCheckEnabled";

    public const string CNBeneficiaryIsValid = "CNBeneficiaryIsValid";

    public const string CNBeneficiaryCompanyIsValid = "CNBeneficiaryCompanyIsValid";

    public const string JPBranchCodeIsReal = "JPBranchCodeIsReal";

    public const string RecipientIsAccountUBO = "RecipientIsAccountUBO";

    public const string MyBankDateSharingIsEnabled = "MyBankDateSharingIsEnabled";

    public const string MyBankPaymentCollectionIsEnabled = "MyBankPaymentCollectionIsEnabled";

    public const string CABranchCodeIsReal = "CABranchCodeIsReal";

    public const string SecurityQuestionAnswerRequired = "SecurityQuestionAnswerRequired";

    public const string StablecoinWalletNetworkIsValid = "StablecoinWalletNetworkIsValid";
}
