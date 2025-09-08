namespace Shared.Contracts
{
    public record GamePurchasedV1(Guid PurchaseId, Guid UserId, Guid GameId, decimal Amount, DateTime OccurredAt);
    public record PaymentAuthorizedV1(Guid PaymentId, Guid PurchaseId, Guid UserId, string Method, DateTime AuthorizedAt);
}
