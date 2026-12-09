using PaymentProviders.Api.Airwallex.Models;

namespace PaymentProviders.Api.Airwallex.IntegrationTests;

/// <summary>Rate quotes and conversions between wallet currencies.</summary>
public class FxTests : TestsBase
{
	[Test]
	public async Task Quote_IsCreatedAndRead()
	{
		var quote = Ok(await Client.Quotes.CreateAsync(new QuotesCreateRequest { SellCurrency = AirwallexCurrencies.Usd, BuyCurrency = AirwallexCurrencies.Eur, SellAmount = 100m, Validity = Validity.Min1 })).Value!;

		Assert.That(quote.QuoteId, Is.Not.Empty);
		Assert.That(quote.BuyAmount, Is.GreaterThan(0m));
		Assert.That(Ok(await Client.Quotes.GetAsync(quote.QuoteId!)).Value!.QuoteId, Is.EqualTo(quote.QuoteId));
	}

	[Test]
	public async Task Conversion_IsMadeAtTheQuotedRateOrRefusedForFunds()
	{
		var quote = Ok(await Client.Quotes.CreateAsync(new QuotesCreateRequest { SellCurrency = AirwallexCurrencies.Usd, BuyCurrency = AirwallexCurrencies.Eur, SellAmount = 1m, Validity = Validity.Min1 })).Value!;
		var conversion = await Client.Conversion.CreateAsync(new ConversionCreateRequest { RequestId = RequestId(), SellCurrency = AirwallexCurrencies.Usd, BuyCurrency = AirwallexCurrencies.Eur, SellAmount = "1", QuoteId = quote.QuoteId });

		Answered(conversion);
		if (conversion.IsSuccess)
			Assert.That(Ok(await Client.Conversion.GetAsync(conversion.Value!.ConversionId!)).Value!.QuoteId, Is.EqualTo(quote.QuoteId));
	}

	[Test]
	public async Task ConversionWithoutAmount_IsRefusedWithAnError()
	{
		Refused(await Client.Conversion.CreateAsync(new ConversionCreateRequest { RequestId = RequestId(), SellCurrency = AirwallexCurrencies.Usd, BuyCurrency = AirwallexCurrencies.Eur }), System.Net.HttpStatusCode.BadRequest);
	}
}
