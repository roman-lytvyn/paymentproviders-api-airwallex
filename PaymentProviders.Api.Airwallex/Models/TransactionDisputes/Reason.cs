namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The reason for raising the dispute. Learn more about the dispute reasons.</summary>
public static class Reason
{
    public const string SuspectedFraud = "SUSPECTED_FRAUD";

    public const string UnauthorizedTransaction = "UNAUTHORIZED_TRANSACTION";

    public const string DuplicatedTransaction = "DUPLICATED_TRANSACTION";

    public const string PaidByOtherMeans = "PAID_BY_OTHER_MEANS";

    public const string GoodsServiceNotAsDescribed = "GOODS_SERVICE_NOT_AS_DESCRIBED";

    public const string GoodsDamaged = "GOODS_DAMAGED";

    public const string GoodsServiceNotReceived = "GOODS_SERVICE_NOT_RECEIVED";

    public const string RefundUnprocessed = "REFUND_UNPROCESSED";

    public const string GoodsServiceCanceled = "GOODS_SERVICE_CANCELED";

    public const string RecurringCanceled = "RECURRING_CANCELED";

    public const string Other = "OTHER";
}
