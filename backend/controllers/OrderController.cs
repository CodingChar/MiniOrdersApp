using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.models;
using backend.services;
using Microsoft.AspNetCore.Mvc;

namespace backend.controllers
{

    [Route("api/orders")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly OrderService _orderService;

        public OrderController(OrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_orderService.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<Order> GetOrder([FromRoute] Guid id)
        {
            var order = _orderService.FindOrder(id);
            if (order == null)
            {
                return NotFound("The Resource Couldn't be found");
            }
            return Ok(order);
        }

        [HttpPost("create")]
        
        //Create Order
        public ActionResult<Order> CreateOrder([FromBody] OrderRequest order)
        {
            if (order == null)
            {
                return BadRequest("Invalid values");
            }

            Order orderInstance = new Order(order.client, order.total);
            var createdOrder = _orderService.CreateOrder(orderInstance);

            return Ok(createdOrder);
        }

        [HttpPut("edit/{id}")]

        public ActionResult<Order> EditOrder([FromBody] OrderRequest order, [FromRoute] Guid id)
        {

            var modifiedOrder = _orderService.EditOrder(id,order);
            if (modifiedOrder == null)
            {
                return NotFound("An order with the specified ID couldn't be found");
            }
            return Ok(modifiedOrder);
        }

        [HttpDelete("delete/{id}")]

        public ActionResult<Order> DeleteOrder([FromRoute] Guid id)
        {
            bool taskResult = _orderService.DeleteOrder(id);
            Console.WriteLine($"\n\nOrder to Delete: {taskResult} n\n");
            if (!taskResult)
            {
                return BadRequest("Couldn't delete the order with the specified ID");
            }

            return Ok();
        }
    }
}