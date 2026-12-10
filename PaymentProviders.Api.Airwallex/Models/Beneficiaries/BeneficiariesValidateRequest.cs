using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The partial payer creation request. Any subset of fields can be supplied, starting at an empty object (<c>{}</c>).</summary>
public class BeneficiariesValidateRequest
{
    /// <summary>Details of the beneficiary.</summary>
    [JsonProperty("beneficiary")]
    public BeneficiariesValidateRequestBeneficiary? Beneficiary { get; set; }

    /// <summary>Nickname of the beneficiary.</summary>
    [JsonProperty("nickname")]
    public string? Nickname { get; set; }

    /// <summary>The payer entity type that will be used for transfers being made to this beneficiary. This is required to accurately capture and validate appropriate data for compliance reasons. Defaults to <c>COMPANY</c>.</summary>
    /// <seealso cref="PayerEntityType"/>
    [JsonProperty("payer_entity_type")]
    public string? PayerEntityType { get; set; }

    /// <summary>Whether the beneficiary can be exempted from SCA when applicable.</summary>
    [JsonProperty("sca_exemptible")]
    public bool? ScaExemptible { get; set; }

    /// <summary>Transfer method needs to be specified to ensure that accurate banking details are captured and validated for the specified transfer method. This is required for timely and accurate delivery of funds to the beneficiary account. Should be one of the following: <c>SWIFT</c>, <c>LOCAL</c>.</summary>
    /// <seealso cref="TransferMethods"/>
    [JsonProperty("transfer_methods")]
    public List<string>? TransferMethods { get; set; }

    /// <summary>Reason for the transfer instruction being made to this beneficiary.</summary>
    [JsonProperty("transfer_reason")]
    public string? TransferReason { get; set; }
}
