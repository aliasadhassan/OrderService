using MassTransit;
using static Contracts.Events;

namespace PaymentService.Consumers
{
    public class ProcessPaymentConsumer : IConsumer<ProcessPayment>
    {
        public async Task Consume(ConsumeContext<ProcessPayment> context)
        {
            var msg = context.Message;

            Console.WriteLine($"[Payment] Processing payment (Orchestrator) for Order {msg.OrderId}");

            // Fake logic
            bool success = msg.Amount <= 5000;

            if (success)
            {
                await context.Publish(new PaymentCompleted(msg.OrderId));
                Console.WriteLine("[Payment] Payment SUCCESS ✓");
            }
            else
            {
                await context.Publish(new PaymentFailed(msg.OrderId));
                Console.WriteLine("[Payment] Payment FAILED ❌");
            }
        }
    }
}
