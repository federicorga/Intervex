using InterLogis.Domain.Services.RestAPI;

namespace InterLogis.Domain.Services.ProductService
{
    public interface IProductRepository
    {
        public PagedResultDTO<ProductGridDTO> GetGridByFilter(PagedFiltersDTO filter);
        public bool ExistProduct(string productSKU);
        public void Add(ProductDTO product);
     
        ResultDTO<ProductDTO> GetProductById(long id);

        void DeleteProductLogic(int productId);
    }
}
