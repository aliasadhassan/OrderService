using MassTransit;
using static Contracts.Events;

namespace OrderService.Consumers
{
    public class CancelOrderConsumer : IConsumer<CancelOrder>
    {
        public Task Consume(ConsumeContext<CancelOrder> context)
        {
            Console.WriteLine($"[Order] Order CANCELLED: {context.Message.OrderId}");
            return Task.CompletedTask;
        }
    }
}
