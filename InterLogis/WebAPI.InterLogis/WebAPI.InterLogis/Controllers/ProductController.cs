using InterLogis.Domain.Services.OrderService.DTO;
using InterLogis.Domain.Services.ProductService;
using InterLogis.Domain.Services.RestAPI;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.InterLogis.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _ProductService;

        public ProductController(IProductService productService)
        {
            _ProductService = productService;
        }

        [HttpGet("Grid")]
        public PagedResultDTO<ProductGridDTO> Get([FromQuery] PagedFiltersDTO request)
        {

            return _ProductService.GetGridByFilter(request);
        }


        [HttpGet("{id}")]
        public ResultDTO<ProductDTO> GetById(long id)
        {
            return _ProductService.GetDetailById(id);
        }

        [HttpDelete("{id}")]
        public ActionResult<ResultDTO<ProductDTO>> Delete(int id)
        {
            return _ProductService.DeleteProductLogic(id);

          
        }



    }
}
