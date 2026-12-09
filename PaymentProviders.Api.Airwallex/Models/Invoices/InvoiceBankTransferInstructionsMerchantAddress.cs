using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The recipient's registered business address, used when making an international (SWIFT) transfer. Returned only for SWIFT transfers. Omitted for local transfers.</summary>
public class InvoiceBankTransferInstructionsMerchantAddress
{
    /// <summary>Two-letter ISO 3166-1 country code of the recipient's address.</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>State, province, or region of the recipient's address.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Suburb or city of the recipient's address.</summary>
    [JsonProperty("suburb")]
    public string? Suburb { get; set; }

    /// <summary>Postal or ZIP code of the recipient's address.</summary>
    [JsonProperty("postcode")]
    public string? Postcode { get; set; }

    /// <summary>Street address of the recipient, given as one or more address lines.</summary>
    [JsonProperty("street_address")]
    public List<string>? StreetAddress { get; set; }
}
