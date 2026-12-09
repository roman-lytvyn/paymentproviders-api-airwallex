namespace PaymentProviders.Api.Airwallex.IntegrationTests;

/// <summary>Every operation that lists or reads without needing an id, against the sandbox account.</summary>
public class ListTests : TestsBase
{
	private static readonly object[][] Lists =
	{
		new object[] { "AccountCapabilities.ListFundingLimits", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.AccountCapabilities.ListFundingLimitsAsync()) },
		new object[] { "AccountingFieldValues.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.AccountingFieldValues.ListAsync()) },
		new object[] { "AccountingFields.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.AccountingFields.ListAsync()) },
		new object[] { "Accounts.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Accounts.ListAsync()) },
		new object[] { "Balances.ListCurrent", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Balances.ListCurrentAsync()) },
		new object[] { "Balances.ListHistory", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Balances.ListHistoryAsync()) },
		new object[] { "BatchTransfers.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.BatchTransfers.ListAsync()) },
		new object[] { "Beneficiaries.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Beneficiaries.ListAsync()) },
		new object[] { "BillingCheckouts.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.BillingCheckouts.ListAsync()) },
		new object[] { "BillingCustomers.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.BillingCustomers.ListAsync()) },
		new object[] { "Bills.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Bills.ListAsync()) },
		new object[] { "CardTransactionEvents.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.CardTransactionEvents.ListAsync()) },
		new object[] { "CardTransactionLifecycles.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.CardTransactionLifecycles.ListAsync()) },
		new object[] { "CardTransactions.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.CardTransactions.ListAsync()) },
		new object[] { "Cardholders.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Cardholders.ListAsync()) },
		new object[] { "Cards.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Cards.ListAsync()) },
		new object[] { "ConnectedAccountTransfers.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.ConnectedAccountTransfers.ListAsync()) },
		new object[] { "ConnectedStores.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.ConnectedStores.ListAsync()) },
		new object[] { "Conversion.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Conversion.ListAsync()) },
		new object[] { "Coupons.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Coupons.ListAsync()) },
		new object[] { "CreditNotes.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.CreditNotes.ListAsync()) },
		new object[] { "Customers.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Customers.ListAsync()) },
		new object[] { "Deposits.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Deposits.ListAsync()) },
		new object[] { "DigitalWalletTokens.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.DigitalWalletTokens.ListAsync()) },
		new object[] { "DirectDebits.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.DirectDebits.ListAsync()) },
		new object[] { "Expenses.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Expenses.ListAsync()) },
		new object[] { "FinancialReports.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.FinancialReports.ListAsync()) },
		new object[] { "FinancialTransactions.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.FinancialTransactions.ListAsync()) },
		new object[] { "GeneralLedgerAccounts.ListGLAccounts", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.GeneralLedgerAccounts.ListGLAccountsAsync()) },
		new object[] { "GlobalAccounts.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.GlobalAccounts.ListAsync()) },
		new object[] { "Invoices.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Invoices.ListAsync()) },
		new object[] { "IssuingConfig.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.IssuingConfig.ListAsync()) },
		new object[] { "LinkedAccounts.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.LinkedAccounts.ListAsync()) },
		new object[] { "MerchantBrands.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.MerchantBrands.ListAsync()) },
		new object[] { "Meters.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Meters.ListAsync()) },
		new object[] { "PSPSettlementDeposits.ListPspSettlement", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.PSPSettlementDeposits.ListPspSettlementAsync()) },
		new object[] { "PSPSettlementIntents.ListPspSettlement", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.PSPSettlementIntents.ListPspSettlementAsync()) },
		new object[] { "PSPSettlementSplits.ListPspSettlement", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.PSPSettlementSplits.ListPspSettlementAsync()) },
		new object[] { "Payers.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Payers.ListAsync()) },
		new object[] { "PaymentAcceptanceConfig.ListConvertibleShopperCurrencies", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.PaymentAcceptanceConfig.ListConvertibleShopperCurrenciesAsync()) },
		new object[] { "PaymentAcceptanceConfig.ListMethodTypes", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.PaymentAcceptanceConfig.ListMethodTypesAsync()) },
		new object[] { "PaymentAttempts.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.PaymentAttempts.ListAsync()) },
		new object[] { "PaymentConsents.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.PaymentConsents.ListAsync()) },
		new object[] { "PaymentDisputes.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.PaymentDisputes.ListAsync()) },
		new object[] { "PaymentIntents.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.PaymentIntents.ListAsync()) },
		new object[] { "PaymentLinks.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.PaymentLinks.ListAsync()) },
		new object[] { "PaymentMethods.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.PaymentMethods.ListAsync()) },
		new object[] { "PaymentSources.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.PaymentSources.ListAsync()) },
		new object[] { "PlatformCharges.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.PlatformCharges.ListAsync()) },
		new object[] { "Prices.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Prices.ListAsync()) },
		new object[] { "Products.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Products.ListAsync()) },
		new object[] { "PurchaseOrders.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.PurchaseOrders.ListAsync()) },
		new object[] { "ReferenceData.ListIndustryCategories", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.ReferenceData.ListIndustryCategoriesAsync()) },
		new object[] { "ReferenceData.ListSupportedCurrencies", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.ReferenceData.ListSupportedCurrenciesAsync()) },
		new object[] { "Refunds.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Refunds.ListAsync()) },
		new object[] { "Reimbursements.ListReports", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Reimbursements.ListReportsAsync()) },
		new object[] { "RequestsForInformation.ListRfi", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.RequestsForInformation.ListRfiAsync()) },
		new object[] { "SimulatedTerminals.ListPaymentScenarios", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.SimulatedTerminals.ListPaymentScenariosAsync()) },
		new object[] { "Subscriptions.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Subscriptions.ListAsync()) },
		new object[] { "TaxCodes.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.TaxCodes.ListAsync()) },
		new object[] { "Terminals.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Terminals.ListAsync()) },
		new object[] { "TransactionDisputes.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.TransactionDisputes.ListAsync()) },
		new object[] { "Transfers.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Transfers.ListAsync()) },
		new object[] { "Vendors.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Vendors.ListAsync()) },
		new object[] { "Watchlist.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Watchlist.ListAsync()) },
		new object[] { "Webhooks.List", (Func<AirwallexApiClient, Task<AirwallexResponse>>)(async c => await c.Webhooks.ListAsync()) },
	};

	[TestCaseSource(nameof(Lists))]
	public async Task Operation_AnswersWithAPage(string name, Func<AirwallexApiClient, Task<AirwallexResponse>> call)
	{
		var response = await call(Client);

		Assert.That(response.IsSuccess, Is.True, $"{name}: {Describe(response)}");
	}
}
