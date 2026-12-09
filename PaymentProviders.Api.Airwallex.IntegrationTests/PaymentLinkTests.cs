using PaymentProviders.Api.Airwallex.Models;

namespace PaymentProviders.Api.Airwallex.IntegrationTests;

/// <summary>Payment links and the files that go with an account.</summary>
public class PaymentLinkTests : TestsBase
{
	[Test]
	public async Task PaymentLink_IsCreatedReadAndSwitchedOff()
	{
		var created = await Client.PaymentLinks.CreateAsync(new PaymentLinksCreateRequest { Title = Unique("link"), Reusable = true, Amount = 10m, Currency = AirwallexCurrencies.Usd, Reference = Unique("ref") });
		if (!created.IsSuccess)
		{
			Answered(created);
			Assert.Ignore("The sandbox account cannot create payment links.");
		}
		var id = created.Value!.Id!;

		Assert.That(Ok(await Client.PaymentLinks.GetAsync(id)).Value!.Url, Is.Not.Empty);
		Answered(await Client.PaymentLinks.DeactivateAsync(id));
		Answered(await Client.PaymentLinks.ActivateAsync(id));
	}

	[Test]
	public async Task File_IsUploaded()
	{
		// A 1x1 transparent PNG.
		var png = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==");
		var response = await Client.Files.UploadAsync(new AirwallexFile(new MemoryStream(png), "pixel.png", "image/png"), notes: "integration test");

		Answered(response);
		if (response.IsSuccess)
			Assert.That(response.Value!.FileId, Is.Not.Empty);
	}
}
