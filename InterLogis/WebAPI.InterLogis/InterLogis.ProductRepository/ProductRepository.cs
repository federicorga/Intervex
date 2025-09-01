 using BaseService;
using DocumentFormat.OpenXml.Drawing.Charts;
using InterLogis.Domain.Services.ProductService;
using InterLogis.Domain.Services.RestAPI;
using InterLogis.ProductRepository.Models;
using Microsoft.EntityFrameworkCore;

namespace InterLogis.ProductRepository
{
    public class ProductRepository : BaseService.BaseService, IProductRepository
    {
        public void Add(ProductDTO product)
        {
            throw new NotImplementedException();
        }

        public bool ExistProduct(string productSKU)
        {
            throw new NotImplementedException();
        }


        public ResultDTO<ProductDTO> GetProductById(long productId)
        {
            var result = new ResultDTO<ProductDTO>();
            try {

                using (var context = new DbProductContext())
                {
                    // Llamamos a GetIncludes para incluir las relaciones del producto
                    var list = GetIncludes(context);

                    if (ExistProductContext(productId, context)){

                        // Filtramos por el Id del producto
                        var product = list.FirstOrDefault(p => p.Id == productId);

                        if (product != null)
                        {
                            var productDTO = MapToDTO(product);
                            result.PayLoad = productDTO;
                            result.Success = true;
                        }

                    }
                    
                 
                }

            }
                
            catch (Exception ex)
            {
                // Si ocurre una excepción, la manejamos y la añadimos al resultado
                result.Success = false;

                return result;
            }

            return result;
        }
        




        public PagedResultDTO<ProductGridDTO> GetGridByFilter(PagedFiltersDTO filter)
        {
            var listResult = new PagedResultDTO<ProductGridDTO>();

            using (var context = GetContext())

            {
                try
                {
                    var list = GetIncludes(context);
                    //.Where(p => !p.Deleted)

                    //list = list.Where(p => (String.IsNullOrEmpty(filter.Column)));

                    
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



        private DbProductContext GetContext()
        {
            return new DbProductContext(
            new DbContextOptionsBuilder<DbProductContext>()
            .UseSqlServer("Server=WNOFFICE01\\SQLEXPRESS;Database=InterLogis;Trusted_Connection=True;TrustServerCertificate=True;"

)
            .Options);
        }


        private IQueryable<Product> GetIncludes(DbProductContext context) //incluir todas las relaciones que tiene la entidad Product
        {
            return context.Products
               .Include(p => p.ProductCategory)
               .Include(p => p.ProductMeta)
                .ThenInclude(pm => pm.ProductMetaKey)
               .Include(p => p.ProductPrices)
                .ThenInclude(pp => pp.Currency);
            
    




        }


        private ProductDTO MapToDTO(Product p) // Mapeo a ProductDTO
        {
            return new ProductDTO()
            {
                Id = p.Id,
                SKU = p.Sku ?? string.Empty,
                Description = p.Descripcion ?? string.Empty,
                Category = p.ProductCategory?.Description ?? "Sin categoría",
                Price = p.ProductPrices.FirstOrDefault()?.Price?.ToString("N2") ?? "0.00",
                Currency = p.ProductPrices.FirstOrDefault()?.Currency?.Code ?? "N/A"
            };
        }



        private ProductGridDTO MapToGrid(Product p) //Recibe el objeto crudo de BD
        {
            return new ProductGridDTO()
            {
                Id = p.Id,
                SKU = p.Sku ?? string.Empty,
                Description = p.Descripcion ?? string.Empty,
                Category = p.ProductCategory?.Description ?? "Sin categoría",
                Price = p.ProductPrices.FirstOrDefault()?.Price?.ToString("N2") ?? "0.00",
                Currency = p.ProductPrices.FirstOrDefault()?.Currency?.Code ?? "N/A"
            };

        }


        private bool ExistProductContext(long idProduct, DbProductContext productContext)
        {
            var product = productContext.Products.FirstOrDefault(p => p.Id  == idProduct);

            return product != null;
        }

        public void DeleteProductLogic(int productId)
        {
            using (var context = GetContext())
            {
                var product = context.Products.FirstOrDefault(p => p.Id == productId);
                if (product == null)
                    throw new Exception("Producto no encontrado.");

                product.IsActive = false;
                context.SaveChanges();
            }
        }
    }
}
