using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ibll_IRepository
{
    public interface IBllOrder
    {
        public Task sendEmail(Dictionary<string, object> whoAmI, int totalAmount, int customerId);
        public Task sendEmail2(Dictionary<string, object> PurchaseDetail, int Quantity, int customerId);
        public Task SendFinalEmail(int customerId);

    }
}