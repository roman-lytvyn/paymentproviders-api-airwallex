using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class ConnectedAccountTransfersCreateRequest
{
    /// <summary>Additional information about the transaction.</summary>
    [JsonProperty("additional_info")]
    public ConnectedAccountTransfersCreateRequestAdditionalInfo? AdditionalInfo { get; set; }

    /// <summary>Amount of the transfer in <c>currency</c>, representing how much to transfer.</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>Currency (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Airwallex account unique identifier.</summary>
    [JsonProperty("destination")]
    public string? Destination { get; set; }

    /// <summary>Reason for the transfer instruction. One of: <c>wages_salary</c>, <c>donation_charitable_contribution</c>, <c>personal_remittance</c>, <c>transfer_to_own_account</c>, <c>pension</c>, <c>family_support</c>, <c>living_expenses</c>, <c>education_training</c>, <c>travel</c>, <c>investment_proceeds</c>, <c>investment_capital</c>, <c>loan_credit_repayment</c>, <c>taxes</c>, <c>goods_purchased</c>, <c>business_expenses</c>, <c>medical_services</c>, <c>professional_business_services</c>, <c>technical_services</c>, <c>other_services</c>, <c>construction</c>, <c>freight</c>, <c>real_estate</c>.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>User specified reference that will be displayed to the beneficiary. 1-140 characters long.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>Unique request identifier. 1-50 characters long.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
