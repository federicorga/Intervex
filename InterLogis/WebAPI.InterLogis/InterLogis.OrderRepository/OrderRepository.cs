using BaseService;
using DocumentFormat.OpenXml.Office.Word;
using InterLogis.Domain.Exceptions;
using InterLogis.Domain.Services.OrderService;
using InterLogis.Domain.Services.OrderService.DTO;
using InterLogis.Domain.Services.RestAPI;
using InterLogis.OrderRepository.Models;
using Microsoft.EntityFrameworkCore;

namespace InterLogis.OrderRepository
{
    public class OrderRepository : BaseService.BaseService, IOrderRepository
    {
        public PagedResultDTO<OrderGridDTO> GetGridByFilter(RequestFilterOrderDTO filter)
        {
            var listResult = new PagedResultDTO<OrderGridDTO>();

        using (var context = GetContext()) 
        
            {
                try
                {
                    var list = GetIncludes(context);
                    //.Where(p => !p.Deleted)

                    list = list.Where(o => (String.IsNullOrEmpty(filter.Customer) || o.Customer.Name.Contains(filter.Customer ?? "") || o.Customer.LastName.Contains(filter.Customer ?? "")) &&
                                            o.Date >= filter.DateMin && o.Date <= filter.DateMax &&
                                            (filter.OrderTypeId == 0 || filter.OrderTypeId == o.OrderTypeId) &&
                                            (filter.OrderStatusId == 0 || filter.OrderStatusId == o.OrderStatusId) &&
                                            (String.IsNullOrEmpty(filter.Number) || o.Number.Contains(filter.Number ?? "")));


                    listResult.TotalItems = list.Count(); //Total de la lista

                    listResult.PayLoad = list //Paginacion lo transforma en pagina
                                        .Skip((filter.Page - 1) * filter.PageSize)
                                        .Take(filter.GetPageSize())
                                        .Select(MapToGrid) //  Por cada registro que quiero mostrar o devolver.
                                        .ToList(); //Lo transforma en una coleccion de tipo lista // To list convierte una Collecion de datos en una lista.

                }
                catch (Exception ex)
                {
                    SetError(listResult, ex);
                }
            }


            return listResult;
        }



        public bool ExistOrder(string orderNumber)
        {
            bool rta = false;

            using (var context = GetContext())
            {
                rta = ExistOrder(orderNumber, context);
            }

            return rta;
        }

        public void Add(OrderDTO order)
        {
            using (var context = GetContext())
            {
                // Verificar o crear Customer
                var customer = context.Customers
                    .Include(c => c.CustomerEmails)
                    .Include(c => c.CustomerPhones)
                    .FirstOrDefault(c => c.Code == order.Customer.Code);

                if (ExistOrder(order.Number, context))
                    throw new Exception($"La orden {order.Number} ya existe");

                if (customer == null)
                {
                    var documentType = context.DocumentTypes.FirstOrDefault(dt => dt.Code == order.Customer.DocumentDTO.Type);
                    if (documentType == null)
                        throw new Exception($"Tipo de documento '{order.Customer.DocumentDTO.Type}' no encontrado.");

                    customer = new Customer
                    {
                        Code = order.Customer.Code,
                        Name = order.Customer.Name,
                        LastName = order.Customer.LastName,
                        Birthdate = new DateOnly(2025, 11, 1),//order.Customer.BirthDate,
                        DocumentTypeId = documentType.Id,
                        Document = order.Customer.DocumentDTO.Document,
                        CustomerEmails = order.Customer.Emails.Select(e => new CustomerEmail { Email = e }).ToList(),
                        CustomerPhones = order.Customer.Phones.Select(p =>
                        {
                            var phoneType = context.PhoneTypes.FirstOrDefault(pt => pt.Code == p.Type);
                            if (phoneType == null)
                                throw new Exception($"Tipo de teléfono '{p.Type}' no encontrado.");
                            return new CustomerPhone { PhoneType = phoneType.Id, Phone = p.PhoneNumber };
                        }).ToList()
                    };
                    context.Customers.Add(customer);
                    context.SaveChanges();
                }

                // Obtener Currency
                var currency = context.Currencies.FirstOrDefault(c => c.Code == order.CurrencyCode);
                if (currency == null)
                    throw new Exception($"Moneda '{order.CurrencyCode}' no encontrada.");

                // Crear Order
                var newOrder = new Order
                {
                    Number = order.Number,
                    OrderTypeId = order.OrderTypeId,
                    OrderStatusId = order.OrderStatusId,
                    Date = order.Date,
                    CustomerId = customer.Id,
                    CurrencyId = currency.Id,
                    OrderDetails = new List<OrderDetail>(),
                    OrderMeta = new List<OrderMetum>()
                };

                // Productos
                foreach (var prod in order.Products)
                {
                    var product = context.Products.FirstOrDefault(p => p.Sku == prod.SKU);
                    if (product == null)
                        throw new Exception($"Producto con SKU '{prod.SKU}' no encontrado.");

                    newOrder.OrderDetails.Add(new OrderDetail
                    {
                        ProductId = product.Id,
                        Quantity = prod.Quantity,
                        UnitPrice = prod.PriceUnit
                    });
                }

                // OrderMeta (Atributos)
                foreach (var attr in order.Attributes)
                {
                    var metaKey = context.OrderMetaKeys.FirstOrDefault(mk => mk.Code == attr.AttributeName);
                    if (metaKey == null)
                    {
                        metaKey = new OrderMetaKey { Code = attr.AttributeName, Description = attr.Description };
                        context.OrderMetaKeys.Add(metaKey);
                        context.SaveChanges();
                    }

                    newOrder.OrderMeta.Add(new OrderMetum
                    {
                        OrderMetaKeyId = metaKey.Id,
                        Code = attr.Code,
                        Value = attr.Description
                    });
                }

            //    // OrderDelivery (si corresponde)
            //    if (order.Delivery != null)
            //    {
            //        // Supone que ya existen City y AddressLines en la BD
            //        newOrder.OrderDeliveries = new List<OrderDelivery>
            //{
            //    new OrderDelivery
            //    {
            //        CityId = order.Delivery.CityId,
            //        AddressLinesId = order.Delivery.AddressLinesId
            //    }
            //};
            //    }

                context.Orders.Add(newOrder);
                context.SaveChanges();
            }
        }

