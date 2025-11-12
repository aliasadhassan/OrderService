using MassTransit;
using static Contracts.Events;

namespace InventoryService.Consumers
{
    public class PaymentCompletedConsumer : IConsumer<PaymentCompleted>
    {
        public async Task Consume(ConsumeContext<PaymentCompleted> context)
        {
            var msg = context.Message;

            Console.WriteLine($"[Inventory] Checking stock for Order {msg.OrderId}");

            bool stockAvailable = true; // Fake stock check

            if (stockAvailable)
            {
                Console.WriteLine("[Inventory] Stock reserved ✓");
                await context.Publish(new InventoryReserved(msg.OrderId));
            }
            else
            {
                Console.WriteLine("[Inventory] Stock NOT available ❌");
                await context.Publish(new InventoryFailed(msg.OrderId));
            }
        }
    }
}
