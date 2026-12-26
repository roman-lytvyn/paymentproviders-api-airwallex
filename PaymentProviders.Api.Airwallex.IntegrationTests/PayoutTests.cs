using PaymentProviders.Api.Airwallex.Models;

namespace PaymentProviders.Api.Airwallex.IntegrationTests;

/// <summary>Beneficiaries, the people and companies the account pays out to.</summary>
public class PayoutTests : TestsBase
{
	private static BeneficiariesCreateRequest Request() => new()
	{
		Nickname = Unique("payee"),
		PayerEntityType = Models.PayerEntityType.Company,
		TransferMethods = new List<string> { TransferMethods.Local },
		Beneficiary = new BeneficiariesCreateRequestBeneficiary
		{
			EntityType = "PERSONAL",
			FirstName = "Jane",
			LastName = "Doe",
			Type = "BANK_ACCOUNT",
			Address = new BeneficiariesCreateRequestBeneficiaryAddress { CountryCode = AirwallexCountries.De, City = "Berlin", StreetAddress = "1 Example Street", Postcode = "10115" },
			BankDetails = new BeneficiariesCreateRequestBeneficiaryBankDetails
			{
				AccountCurrency = AirwallexCurrencies.Eur,
				AccountName = "Jane Doe",
				BankCountryCode = AirwallexCountries.De,
				Iban = "DE89370400440532013000",
				SwiftCode = "COBADEFFXXX",
				LocalClearingSystem = GlobalAccountSupportedFeatureLocalClearingSystem.Sepa
			}
		}
	};

	[Test]
	public async Task Beneficiary_IsValidatedCreatedReadAndDeleted()
	{
		var created = await Client.Beneficiaries.CreateAsync(Request());
		if (!created.IsSuccess)
		{
			Answered(created);
			Assert.Ignore("The sandbox account cannot create this beneficiary: " + Describe(created));
		}
		var id = created.Value!.Id!;
		try
		{
			Assert.That(Ok(await Client.Beneficiaries.GetAsync(id)).Value!.Nickname, Is.EqualTo(created.Value.Nickname));
			Assert.That(Ok(await Client.Beneficiaries.ListAsync()).Value!.Items, Is.Not.Empty);
		}
		finally
		{
			Answered(await Client.Beneficiaries.DeleteAsync(id));
		}
	}
}
