using PaymentProviders.Api.Airwallex.Models;

namespace PaymentProviders.Api.Airwallex.IntegrationTests;

/// <summary>Accounting fields and tax codes of Airwallex Spend.</summary>
public class AccountingTests : TestsBase
{
	[Test]
	public async Task AccountingField_IsCreatedReadAndChanged()
	{
		var created = await Client.AccountingFields.CreateAsync(new AccountingFieldsCreateRequest { RequestId = RequestId(), Name = AccountingFieldName.CustomField20, NameLabel = "Cost centre" });
		// The account has twenty named slots; one that is taken stays taken.
		if (!created.IsSuccess)
		{
			Answered(created);
			Assert.Ignore("The accounting field slot is already used in the sandbox account.");
		}
		var id = created.Value!.Id!;

		Assert.That(Ok(await Client.AccountingFields.GetAsync(id)).Value!.NameLabel, Is.EqualTo("Cost centre"));
		Answered(await Client.AccountingFields.UpdateAsync(id, new AccountingFieldsUpdateRequest { NameLabel = "Department" }));
	}

	[Test]
	public async Task TaxCode_IsCreatedReadAndChanged()
	{
		var created = Ok(await Client.TaxCodes.CreateAsync(new TaxCodesCreateRequest { RequestId = RequestId(), Value = Unique("vat"), RatePercent = "20", ValueLabel = "VAT 20%" }));
		var id = created.Value!.Id!;

		Assert.That(Ok(await WhenVisibleAsync(() => Client.TaxCodes.GetAsync(id))).Value!.RatePercent, Is.Not.Null);
		Answered(await Client.TaxCodes.UpdateAsync(id, new TaxCodesUpdateRequest { Value = created.Value!.Value, RatePercent = "20", ValueLabel = "VAT twenty" }));
	}

	[Test]
	public async Task UnknownAccountingField_IsRefusedWithAnError()
	{
		Refused(await Client.AccountingFields.GetAsync("00000000-0000-4000-8000-000000000000"), System.Net.HttpStatusCode.NotFound, System.Net.HttpStatusCode.BadRequest);
	}
}
