using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;   
using System.Threading.Tasks;

namespace Bll_Services
{
    public class ProductBll : Ibll_IRepository.IBllProduct
    {
        IDal_IRepository.IDalProduct p;
        public ProductBll(IDal_IRepository.IDalProduct p1)
        {
            this.p = p1;
        }

        //לקבלת כל המוצרים
        public async Task<List<Dto_Common_Enteties.ProductDTO2>> getAllProducts()
        {
            return await p.getAllProducts();
        }

        public async Task<Dto_Common_Enteties.ProductDTO2> getDetailesPerProduct(int id)
        {
            return await p.getDetailesPerProduct(id);
        }

        public async Task<List<Dto_Common_Enteties.ProductDTO2>> getProductsByCategory(string categoryName)
        {
            var products = await p.getProductsByCategory(categoryName);
            return products.Where(pr => pr.CategoryName == categoryName).ToList();
        }
    }
}

