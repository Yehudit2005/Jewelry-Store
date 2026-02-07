using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository.Converters
{
    internal class PurchaseConverters
    {
        //בנאי מספר 1

        public static Dto_Common_Enteties.PurchaseDTO1 ToDto1(Models.Purchase p)
        {

        Dto_Common_Enteties.PurchaseDTO1 pnew = new Dto_Common_Enteties.PurchaseDTO1();
            pnew.PurchaseId = p.PurchaseId;
            pnew.CustomerId = p.CustomerId;
            pnew.PurchaseDate = p.PurchaseDate;
                        pnew.TotalAmount = p.TotalAmount;

            //(טיפול בשדות שלא קיימים במחלקה המקורית ( בדוגמה הזו נשתמש באובייקט הכלה שנוצר מהמפתח הזר
            //pnew.TransactionTypeName = t.TransactionType != null ? p.TransactionType.TransactionTypeName : "";
            return pnew;
        }
        //עבור בנאי מספר 1
        public static List<Dto_Common_Enteties.PurchaseDTO1> ToDtoList1(List<Models.Purchase> lp)
        {
            List<Dto_Common_Enteties.PurchaseDTO1> lnew = new List<Dto_Common_Enteties.PurchaseDTO1>();
            foreach (var item in lp)
            {
                lnew.Add(ToDto1(item));
            }
            return lnew;
        }
    }
}
