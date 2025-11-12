using MassTransit;
using static Contracts.Events;

namespace PaymentService.Consumers
{
    public class RefundPaymentConsumer : IConsumer<RefundPayment>
    {
        public Task Consume(ConsumeContext<RefundPayment> context)
        {
            Console.WriteLine($"[Payment] REFUND processed for Order {context.Message.OrderId}");
            return Task.CompletedTask;
        }
    }
}
