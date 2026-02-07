using Dal_Repository.Models;
using Dto_Common_Enteties;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository
{
    public class PurchaseDal : IDal_IRepository.IDallPurchase
    {
        Data.MyDbContext db;
        public PurchaseDal(Data.MyDbContext db1)
        {
            this.db = db1;
        }


        public async Task<int> addNewPurchase(PurchaseDTO1 purchase)
        {
            var newPurchase = new Models.Purchase
            {
                CustomerId = purchase.CustomerId,
                TotalAmount = purchase.TotalAmount,  // ✅ decimal ל-decimal
                Note = purchase.Note
            };

            db.Purchases.Add(newPurchase);
            await db.SaveChangesAsync();

            await GetNameAndEmail(purchase.CustomerId);

            return newPurchase.PurchaseId;
        }


        // פונקציה שמחזירה שם ואימייל של לקוח לפי Id
        public async Task<Dictionary<string, object>> GetNameAndEmail(int id)
        {
            var customer = await db.Customers.FirstOrDefaultAsync(c => c.CustomerId == id);

            if (customer == null)
                return null;

            var result = new Dictionary<string, object>
            {
                ["Name"] = customer.FullName,
                ["Email"] = customer.Email
            };

            return result;
        }
    }
}
