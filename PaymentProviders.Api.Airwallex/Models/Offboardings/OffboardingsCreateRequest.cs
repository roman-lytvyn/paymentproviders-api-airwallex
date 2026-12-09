using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class OffboardingsCreateRequest
{
    /// <summary>Optional comment providing additional context for the offboarding request.</summary>
    [JsonProperty("comment")]
    public string? Comment { get; set; }

    /// <summary>Reason code for offboarding the connected account. Possible values: * <c>COMMERCIAL_DECISION</c>: Account closure due to a commercial factors, such as account inactivity, low profitability, or other business-strategy reasons. * <c>INCOMPLETE_ONBOARDING_KYC</c>: The account holder signed up but did not complete KYC within specific timeframe. * <c>COMPANY_DISSOLVED_OR_LIQUIDATING</c>: The associated company has been dissolved or entered liquidation. * <c>POLICY_VIOLATION</c>: Offboarding due to a breach of the Acceptable Use Policy or Terms of Service. This includes operating an unsupported business model (e.g., prohibited industry, unsupported country) or actively misusing the account (e.g., personal use, circumvention of controls). * <c>FRAUDULENT_ACTIVITY</c>: Offboarding due to evidence of fraud. Some examples: application fraud (stolen/fake identity), merchant fraud, payment fraud, or card testing. * <c>SANCTIONS_EXPOSURE</c>: Offboarding due to a confirmed sanctions link or exposure, violating global sanctions policies. * <c>SUSPECTED_MONEY_LAUNDERING_OR_TERRORIST_FINANCING</c>: Offboarding due to suspicion of Money Laundering (ML), Terrorist Financing (TF), or other serious financial crimes, based on transaction patterns, unclear source of funds/wealth, or links to illicit activities (e.g., human trafficking, shell companies). * <c>REPUTATIONAL_RISK_OR_ADVERSE_MEDIA</c>: Offboarding due to negative public information (adverse media) or other factors that pose a significant reputational risk to Airwallex, even if not directly linked to a confirmed financial crime. * <c>NOT_COMPLY_WITH_ONGOING_REVIEWS</c>: Offboarding due to repeated failure to respond to Risk and Compliance-related Requests for Information (RFI) or Customer Due Diligence (CDD) reviews regarding their account activity. * <c>LINKAGE_TO_HIGH_RISK_CLIENT</c>: Offboarding due to a confirmed connection (e.g., shared ownership, validated linked devices) to another entity that has been flagged or offboarded for high-risk activity, such as fraud or financial crime. * <c>OTHER</c>: Client initiated closure or other reason if not listed above.</summary>
    [JsonProperty("reason_code")]
    public string? ReasonCode { get; set; }
}
