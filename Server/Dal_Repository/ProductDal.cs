using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository
{
    public class ProductDal : IDal_IRepository.IDalProduct
    {
        Data.MyDbContext db;
        public ProductDal(Data.MyDbContext db1)
        {
            this.db = db1;
        }

        // פונקציה ששולפת את כל המוצרים
        public async Task<List<Dto_Common_Enteties.ProductDTO2>> getAllProducts()
        {
            var p = await db.Products
                            .Include(p => p.Category)
                            .Include(p => p.Company)
                            .ToListAsync();

            return Converters.ProductsConverters.ToDtoList2(p);
        }

        // פונקציה ששולפת פרטי מוצר בודד
        public async Task<Dto_Common_Enteties.ProductDTO2> getDetailesPerProduct(int id)
        {
            var product = await db.Products
                                  .Include(p => p.Category)
                                  .Include(p => p.Company)
                                  .FirstOrDefaultAsync(pr => pr.ProductId == id);

            return Converters.ProductsConverters.ToDto2(product);
        }

        // פונקציה ששולפת מוצרים לפי קטגוריה
        public async Task<List<Dto_Common_Enteties.ProductDTO2>> getProductsByCategory(string categoryName)
        {
            var p = await db.Products
                            .Include(p => p.Category)
                            .Include(p => p.Company)
                            //.Include(p => p.ImagePath)

                            .ToListAsync();

            return Converters.ProductsConverters.ToDtoList2(p);
        }
    }
}