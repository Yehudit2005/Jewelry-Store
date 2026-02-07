using Ibll_IRepository;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace jwerlery_store.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : Controller
    {
        Ibll_IRepository.IBllProduct p;
        public ProductsController(Ibll_IRepository.IBllProduct p1)
        {
            this.p = p1;
        }

        // פונקציה ששולפת את כל המוצרים
        [HttpGet]
        public async Task<List<Dto_Common_Enteties.ProductDTO2>> getAllProducts()
        {
            return await p.getAllProducts();
        }

        // פונקציה ששולפת פרטי מוצר בודד
        [HttpGet("productId/{id}")]
        public async Task<Dto_Common_Enteties.ProductDTO2> getDetailesPerProduct(int id)
        {
            return await p.getDetailesPerProduct(id);
        }

           [HttpGet("{category}")]
            public async Task<List<Dto_Common_Enteties.ProductDTO2>> getProductsByCategory(string category)
        {
            return await p.getProductsByCategory(category);
        }




    }
}