        public List<OrderStatusDTO> GetOrderStates()
        {

            List<OrderStatusDTO> result;

            try
            {
                

                using (var context = GetContext())
                {
                    result = context.OrderStatuses
                        .Select(s => new OrderStatusDTO
                        {
                            Id = s.Id,
                            Description = s.Description ?? ""
                        })
                        .ToList();
                }
            }
            catch(Exception e)
            {
                throw new ExceptionRepository($"Error al intentar recuperar los estados de las ordenes");
            }

            return result;
        }

        public List<OrderTypeDTO> GetOrderTypes()
        {
            List<OrderTypeDTO> result;
            try
            {
                using (var context = GetContext())
                {
                    result = context.OrderTypes
                        .Select(t => new OrderTypeDTO
                        {
                            Id = t.Id,
                            Description = t.Description ?? ""
                        })
                        .ToList();
                }
            }
            catch (Exception e)
            {
                throw new ExceptionRepository($"Error al intentar recuperar los estados de las tipo de ordenes");
            }

            return result;
        }

        private bool ExistOrder(string number, OrderContext orderContext)
        {
            var order = orderContext.Orders.FirstOrDefault(o => o.Number == number);

            return order != null;
        }

        private OrderContext GetContext()
        {
            return new OrderContext(
            new DbContextOptionsBuilder<OrderContext>()
            .UseSqlServer("Server=WNOFFICE01\\SQLEXPRESS;Database=InterLogis;Trusted_Connection=True;TrustServerCertificate=True;"

)
            .Options);
        }

        private IQueryable<Order> GetIncludes(OrderContext context)
        {
            return context.Orders
                .Include(o => o.Currency)
                .Include(o => o.OrderType)
                .Include(o => o.OrderStatus)
                .Include(o => o.Customer)
                    .ThenInclude(c => c.CustomerEmails)
                .Include(o => o.Customer)
                    .ThenInclude(c => c.CustomerPhones)
                .Include(o => o.OrderDetails)
                .Include(o => o.OrderDeliveries)
                .Include(o => o.OrderMeta)
                    .ThenInclude(om => om.OrderMetaKey);
        }

        private OrderGridDTO MapToGrid(Order o) //Recibe el objeto crudo de BD
        {
            return new OrderGridDTO()
            {
                Id = o.Id,
                Number = o.Number,
                Price = o.OrderDetails.Sum(p => p.UnitPrice ?? 0),
                Currency = o.Currency.Code,
                DateTime = o.Date ?? DateTime.MinValue,
                Customer = $"{o.Customer.LastName}, {o.Customer.Name}",
                Seller = "Sin vendedor asignado",
                Status = o.OrderStatus.Description,
                Type = o.OrderType.Description
            };

        }

       
    }
}
