using MassTransit;
using static Contracts.Events;

namespace InventoryService.Consumers
{
    public class ReleaseInventoryConsumer : IConsumer<ReleaseInventory>
    {
        public Task Consume(ConsumeContext<ReleaseInventory> context)
        {
            Console.WriteLine($"[Inventory] INVENTORY RELEASED for Order {context.Message.OrderId}");
            return Task.CompletedTask;
        }
    }
}
