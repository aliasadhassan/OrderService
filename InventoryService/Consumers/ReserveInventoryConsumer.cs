using MassTransit;
using static Contracts.Events;

namespace InventoryService.Consumers
{
    public class ReserveInventoryConsumer : IConsumer<ReserveInventory>
    {
        public async Task Consume(ConsumeContext<ReserveInventory> context)
        {
            var msg = context.Message;

            Console.WriteLine($"[Inventory] Reserving stock for Order {msg.OrderId}");

            bool stockAvailable = true; // Fake logic

            if (stockAvailable)
            {
                Console.WriteLine("[Inventory] Stock Reserved ✓");
                await context.Publish(new InventoryReserved(msg.OrderId));
            }
            else
            {
                Console.WriteLine("[Inventory] Stock FAILED ❌");
                await context.Publish(new InventoryFailed(msg.OrderId));
            }
        }
    }
}
