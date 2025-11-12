namespace Contracts
{
    public class Events
    {
        public record OrderCreated(Guid OrderId, decimal Amount, int Quantity);
        public record PaymentCompleted(Guid OrderId);
        public record PaymentFailed(Guid OrderId);
        public record InventoryReserved(Guid OrderId);
        public record InventoryFailed(Guid OrderId);
        public record ShippingFailed(Guid OrderId);
        public record OrderShipped(Guid OrderId);

        // Commands used by Orchestrator
        public record ProcessPayment(Guid OrderId, decimal Amount);
        public record ReserveInventory(Guid OrderId);
        public record ShipOrder(Guid OrderId);

        // Additional events/commands triggered by Orchestrator
        public record RefundPayment(Guid OrderId);
        public record ReleaseInventory(Guid OrderId);
        public record CancelOrder(Guid OrderId);

    }
}
