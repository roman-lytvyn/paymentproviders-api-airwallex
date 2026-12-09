using PaymentProviders.Api.Airwallex.Models;

namespace PaymentProviders.Api.Airwallex.IntegrationTests;

public class BillingTests : TestsBase
{
	[Test]
	public async Task Product_IsCreatedReadChangedAndListed()
	{
		var products = Client.Products;
		var id = Ok(await products.CreateAsync(new ProductsCreateRequest { RequestId = RequestId(), Name = Unique("product"), Description = "Test product", Active = true })).Value!.Id!;

		Assert.That(Ok(await products.GetAsync(id)).Value!.Description, Is.EqualTo("Test product"));
		Assert.That(Ok(await products.UpdateAsync(id, new ProductsUpdateRequest { Description = "Changed" })).Value!.Description, Is.EqualTo("Changed"));
		Ok(await products.ListAsync());
	}

	[Test]
	public async Task Price_IsCreatedReadChangedAndListed()
	{
		var product = Ok(await Client.Products.CreateAsync(new ProductsCreateRequest { RequestId = RequestId(), Name = Unique("product") })).Value!.Id!;
		var prices = Client.Prices;
		var id = Ok(await prices.CreateAsync(new PricesCreateRequest
		{
			RequestId = RequestId(),
			ProductId = product,
			Currency = AirwallexCurrencies.Usd,
			PricingModel = "FLAT",
			BillingType = "IN_ADVANCE",
			FlatAmount = 12.5m,
			Recurring = new PricesCreateRequestRecurring { Period = 1, PeriodUnit = PeriodUnit.Month }
		})).Value!.Id!;

		Assert.That(Ok(await prices.GetAsync(id)).Value!.Currency, Is.EqualTo(AirwallexCurrencies.Usd));
		Ok(await prices.UpdateAsync(id, new PricesUpdateRequest { Description = "Monthly" }));
		Ok(await prices.ListAsync());
	}

	[Test]
	public async Task BillingCustomer_IsCreatedReadChangedAndListed()
	{
		var customers = Client.BillingCustomers;
		var id = Ok(await customers.CreateAsync(new BillingCustomersCreateRequest { RequestId = RequestId(), Name = "Jane Doe", Email = Email(), Type = "INDIVIDUAL" })).Value!.Id!;

		Assert.That(Ok(await customers.GetAsync(id)).Value!.Name, Is.EqualTo("Jane Doe"));
		Assert.That(Ok(await customers.UpdateAsync(id, new BillingCustomersUpdateRequest { Name = "Janet Doe" })).Value!.Name, Is.EqualTo("Janet Doe"));
		Ok(await customers.ListAsync());
	}

	[Test]
	public async Task Coupon_IsCreatedReadChangedAndListed()
	{
		var coupons = Client.Coupons;
		var id = Ok(await coupons.CreateAsync(new CouponsCreateRequest
		{
			RequestId = RequestId(),
			Name = Unique("coupon"),
			DiscountModel = DiscountModel.Percentage,
			PercentageOff = 10,
			DurationType = "ONCE"
		})).Value!.Id!;

		Ok(await coupons.GetAsync(id));
		Ok(await coupons.UpdateAsync(id, new CouponsUpdateRequest { Description = "Ten percent" }));
		Ok(await coupons.ListAsync());
	}

	[Test]
	public async Task Meter_IsCreatedChangedArchivedAndRestored()
	{
		var meters = Client.Meters;
		var id = Ok(await meters.CreateAsync(new MetersCreateRequest
		{
			RequestId = RequestId(),
			Name = Unique("meter"),
			EventName = Unique("event"),
			AggregationMethod = MetersCreateRequestAggregationMethod.Sum,
			AggregationProperty = "units"
		})).Value!.Id!;

		Ok(await meters.GetAsync(id));
		Ok(await meters.UpdateAsync(id, new MetersUpdateRequest { Description = "Units used" }));
		Ok(await meters.ArchiveAsync(id));
		Ok(await meters.RestoreAsync(id));
		Ok(await meters.ListAsync());
	}

	[Test]
	public async Task UnknownProduct_IsNotFound()
	{
		Refused(await Client.Products.GetAsync("prd_does_not_exist"), System.Net.HttpStatusCode.NotFound, System.Net.HttpStatusCode.BadRequest);
	}
}
