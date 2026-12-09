namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Sub type of the program - This is used for specific products under the defined program types. e.g <c>B2B_TRAVEL</c> which designates BINs for travel use cases (E.g OTAs).</summary>
public static class NonPciCardProgramSubType
{
    public const string GoodFundsCredit = "GOOD_FUNDS_CREDIT";

    public const string B2bTravel = "B2B_TRAVEL";

    public const string Unknown = "UNKNOWN";
}
