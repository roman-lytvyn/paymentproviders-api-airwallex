using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>BACS Direct Debit mandate information.</summary>
public class BacsDirectDebitMandate
{
    /// <summary>Reference of the Direct Debit instrument.</summary>
    [JsonProperty("ddi_reference")]
    public string? DdiReference { get; set; }

    /// <summary>A unique six-digit number used to identify a business paying or receiving money through a Bacs Direct Debit transaction.</summary>
    [JsonProperty("service_user_number")]
    public string? ServiceUserNumber { get; set; }
}
