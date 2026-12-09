using PaymentProviders.Api.Airwallex.Services;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex;

public sealed partial class AirwallexApiClient
{
    public AccountCapabilitiesService AccountCapabilities { get; private set; } = null!;

    public AccountingFieldValuesService AccountingFieldValues { get; private set; } = null!;

    public AccountingFieldsService AccountingFields { get; private set; } = null!;

    public GeneralLedgerAccountsService GeneralLedgerAccounts { get; private set; } = null!;

    public TaxCodesService TaxCodes { get; private set; } = null!;

    public EmbeddedComponentsService EmbeddedComponents { get; private set; } = null!;

    public BillingCheckoutsService BillingCheckouts { get; private set; } = null!;

    public CouponsService Coupons { get; private set; } = null!;

    public CreditNotesService CreditNotes { get; private set; } = null!;

    public BillingCustomersService BillingCustomers { get; private set; } = null!;

    public InvoicesService Invoices { get; private set; } = null!;

    public MetersService Meters { get; private set; } = null!;

    public PaymentSourcesService PaymentSources { get; private set; } = null!;

    public PricesService Prices { get; private set; } = null!;

    public ProductsService Products { get; private set; } = null!;

    public SubscriptionsService Subscriptions { get; private set; } = null!;

    public BillingTransactionsService BillingTransactions { get; private set; } = null!;

    public UsageEventsService UsageEvents { get; private set; } = null!;

    public ConfirmationLettersService ConfirmationLetters { get; private set; } = null!;

    public BalancesService Balances { get; private set; } = null!;

    public DepositsService Deposits { get; private set; } = null!;

    public DirectDebitsService DirectDebits { get; private set; } = null!;

    public GlobalAccountsService GlobalAccounts { get; private set; } = null!;

    public LinkedAccountsService LinkedAccounts { get; private set; } = null!;

    public FinancialReportsService FinancialReports { get; private set; } = null!;

    public FinancialTransactionsService FinancialTransactions { get; private set; } = null!;

    public SettlementsService Settlements { get; private set; } = null!;

    public CardTransactionEventsService CardTransactionEvents { get; private set; } = null!;

    public CardTransactionLifecyclesService CardTransactionLifecycles { get; private set; } = null!;

    public CardTransactionsService CardTransactions { get; private set; } = null!;

    public CardholdersService Cardholders { get; private set; } = null!;

    public CardsService Cards { get; private set; } = null!;

    public IssuingConfigService IssuingConfig { get; private set; } = null!;

    public DigitalWalletTokensService DigitalWalletTokens { get; private set; } = null!;

    public MerchantBrandsService MerchantBrands { get; private set; } = null!;

    public TransactionDisputesService TransactionDisputes { get; private set; } = null!;

    public PaymentAcceptanceConfigService PaymentAcceptanceConfig { get; private set; } = null!;

    public ConversionQuotesService ConversionQuotes { get; private set; } = null!;

    public CustomerBalanceTransactionsService CustomerBalanceTransactions { get; private set; } = null!;

    public CustomersService Customers { get; private set; } = null!;

    public CustomsDeclarationsService CustomsDeclarations { get; private set; } = null!;

    public FundsSplitReversalsService FundsSplitReversals { get; private set; } = null!;

    public FundsSplitsService FundsSplits { get; private set; } = null!;

    public PaymentAttemptsService PaymentAttempts { get; private set; } = null!;

    public PaymentConsentsService PaymentConsents { get; private set; } = null!;

    public PaymentDisputesService PaymentDisputes { get; private set; } = null!;

    public PaymentIntentsService PaymentIntents { get; private set; } = null!;

    public PaymentLinksService PaymentLinks { get; private set; } = null!;

    public PaymentMethodsService PaymentMethods { get; private set; } = null!;

    public PaymentAcceptanceReferenceDataService PaymentAcceptanceReferenceData { get; private set; } = null!;

    public RefundsService Refunds { get; private set; } = null!;

    public SettlementRecordsService SettlementRecords { get; private set; } = null!;

    public TerminalsService Terminals { get; private set; } = null!;

    public BatchTransfersService BatchTransfers { get; private set; } = null!;

    public BeneficiariesService Beneficiaries { get; private set; } = null!;

    public PayersService Payers { get; private set; } = null!;

    public TransfersService Transfers { get; private set; } = null!;

