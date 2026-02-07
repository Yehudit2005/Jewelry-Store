using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository.Converters
{
    internal class ProductsConverters
    {
      
        //בנאי שכולל את כל השדות מהפרודקט+שם קטגוריה+שם חברה בנאי מספר 1
        public static Dto_Common_Enteties.ProductDTO1 ToDto1(Models.Product p)
        {
            Dto_Common_Enteties.ProductDTO1 pnew = new Dto_Common_Enteties.ProductDTO1();
            pnew.ProductId = p.ProductId;
            pnew.ProductName = p.ProductName;
            pnew.CategoryId = p.CategoryId;
            pnew.CompanyId = p.CompanyId;
            pnew.Description = p.Description;
            pnew.Price = p.Price;
            pnew.UpdateDate = p.UpdateDate;
            //מתחברת לנתונים מהשדה הזר
            pnew.CategoryName = p.Category.CategoryName;
            pnew.CompanyName = p.Company.CompanyName;            //(טיפול בשדות שלא קיימים במחלקה המקורית ( בדוגמה הזו נשתמש באובייקט הכלה שנוצר מהמפתח הזר
            //pnew.TransactionTypeName = t.TransactionType != null ? p.TransactionType.TransactionTypeName : "";
            return pnew;
        }
        //בנאי עבור הלקוח+שם קטגוריה+שם חברה בנאי מספר 2
        public static Dto_Common_Enteties.ProductDTO2 ToDto2(Models.Product p)
        {
            Dto_Common_Enteties.ProductDTO2 pnew = new Dto_Common_Enteties.ProductDTO2();
            pnew.ProductId = p.ProductId;
            pnew.ProductName = p.ProductName;
            pnew.ImagePath = p.ImagePath;
            pnew.Description = p.Description;
            pnew.Price = p.Price;
            pnew.UpdateDate = p.UpdateDate;
            //מתחברת לנתונים מהשדה הזר
            pnew.CategoryName = p.Category.CategoryName;
            pnew.CompanyName = p.Company.CompanyName;            //(טיפול בשדות שלא קיימים במחלקה המקורית ( בדוגמה הזו נשתמש באובייקט הכלה שנוצר מהמפתח הזר
            //pnew.TransactionTypeName = t.TransactionType != null ? p.TransactionType.TransactionTypeName : "";
            return pnew;
        }
        //בנאי מספר 3 בסיסי עבור הלקוח
        public static Dto_Common_Enteties.ProductDTO3 ToDto3(Models.Product p)
        {
            Dto_Common_Enteties.ProductDTO3 pnew = new Dto_Common_Enteties.ProductDTO3();
            pnew.ProductId = p.ProductId;
            pnew.ProductName = p.ProductName;
            pnew.Price = p.Price;
     //(טיפול בשדות שלא קיימים במחלקה המקורית ( בדוגמה הזו נשתמש באובייקט הכלה שנוצר מהמפתח הזר
            //pnew.TransactionTypeName = t.TransactionType != null ? p.TransactionType.TransactionTypeName : "";
            return pnew;
        }
        //עבור בנאי מספר 1
        public static List<Dto_Common_Enteties.ProductDTO1> ToDtoList1(List<Models.Product> lp)
        {
            List<Dto_Common_Enteties.ProductDTO1> lnew = new List<Dto_Common_Enteties.ProductDTO1>();
            foreach (var item in lp)
            {
                lnew.Add(ToDto1(item));
            }
            return lnew;
        }


        //עבור בנאי מספר 2
        public static List<Dto_Common_Enteties.ProductDTO2> ToDtoList2(List<Models.Product> lp)
        {
            List<Dto_Common_Enteties.ProductDTO2> lnew = new List<Dto_Common_Enteties.ProductDTO2>();
            foreach (var item in lp)
            {
                lnew.Add(ToDto2(item));
            }
            return lnew;
        }
        //עבור בנאי מספר 3
        public static List<Dto_Common_Enteties.ProductDTO3> ToDtoList3(List<Models.Product> lp)
        {
            List<Dto_Common_Enteties.ProductDTO3> lnew = new List<Dto_Common_Enteties.ProductDTO3>();
            foreach (var item in lp)
            {
                lnew.Add(ToDto3(item));
            }
            return lnew;
        }
    }
}