using asp.netcorewithangular.Model;
using asp.netcorewithangular.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace asp.netcorewithangular.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ProductRepositorycs prodt;

        public ProductsController(ProductRepositorycs productRepository)
        {
            this.prodt = productRepository;
        }
        [HttpGet]
        public async Task<ActionResult> ProductList()
        {
            var allProduct = await prodt.getAllProduct();
            return Ok(allProduct);
        }
        [HttpPost]
        public async Task<ActionResult> AddProduct(Product vm)
        {
            await prodt.SaveProduct(vm);
            return Ok(vm);
        }

        [HttpPut("{id}")] 
        public async Task<ActionResult> updateProduct(int id, [FromBody] Product vm)
        { 
            await prodt.updateProduct(id, vm); 
            return Ok(vm);
        }
        [HttpDelete("{id}")] 
        public async Task<ActionResult> deleteProduct(int id) 
        { 
            await prodt.deleteProduct(id); 
            return Ok();
        }

    }
}
