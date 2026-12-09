using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Information for Korean Card.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodCardKoreanCard
{
    /// <summary>A 10-digit business number of the company. Either <c>business_number</c> or <c>date_of_birth</c> must be provided.</summary>
    [JsonProperty("business_number")]
    public string? BusinessNumber { get; set; }

    /// <summary>A 6-digit date of birth in the format of YYMMDD. Either <c>business_number</c> or <c>date_of_birth</c> must be provided.</summary>
    [JsonProperty("date_of_birth")]
    public string? DateOfBirth { get; set; }

    /// <summary>Card password first 2 digits.</summary>
    [JsonProperty("password_first2")]
    public string? PasswordFirst2 { get; set; }
}
