using Dto_Common_Enteties;
using Ibll_IRepository;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace jwerlery_store.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PurchaseController : Controller
    {
        Ibll_IRepository.IBllPurchase p;

        public PurchaseController(Ibll_IRepository.IBllPurchase p1)
        {
            this.p = p1;
        }

        [HttpPost("addNewPurchase")]
        public async Task<int> addNewPurchase([FromBody] PurchaseDTO1 purchase)
        {
            return await p.addNewPurchase(purchase);
        }

    }
}