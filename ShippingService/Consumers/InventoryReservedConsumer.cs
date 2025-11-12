using MassTransit;
using static Contracts.Events;

namespace ShippingService.Consumers
{
    public class InventoryReservedConsumer : IConsumer<InventoryReserved>
    {
        public async Task Consume(ConsumeContext<InventoryReserved> context)
        {
            var msg = context.Message;

            Console.WriteLine($"[Shipping] Shipping order {msg.OrderId}");

            // Fake shipping delay
            await Task.Delay(500);

            Console.WriteLine("[Shipping] Order shipped ✓");

            await context.Publish(new OrderShipped(msg.OrderId));
        }
    }
}
