using InterLogis.Domain.Services.OrderService.DTO;
using InterLogis.Domain.Services.RestAPI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterLogis.Domain.Services.ProductService
{
    public interface IProductService
    {
        public PagedResultDTO<ProductGridDTO> GetGridByFilter(PagedFiltersDTO filter);

        public ResultDTO Add(ProductDTO product);


        public ResultDTO<ProductDTO> GetDetailById(long id);

        public ResultDTO<ProductDTO> DeleteProductLogic(int id);
    }
}
