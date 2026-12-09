namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The purpose of the card's usage. Only available for expense cards.</summary>
public static class NonPciCardPurpose
{
    public const string Subscriptions = "SUBSCRIPTIONS";

    public const string OfficeSupplies = "OFFICE_SUPPLIES";

    public const string MarketingExpenses = "MARKETING_EXPENSES";

    public const string TravelExpenses = "TRAVEL_EXPENSES";

    public const string ClientExpenses = "CLIENT_EXPENSES";

    public const string TeamExpenses = "TEAM_EXPENSES";

    public const string OnlinePurchasing = "ONLINE_PURCHASING";

    public const string BusinessExpenses = "BUSINESS_EXPENSES";

    public const string Other = "OTHER";
}
