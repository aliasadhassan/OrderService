using MassTransit;
using static Contracts.Events;

namespace PaymentService.Consumers
{
    public class OrderCreatedConsumer : IConsumer<OrderCreated>
    {
        public async Task Consume(ConsumeContext<OrderCreated> context)
        {
            var msg = context.Message;

            Console.WriteLine($"[Payment] Processing payment for Order {msg.OrderId}");

            // Fake payment logic:
            if (msg.Amount <= 5000)
            {
                Console.WriteLine("[Payment] Payment success");
                await context.Publish(new PaymentCompleted(msg.OrderId));
            }
            else
            {
                Console.WriteLine("[Payment] Payment failed");
                await context.Publish(new PaymentFailed(msg.OrderId));
            }
        }
    }
}
