using InterLogis.Domain.Services.OrderService.DTO;
using InterLogis.Domain.Services.RestAPI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterLogis.Domain.Services.OrderService
{
    public interface IOrderService
    {
        /// <summary>
        /// Obtiene las ordenes para mostrar en la grilla.
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public PagedResultDTO<OrderGridDTO> GetGridByFilter(RequestFilterOrderDTO filter);
        //public List<OrderGridDTO> GetGridByFilter(RequestFilterOrderDTO filter);
        public ResultDTO Add(OrderDTO order);

        /// <summary>
        /// Obtiene los datos de la orden para visualizar en la web.
        /// </summary>
        /// <returns></returns>
        public ResultDTO<OrderDTO> GetDetailById(long id);

        public ResultDTO<List<OrderTypeDTO>> GetTypes();

        public ResultDTO<List<OrderStatusDTO>> GetStatus();

        
    }
}
