using Dto_Common_Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ibll_IRepository
{
    public interface IBllPurchaseDetail
    {

        Task addNewPurchaseDetail(PurchaseDetailDTO1 purchaseDetail);


    }
}