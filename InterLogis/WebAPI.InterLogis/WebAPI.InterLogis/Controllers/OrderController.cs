using InterLogis.Domain.Services.OrderService;
using InterLogis.Domain.Services.OrderService.DTO;
using InterLogis.Domain.Services.RestAPI;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.InterLogis.Controllers
{
    [ApiController]
    [Route("[controller]")]  //order/ (Ruta principal)
    public class OrderController : Controller
    {
        private readonly IOrderService _OrderService;

        public OrderController(IOrderService orderService)
        {
            this._OrderService = orderService;
        }

        [HttpGet("Grid")]// order/grid
        public PagedResultDTO<OrderGridDTO> Get([FromQuery] RequestFilterOrderDTO request)
        {
            return _OrderService.GetGridByFilter(request);
        }

        [HttpPost]
        public ResultDTO Add(OrderDTO order)
        {
            return _OrderService.Add(order);
        }

        [HttpGet("{id}")]
        public ResultDTO<OrderDTO> GetById(long id)
        {
            return _OrderService.GetDetailById(id);
        }

        [HttpGet("Types")]
        public ResultDTO<List<OrderTypeDTO>> GetTypes()
        {
            return _OrderService.GetTypes();
        }

        [HttpGet("Status")]
        public ResultDTO<List<OrderStatusDTO>> GetStatus()
        {
            return _OrderService.GetStatus();
        }
    }
}
