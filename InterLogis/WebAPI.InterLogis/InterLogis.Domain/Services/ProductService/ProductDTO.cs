using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterLogis.Domain.Services.ProductService
{
    public class ProductDTO
    {

        public long Id { get; set; }

        public string SKU { get; set; }

        public string Description { get; set; }

        public string Category { get; set; }

        public string Price { get; set; }

        public string Currency { get; set; }

        public bool IsActive { get; set; }

    }
}
