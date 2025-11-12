using MassTransit;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Contracts.Events;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IPublishEndpoint _publish;
        public OrderController(IPublishEndpoint publish)
        {
            _publish = publish;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest req)
        {
            var id = Guid.NewGuid();

            await _publish.Publish(new OrderCreated(id, req.Amount, req.Quantity));

            return Ok(new { Message = "Order Created!", OrderId = id });
        }
    }
    public record CreateOrderRequest(decimal Amount, int Quantity);
}
