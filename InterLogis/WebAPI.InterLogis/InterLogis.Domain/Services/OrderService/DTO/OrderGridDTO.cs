using InterLogis.Domain.Helpers.Attributes;
using InterLogis.Domain.Services.RestAPI;

namespace InterLogis.Domain.Services.OrderService.DTO
{
    public class OrderGridDTO
    {
        [Excel("OrderId", false)]
        public long Id { get; set; }
        [Excel("Pedido")]
        public string Number { get; set; }

        [Excel("Tipo")]
        public string Type { get; set; }

        [Excel("Fecha")]
        public DateTime DateTime { get; set; }

        [Excel("Vendedor")]
        public string Seller { get; set; }

        [Excel("Precio")]
        public decimal Price { get; set; }

        [Excel("Moneda")]
        public string Currency { get; set; }

        [Excel("Estado")]
        public string Status { get; set; }

        [Excel("Cliente")]
        public string Customer { get; set; }
    }

    public class RequestFilterOrderDTO : PagedFiltersDTO
    {
        public string? Number { get; set; }

        public long? OrderTypeId { get; set; }

        public long? OrderStatusId { get; set; }

        public DateTime? DateMax { get; set; }

        public DateTime? DateMin { get; set; }

        public double PriceMax { get; set; }

        public double PriceMin { get; set; }

        public string? Customer { get; set; }
        public string? Seller { get; set; }
        public RequestFilterOrderDTO()
        {
            this.OrderTypeId = 0;
            this.OrderStatusId = 0;
            this.PriceMax = 0;
            this.PriceMin = 0;
           
        }

 

    }
}
