using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>What Airwallex knows about the issuer range of a card number.</summary>
public class IssuerAccountRangeForMerchant
{
	[JsonProperty("card_brand")]
	public string? CardBrand { get; set; }

	[JsonProperty("card_type")]
	public string? CardType { get; set; }

	[JsonProperty("commercial_card")]
	public bool? CommercialCard { get; set; }

	[JsonProperty("issuer_country_code")]
	public string? IssuerCountryCode { get; set; }

	[JsonProperty("issuer_name")]
	public string? IssuerName { get; set; }

	[JsonProperty("product_code")]
	public string? ProductCode { get; set; }

	[JsonProperty("product_description")]
	public string? ProductDescription { get; set; }

	[JsonProperty("product_subtype_code")]
	public string? ProductSubtypeCode { get; set; }

	[JsonProperty("product_subtype_description")]
	public string? ProductSubtypeDescription { get; set; }
}
