using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class BeneficiaryContact
{
    /// <summary>Details of the beneficiary.</summary>
    [JsonProperty("beneficiary")]
    public PayoutsBeneficiary? Beneficiary { get; set; }

    /// <summary>id used to uniquely identify this beneficiary contact on the Airwallex platform.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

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
}
