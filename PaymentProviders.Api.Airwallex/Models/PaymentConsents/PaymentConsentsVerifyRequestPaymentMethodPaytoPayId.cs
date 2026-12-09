using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentConsentsVerifyRequestPaymentMethodPaytoPayId
{
    /// <summary>11 digits number to identify the Pay Id. Required when <c>phone_number</c>, <c>owner_email</c>, and <c>organisation_id</c> is null.</summary>
    [JsonProperty("australian_business_number")]
    public string? AustralianBusinessNumber { get; set; }

    /// <summary>The organisation id of the recipient. The Pay ID must be in the format of <c>payid:airwallex.com</c>.</summary>
    [JsonProperty("organisation_id")]
    public string? OrganisationId { get; set; }

    /// <summary>owner email to identify the Pay Id. Required when <c>phone_number</c>, <c>australian_business_number</c>, and <c>organisation_id</c> is null.</summary>
    [JsonProperty("owner_email")]
    public string? OwnerEmail { get; set; }

    /// <summary>Payer name of the Pay Id.</summary>
    [JsonProperty("payer_name")]
    public string? PayerName { get; set; }

    /// <summary>The phone number of the Pay Id. Required when <c>owner_email</c>, <c>australian_business_number</c>, and <c>organisation_id</c> is null.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }
}
