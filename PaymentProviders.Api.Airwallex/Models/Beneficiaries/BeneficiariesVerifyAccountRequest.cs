using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class BeneficiariesVerifyAccountRequest
{
    /// <summary>Beneficiary's bank account details where the payment will be credited.</summary>
    [JsonProperty("bank_details")]
    public BeneficiariesVerifyAccountRequestBankDetails? BankDetails { get; set; }

    /// <summary>Entity type of the beneficiary, i.e., COMPANY, PERSONAL.</summary>
    [JsonProperty("entity_type")]
    public string? EntityType { get; set; }

    /// <summary>Transfer method, i.e., SWIFT, LOCAL.</summary>
    [JsonProperty("transfer_method")]
    public string? TransferMethod { get; set; }
}