    public FraudFeedbackService FraudFeedback { get; private set; } = null!;

    public RequestsForInformationService RequestsForInformation { get; private set; } = null!;

    public SellersService Sellers { get; private set; } = null!;

    public WatchlistService Watchlist { get; private set; } = null!;

    public AccountsService Accounts { get; private set; } = null!;

    public PlatformChargesService PlatformCharges { get; private set; } = null!;

    public ConnectedAccountTransfersService ConnectedAccountTransfers { get; private set; } = null!;

    public HostedFlowsService HostedFlows { get; private set; } = null!;

    public InvitationLinksService InvitationLinks { get; private set; } = null!;

    public OffboardingsService Offboardings { get; private set; } = null!;

    public PlatformLiquidityProgramsService PlatformLiquidityPrograms { get; private set; } = null!;

    public PlatformReportsService PlatformReports { get; private set; } = null!;

    public PSPSettlementDepositsService PSPSettlementDeposits { get; private set; } = null!;

    public PSPSettlementIntentsService PSPSettlementIntents { get; private set; } = null!;

    public PSPSettlementSplitsService PSPSettlementSplits { get; private set; } = null!;

    public ActivityLogService ActivityLog { get; private set; } = null!;

    public SimulatedAccountsService SimulatedAccounts { get; private set; } = null!;

    public SimulatedBillingService SimulatedBilling { get; private set; } = null!;

    public SimulatedDepositsService SimulatedDeposits { get; private set; } = null!;

    public SimulatedIssuingService SimulatedIssuing { get; private set; } = null!;

    public SimulatedLinkedAccountsService SimulatedLinkedAccounts { get; private set; } = null!;

    public SimulatedOffboardingsService SimulatedOffboardings { get; private set; } = null!;

    public SimulatedPaymentAcceptanceService SimulatedPaymentAcceptance { get; private set; } = null!;

    public SimulatedRequestsForInformationService SimulatedRequestsForInformation { get; private set; } = null!;

    public SimulatedTerminalsService SimulatedTerminals { get; private set; } = null!;

    public SimulatedTransfersService SimulatedTransfers { get; private set; } = null!;

    public BillsService Bills { get; private set; } = null!;

    public ExpensesService Expenses { get; private set; } = null!;

    public PurchaseOrdersService PurchaseOrders { get; private set; } = null!;

    public ReimbursementsService Reimbursements { get; private set; } = null!;

    public VendorsService Vendors { get; private set; } = null!;

    public ConnectedStoresService ConnectedStores { get; private set; } = null!;

    public FilesService Files { get; private set; } = null!;

    public ReferenceDataService ReferenceData { get; private set; } = null!;

    public ConversionService Conversion { get; private set; } = null!;

    public ConversionAmendmentsService ConversionAmendments { get; private set; } = null!;

    public QuotesService Quotes { get; private set; } = null!;

    public RatesService Rates { get; private set; } = null!;

    public WebhooksService Webhooks { get; private set; } = null!;

