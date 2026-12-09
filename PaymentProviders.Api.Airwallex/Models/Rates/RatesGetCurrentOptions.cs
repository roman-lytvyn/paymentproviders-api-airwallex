using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Rates.GetCurrentAsync</c>.</summary>
public class RatesGetCurrentOptions
{
    /// <summary>Amount the client buys in <c>buy_currency</c> (must be blank if <c>sell_amount</c> is specified). Defaults to 10000 if neither <c>buy_amount</c> or <c>sell_amount</c> is specified.</summary>
    public decimal? BuyAmount { get; set; }

    /// <summary>Date on which the conversion will be settled. <c>conversion_date</c> defaults to current date, if funding is available, unless specified.</summary>
    public string? ConversionDate { get; set; }

    /// <summary>Amount the client sells in <c>sell_currency</c> (must be blank if <c>buy_amount</c> is specified).</summary>
    public decimal? SellAmount { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("buy_amount", BuyAmount)
            .Add("conversion_date", ConversionDate)
            .Add("sell_amount", SellAmount)
            .Values;
}
