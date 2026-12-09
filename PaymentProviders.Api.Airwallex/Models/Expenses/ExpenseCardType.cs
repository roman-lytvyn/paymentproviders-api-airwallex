namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Identifies whether the expense was made using a company card or an employee card. Possible values are <c>COMPANY</c> and <c>EMPLOYEE</c>.</summary>
public static class ExpenseCardType
{
    /// <summary>Expense made using a company card.</summary>
    public const string Company = "COMPANY";

    /// <summary>Expense made using an employee card.</summary>
    public const string Employee = "EMPLOYEE";
}