    private void CreateServices(AirwallexTransport transport)
    {
        AccountCapabilities = new AccountCapabilitiesService(transport);
        AccountingFieldValues = new AccountingFieldValuesService(transport);
        AccountingFields = new AccountingFieldsService(transport);
        GeneralLedgerAccounts = new GeneralLedgerAccountsService(transport);
        TaxCodes = new TaxCodesService(transport);
        EmbeddedComponents = new EmbeddedComponentsService(transport);
        BillingCheckouts = new BillingCheckoutsService(transport);
        Coupons = new CouponsService(transport);
        CreditNotes = new CreditNotesService(transport);
        BillingCustomers = new BillingCustomersService(transport);
        Invoices = new InvoicesService(transport);
        Meters = new MetersService(transport);
        PaymentSources = new PaymentSourcesService(transport);
        Prices = new PricesService(transport);
        Products = new ProductsService(transport);
        Subscriptions = new SubscriptionsService(transport);
        BillingTransactions = new BillingTransactionsService(transport);
        UsageEvents = new UsageEventsService(transport);
        ConfirmationLetters = new ConfirmationLettersService(transport);
        Balances = new BalancesService(transport);
        Deposits = new DepositsService(transport);
        DirectDebits = new DirectDebitsService(transport);
        GlobalAccounts = new GlobalAccountsService(transport);
        LinkedAccounts = new LinkedAccountsService(transport);
        FinancialReports = new FinancialReportsService(transport);
        FinancialTransactions = new FinancialTransactionsService(transport);
        Settlements = new SettlementsService(transport);
        CardTransactionEvents = new CardTransactionEventsService(transport);
        CardTransactionLifecycles = new CardTransactionLifecyclesService(transport);
        CardTransactions = new CardTransactionsService(transport);
        Cardholders = new CardholdersService(transport);
        Cards = new CardsService(transport);
        IssuingConfig = new IssuingConfigService(transport);
        DigitalWalletTokens = new DigitalWalletTokensService(transport);
        MerchantBrands = new MerchantBrandsService(transport);
        TransactionDisputes = new TransactionDisputesService(transport);
        PaymentAcceptanceConfig = new PaymentAcceptanceConfigService(transport);
        ConversionQuotes = new ConversionQuotesService(transport);
        CustomerBalanceTransactions = new CustomerBalanceTransactionsService(transport);
        Customers = new CustomersService(transport);
        CustomsDeclarations = new CustomsDeclarationsService(transport);
        FundsSplitReversals = new FundsSplitReversalsService(transport);
        FundsSplits = new FundsSplitsService(transport);
        PaymentAttempts = new PaymentAttemptsService(transport);
        PaymentConsents = new PaymentConsentsService(transport);
        PaymentDisputes = new PaymentDisputesService(transport);
        PaymentIntents = new PaymentIntentsService(transport);
        PaymentLinks = new PaymentLinksService(transport);
        PaymentMethods = new PaymentMethodsService(transport);
        PaymentAcceptanceReferenceData = new PaymentAcceptanceReferenceDataService(transport);
        Refunds = new RefundsService(transport);
        SettlementRecords = new SettlementRecordsService(transport);
        Terminals = new TerminalsService(transport);
        BatchTransfers = new BatchTransfersService(transport);
        Beneficiaries = new BeneficiariesService(transport);
        Payers = new PayersService(transport);
        Transfers = new TransfersService(transport);
        FraudFeedback = new FraudFeedbackService(transport);
        RequestsForInformation = new RequestsForInformationService(transport);
        Sellers = new SellersService(transport);
        Watchlist = new WatchlistService(transport);
        Accounts = new AccountsService(transport);
        PlatformCharges = new PlatformChargesService(transport);
        ConnectedAccountTransfers = new ConnectedAccountTransfersService(transport);
        HostedFlows = new HostedFlowsService(transport);
        InvitationLinks = new InvitationLinksService(transport);
        Offboardings = new OffboardingsService(transport);
        PlatformLiquidityPrograms = new PlatformLiquidityProgramsService(transport);
        PlatformReports = new PlatformReportsService(transport);
        PSPSettlementDeposits = new PSPSettlementDepositsService(transport);
        PSPSettlementIntents = new PSPSettlementIntentsService(transport);
        PSPSettlementSplits = new PSPSettlementSplitsService(transport);
        ActivityLog = new ActivityLogService(transport);
        SimulatedAccounts = new SimulatedAccountsService(transport);
        SimulatedBilling = new SimulatedBillingService(transport);
        SimulatedDeposits = new SimulatedDepositsService(transport);
        SimulatedIssuing = new SimulatedIssuingService(transport);
        SimulatedLinkedAccounts = new SimulatedLinkedAccountsService(transport);
        SimulatedOffboardings = new SimulatedOffboardingsService(transport);
        SimulatedPaymentAcceptance = new SimulatedPaymentAcceptanceService(transport);
        SimulatedRequestsForInformation = new SimulatedRequestsForInformationService(transport);
        SimulatedTerminals = new SimulatedTerminalsService(transport);
        SimulatedTransfers = new SimulatedTransfersService(transport);
        Bills = new BillsService(transport);
        Expenses = new ExpensesService(transport);
        PurchaseOrders = new PurchaseOrdersService(transport);
        Reimbursements = new ReimbursementsService(transport);
        Vendors = new VendorsService(transport);
        ConnectedStores = new ConnectedStoresService(transport);
        Files = new FilesService(transport);
        ReferenceData = new ReferenceDataService(transport);
        Conversion = new ConversionService(transport);
        ConversionAmendments = new ConversionAmendmentsService(transport);
        Quotes = new QuotesService(transport);
        Rates = new RatesService(transport);
        Webhooks = new WebhooksService(transport);
    }
}
