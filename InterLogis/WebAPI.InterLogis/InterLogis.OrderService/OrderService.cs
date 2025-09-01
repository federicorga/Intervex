using InterLogis.Domain.Exceptions;
using InterLogis.Domain.Services.CustomerService;
using InterLogis.Domain.Services.OrderService;
using InterLogis.Domain.Services.OrderService.DTO;
using InterLogis.Domain.Services.RestAPI;

namespace InterLogis.OrderService
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _OrderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            this._OrderRepository = orderRepository;
        }

        public PagedResultDTO<OrderGridDTO> GetGridByFilter(RequestFilterOrderDTO filter)
        {
            return _OrderRepository.GetGridByFilter(filter);
        }

        public ResultDTO Add(OrderDTO order)
        {
            ResultDTO result = new ResultDTO();
            try
            {
                _OrderRepository.Add(order);
            }
            catch(Exception e)
            {
                result.Success = false;
                result.AddMessages(new MessageErrorDTO() { Message = $"No se pudo guardar la orden: {e.Message}" });
                result.Code = 500;
            }

            return result;
        }

        /// <summary>
        /// Obtiene los datos del pedido para mostrarlos en la web.
        /// </summary>
        /// <returns></returns>
        public ResultDTO<OrderDTO> GetDetailById(long id)
        {
            var result = new ResultDTO<OrderDTO>();

            result.PayLoad = new OrderDTO
            {
                Number = Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                OrderTypeId = 1,
                OrderStatusId = 2,
                Date = DateTime.Now.AddDays(-new Random().Next(1, 100)),
                CurrencyCode = "USD",
                Customer = new CustomerDTO
                {
                    Code = "CUST-" + new Random().Next(1000, 9999),
                    Name = "Juan",
                    LastName = "Pérez",
                    BirthDate = new DateTime(1990, 5, 15),
                    DocumentDTO = new CustomerDocumentDTO
                    {
                        Type = "DNI",
                        Document = "12345678"
                    },
                    Phones = new List<PhoneDTO>
        {
            new PhoneDTO { Type = "Móvil", PhoneNumber = "+54 9 11 2345 6789" },
            new PhoneDTO { Type = "Fijo", PhoneNumber = "+54 11 4321 9876" }
        },
                    Emails = new List<string>
        {
            "juan.perez@example.com",
            "jperez@otro.com"
        }
                },
                Products = new List<ProductUnitsDTO>
    {
       new ProductUnitsDTO { SKU = "SKU123", Quantity = 2, PriceUnit = 150.75m },
        new ProductUnitsDTO { SKU = "SKU456", Quantity = 1, PriceUnit = 299.99m } 
    },
                Attributes = new List<OrderAttributesDTO>
    {
        new OrderAttributesDTO
        {
            AttributeName = "Entrega",
            Code = "ENT1",
            Description = "Entrega en domicilio"
        },
        new OrderAttributesDTO
        {
            AttributeName = "Prioridad",
            Code = "PRI2",
            Description = "Alta prioridad"
        }
    }
            };

            return result;

        }

        public ResultDTO<List<OrderTypeDTO>> GetTypes()
        {
            var result = new ResultDTO<List<OrderTypeDTO>>();

            try
            {
                result.PayLoad = this._OrderRepository.GetOrderTypes();
            }
            catch (ExceptionRepository e)
            {
                result.AddMessages(new MessageErrorDTO() { Message = e.Message });
                result.Code = e.Code;
            }
            catch (Exception e)
            {
                result.AddMessages(new MessageErrorDTO() { Message = "Ocurrio un error en el servicio." });
            }


            return result;
        }

        public ResultDTO<List<OrderStatusDTO>> GetStatus()
        {
            var result = new ResultDTO<List<OrderStatusDTO>>();

            try
            {
                result.PayLoad = this._OrderRepository.GetOrderStates();
            }
            catch (ExceptionRepository e)
            {
                result.AddMessages(new MessageErrorDTO() { Message = e.Message });
                result.Code = e.Code;
            }
            catch (Exception e)
            {
                result.AddMessages(new MessageErrorDTO() { Message = "Ocurrio un error en el servicio." });
            }


            return result;
        }

    }
}
