using InterLogis.Domain.Services.OrderService.DTO;
using InterLogis.Domain.Services.RestAPI;

namespace InterLogis.Domain.Services.OrderService
{
    public interface IOrderRepository
    {
        public PagedResultDTO<OrderGridDTO> GetGridByFilter(RequestFilterOrderDTO filter);
        public bool ExistOrder(string orderNumber);
        public void Add(OrderDTO order);
        public List<OrderStatusDTO> GetOrderStates();
        List<OrderTypeDTO> GetOrderTypes();

    }
}
