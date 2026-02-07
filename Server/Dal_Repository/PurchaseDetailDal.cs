using Dto_Common_Enteties;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository
{
    public class PurchaseDetailDal : IDal_IRepository.IDalPurchaseDetail
    {
        Data.MyDbContext db;
        public PurchaseDetailDal(Data.MyDbContext db1)
        {
            this.db = db1;
        }
        public async Task addNewPurchaseDetail(PurchaseDetailDTO1 purchaseDetail)
        {
            var newPurchaseDetail = new Models.PurchaseDetail
            {
                PurchaseId = purchaseDetail.PurchaseId,
                ProductId = purchaseDetail.ProductId,
                Quantity = purchaseDetail.Quantity
            };

            db.PurchaseDetails.Add(newPurchaseDetail);
            await db.SaveChangesAsync();

            await getNamesOfProducts(purchaseDetail.ProductId, purchaseDetail.Quantity);

            Console.WriteLine($" PurchaseDetail נוסף בהצלחה");
        }



        public async Task<Dictionary<string, object>> getNamesOfProducts(int ProductID, int Quantity)
        {
            // מחפש את המוצר במסד הנתונים לפי ProductID
            var product = await db.Products
                .Where(p => p.ProductId == ProductID)
                .Select(p => new { p.ProductName })
                .FirstOrDefaultAsync();

            // בונה מילון עם שם וכמות
            var result = new Dictionary<string, object>
            {
                ["ProductName"] = product.ProductName,
                ["Quantity"] = Quantity
            };

            return result;
        }
    }
}