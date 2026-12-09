using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class GlobalAccountsGenerateStatementLetterRequest
{
    /// <summary>Type of account statement. One of <c>AMAZON</c>, <c>EBAY</c>, <c>COUPANG</c>, <c>GENERAL</c>.</summary>
    [JsonProperty("account_statement_type")]
    public string? AccountStatementType { get; set; }

    /// <summary>If account statement type is one of <c>AMAZON</c>, <c>EBAY</c>, <c>COUPANG</c>, the registration info field is required.</summary>
    [JsonProperty("registration_info")]
    public GlobalAccountsGenerateStatementLetterRequestRegistrationInfo? RegistrationInfo { get; set; }
}
