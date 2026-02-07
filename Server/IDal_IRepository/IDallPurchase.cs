using Dto_Common_Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDal_IRepository
{
    public interface IDallPurchase
    {
        //Task<int> addNewPurchase(int CustumerId, int TotalAmount, string? Note);
        Task<int> addNewPurchase(PurchaseDTO1 purchase);

        Task<Dictionary<string, object>> GetNameAndEmail(int id);
    }
}
