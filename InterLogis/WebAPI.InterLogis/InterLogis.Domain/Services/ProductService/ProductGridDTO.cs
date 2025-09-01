using InterLogis.Domain.Services.RestAPI;

namespace InterLogis.Domain.Services.ProductService
{
    public class ProductGridDTO
    {
        public long Id { get; set; }

        public string SKU { get; set; }

        public string Description { get; set; }

        public string Category { get; set; }


        /// <summary>
        /// Precio
        /// </summary>
        public string Price { get; set; }


        /// <summary>
        /// Moneda
        /// </summary>
        public string Currency { get; set; }
    }


    };
