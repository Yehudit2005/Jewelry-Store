using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dto_Common_Enteties
{

        public class PurchaseDTO1
        {


            public int PurchaseId { get; set; }

            public int CustomerId { get; set; }

            public DateOnly? PurchaseDate { get; set; }

            public decimal TotalAmount { get; set; }

            public string? Note { get; set; }
            //public virtual Customer Customer { get; set; } = null!;

            //public virtual ICollection<PurchaseDetail> PurchaseDetails { get; set; } = new List<PurchaseDetail>();


        }


    }

