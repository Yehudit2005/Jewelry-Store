using Dto_Common_Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bll_Services
{
    public class PurchaseDetailBll : Ibll_IRepository.IBllPurchaseDetail
    {
        IDal_IRepository.IDalPurchaseDetail p;
        Ibll_IRepository.IBllOrder o;

        public PurchaseDetailBll(IDal_IRepository.IDalPurchaseDetail p1, Ibll_IRepository.IBllOrder o1)
        {
            this.p = p1;
            this.o = o1;
        }

        public async Task addNewPurchaseDetail(PurchaseDetailDTO1 purchaseDetail)
        {
            await p.addNewPurchaseDetail(purchaseDetail);

            var PurchaseDetail = await p.getNamesOfProducts(purchaseDetail.ProductId, purchaseDetail.Quantity);

            await o.sendEmail2(PurchaseDetail, purchaseDetail.Quantity, purchaseDetail.CustomerId);

            if (purchaseDetail.IsLast)
            {
                await o.SendFinalEmail(purchaseDetail.CustomerId);
            }
        }



    }
}