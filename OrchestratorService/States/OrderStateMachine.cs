using MassTransit;
using static Contracts.Events;

namespace OrchestratorService.States
{
    public class OrderStateMachine : MassTransitStateMachine<OrderState>
    {
        // Saga States
        public State PaymentPending { get; private set; } = default!;
        public State InventoryPending { get; private set; } = default!;
        public State ShippingPending { get; private set; } = default!;
        public State Failed { get; private set; } = default!;

        // Events to trigger transitions
        public Event<OrderCreated> OrderCreated { get; private set; } = default!;
        public Event<PaymentCompleted> PaymentCompleted { get; private set; } = default!;
        public Event<InventoryReserved> InventoryReserved { get; private set; } = default!;

        // Orchestrator State Machine to handle failure cases
        public Event<PaymentFailed> PaymentFailed { get; private set; } = default!;
        public Event<InventoryFailed> InventoryFailed { get; private set; } = default!;
        public Event<ShippingFailed> ShippingFailed { get; private set; } = default!;
        public Event<OrderShipped> OrderShipped { get; private set; } = default!;

        public OrderStateMachine()
        {
            InstanceState(x => x.CurrentState);

            // ✓ INITIAL — Order is created
            Initially(
                When(OrderCreated)
                    .Then(x => x.Saga.OrderId = x.Message.OrderId)
                    .PublishAsync(context => context.Init<ProcessPayment>(new
                    {
                        OrderId = context.Message.OrderId,
                        Amount = context.Message.Amount
                    }))
                    .TransitionTo(PaymentPending)
            );

            // ✓ PAYMENT SUCCESS → Reserve Inventory
            During(PaymentPending,
                When(PaymentCompleted)
                    .PublishAsync(context => context.Init<ReserveInventory>(new
                    {
                        OrderId = context.Message.OrderId
                    }))
                    .TransitionTo(InventoryPending)
            );

            // ✓ PAYMENT FAILED → Cancel Order
            During(PaymentPending,
                When(PaymentFailed)
                    .PublishAsync(context => context.Init<CancelOrder>(new
                    {
                        OrderId = context.Message.OrderId
                    }))
                    .TransitionTo(Failed)
            );

            // ✓ INVENTORY SUCCESS → Ship Order
            During(InventoryPending,
                When(InventoryReserved)
                    .PublishAsync(context => context.Init<ShipOrder>(new
                    {
                        OrderId = context.Message.OrderId
                    }))
                    .TransitionTo(ShippingPending)
            );

            // ✓ INVENTORY FAILED → Refund + Cancel Order
            During(InventoryPending,
                When(InventoryFailed)
                    .PublishAsync(context => context.Init<RefundPayment>(new
                    {
                        OrderId = context.Message.OrderId
                    }))
                    .PublishAsync(context => context.Init<CancelOrder>(new
                    {
                        OrderId = context.Message.OrderId
                    }))
                    .TransitionTo(Failed)
            );

            // ✓ SHIPPING SUCCESS → End (Saga Completed)
            During(ShippingPending,
                When(OrderShipped)
                    .Finalize()
            );

            // ✓ When finalized, remove saga from storage
            SetCompletedWhenFinalized();
        }

    }
}
