using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Dto_Common_Enteties
{

    //די טי או עם כל המשתנים 
    public class ProductDTO1
    {


        public int ProductId { get; set; }

        public string ProductName { get; set; } = null!;

        public int CategoryId { get; set; }

        public int CompanyId { get; set; }

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public DateTime UpdateDate { get; set; }
        public string CategoryName { get; set; }
        public string CompanyName { get; set; }
        //public virtual ICollection<PurchaseDetail> PurchaseDetails { get; set; } = new List<PurchaseDetail>();
    }

    public class ProductDTO2
    {



        public string ProductName { get; set; } = null!;
        public string? Description { get; set; }
        public string ImagePath { get; set; }

        public decimal Price { get; set; }

        public int ProductId { get; set; }

        public DateTime UpdateDate { get; set; }
        public string CategoryName { get; set; }
        public string CompanyName { get; set; }

        //public virtual ICollection<PurchaseDetail> PurchaseDetails { get; set; } = new List<PurchaseDetail>();
    }

    //הצגת שם תמונה ומחיר עבור הלקוח
    //זה בשביל הצגת כל המוצרים ביחד
    //הID יגיע גם אבל ללקוח יהיה מוסתר
    //הוא יגיע רק בשביל זיהוי לשלוף פרטי מוצר בעתיד
    public class ProductDTO3
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = null!;

        public decimal Price { get; set; }



        //public virtual ICollection<PurchaseDetail> PurchaseDetails { get; set; } = new List<PurchaseDetail>();
    }

}