using Dto_Common_Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bll_Services
{
    public class PurchaseBll : Ibll_IRepository.IBllPurchase
    {
        IDal_IRepository.IDallPurchase p;
        Ibll_IRepository.IBllOrder o;

        public PurchaseBll(IDal_IRepository.IDallPurchase p1, Ibll_IRepository.IBllOrder o1)
        {
            this.p = p1;
            this.o = o1;
        }
        public async Task<int> addNewPurchase(PurchaseDTO1 purchase)
        {
            // קודם שמור בדאטהבייס
            int purchaseId = await p.addNewPurchase(purchase);

            var whoAmI = await p.GetNameAndEmail(purchase.CustomerId);

            // אחר כך שלח מייל - ממיר decimal ל-int
            o.sendEmail(whoAmI, (int)purchase.TotalAmount, purchase.CustomerId);

            return purchaseId;
        }

    }
}