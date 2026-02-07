using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ibll_IRepository
{
    public interface IBllProduct
    {
        Task<List<Dto_Common_Enteties.ProductDTO2>> getAllProducts();
        Task<Dto_Common_Enteties.ProductDTO2> getDetailesPerProduct(int id);
        Task<List<Dto_Common_Enteties.ProductDTO2>> getProductsByCategory(string categoryName);
    }
}
