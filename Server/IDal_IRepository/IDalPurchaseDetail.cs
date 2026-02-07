using Dto_Common_Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDal_IRepository
{
    public interface IDalPurchaseDetail
    {
        Task addNewPurchaseDetail(PurchaseDetailDTO1 purchaseDetail);

        public Task<Dictionary<string, object>> getNamesOfProducts(int ProductID, int Quantity);
    }
}