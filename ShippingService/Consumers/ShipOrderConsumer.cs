using MassTransit;
using static Contracts.Events;

namespace ShippingService.Consumers
{
    public class ShipOrderConsumer : IConsumer<ShipOrder>
    {
        public async Task Consume(ConsumeContext<ShipOrder> context)
        {
            var msg = context.Message;

            Console.WriteLine($"[Shipping] Shipping Order {msg.OrderId}");

            await Task.Delay(500); // Fake shipping task

            Console.WriteLine("[Shipping] Order SHIPPED ✓");

            await context.Publish(new OrderShipped(msg.OrderId));
        }
    }
}
