using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of Bank belong to the person assigned by <c>person_id</c>.</summary>
public class AccountCapabilitiesEnableRequestIndividualDeclarantInfoBankDetails
{
    /// <summary>Bank account number.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Bank name of the Declarant's bank account.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    /// <summary>CNAPS routing code.</summary>
    [JsonProperty("cnaps_code")]
    public string? CnapsCode { get; set; }

    /// <summary>Mobile number associated with the Declarant's bank account.</summary>
    [JsonProperty("mobile_number")]
    public string? MobileNumber { get; set; }
}
