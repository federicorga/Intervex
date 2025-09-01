using InterLogis.Domain.Services.AddressService;
using InterLogis.Domain.Services.CustomerService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterLogis.Domain.Services.OrderService.DTO
{
    public class OrderDTO // Esto va a ir a la base de datos
    {
        public string Number { get; set; }
        public long OrderTypeId { get; set; }
        public long OrderStatusId { get; set; }
        public DateTime Date { get; set; }
        public string CurrencyCode { get; set; }
        public CustomerDTO Customer { get; set; }
        public List<ProductUnitsDTO> Products { get; set; }
        public List<OrderAttributesDTO> Attributes { get; set; }

        /// <summary>
        /// En caso de ser Tipo de Orden "Envio a domicilio" indica la dirección donde se le entrega al cliente
        /// </summary>
        public AddressServiceDTO Delivery { get; set; }
    }


}
