using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dto_Common_Enteties
{


        public class PurchaseDetailDTO1 { 
        public int PurchaseId { get; set; } 
        public int ProductId { get; set; } 
        public int Quantity { get; set; } 
        public int CustomerId { get; set; } 
        public bool IsLast { get; set; } }



    
}
