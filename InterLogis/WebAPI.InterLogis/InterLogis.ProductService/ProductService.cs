using InterLogis.Domain.Services.ProductService;
using InterLogis.Domain.Services.RestAPI;

namespace InterLogis.ProductService
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _ProductRepository;

        public ProductService (IProductRepository productRepository)
        {
            _ProductRepository = productRepository;
        }

        public ResultDTO Add(ProductDTO product)
        {
            ResultDTO result = new ResultDTO();

            try
            {
                _ProductRepository.Add(product);
            } catch (Exception e) {
                result.Success = false;
                result.AddMessages(new MessageErrorDTO() { Message = $"NO se pudo guardar el producto: {e.Message}" }); 
                result.Code = 500;
                
            };

            return result;
        }

        public ResultDTO<ProductDTO> DeleteProductLogic(int id)
        {
            var result = new ResultDTO<ProductDTO>();

            try
            {
                _ProductRepository.DeleteProductLogic(id);

                var productResult = _ProductRepository.GetProductById(id);
                if (!productResult.Success || productResult.PayLoad == null)
                {
                    result.Success = false;
                    result.Code = 404;
                    result.AddMessages(new MessageErrorDTO { Message = "Producto desactivado, pero no se pudo recuperar el detalle." });
                }
                else
                {
                    result.PayLoad = productResult.PayLoad;
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Code = 500;
                result.AddMessages(new MessageErrorDTO()
                {
                    Message = $"No se pudo eliminar lógicamente el producto: {ex.Message}"
                });
            }

            return result;
        }



        public ResultDTO<ProductDTO> GetDetailById(long id)
        {
            var result = new ResultDTO<ProductDTO>();

            return _ProductRepository.GetProductById(id);

        }

        public PagedResultDTO<ProductGridDTO> GetGridByFilter(PagedFiltersDTO filter)
        {
            return _ProductRepository.GetGridByFilter(filter);
        }
    }
}
