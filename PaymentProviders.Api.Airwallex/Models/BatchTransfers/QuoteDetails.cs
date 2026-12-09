using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class QuoteDetails
{
    /// <summary>Total amount beneficiary will need receive quoted in <c>transfer_currency</c>.</summary>
    [JsonProperty("amount_beneficiary_receives")]
    public decimal? AmountBeneficiaryReceives { get; set; }

    /// <summary>Total amount payer need to pays quoted in <c>source_currency</c>.</summary>
    [JsonProperty("amount_payer_pays")]
    public decimal? AmountPayerPays { get; set; }

    /// <summary>Conversion rate. If pure transfer, it will be null.</summary>
    [JsonProperty("client_rate")]
    public decimal? ClientRate { get; set; }

    /// <summary>Currency pair related with the conversion rate. If pure transfer, it will be null.</summary>
    [JsonProperty("currency_pair")]
    public string? CurrencyPair { get; set; }

    /// <summary>Total fee for this quote.</summary>
    [JsonProperty("fee_amount")]
    public decimal? FeeAmount { get; set; }

    /// <summary>Fee currency.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("fee_currency")]
    public string? FeeCurrency { get; set; }

    /// <summary>Source currency, i.e. the currency that the Payer uses to fund the transfer (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("source_currency")]
    public string? SourceCurrency { get; set; }

    /// <summary>Transfer currency, i.e. the currency that the beneficiary receives (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("transfer_currency")]
    public string? TransferCurrency { get; set; }
}
