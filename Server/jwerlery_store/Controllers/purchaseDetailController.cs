using Dto_Common_Enteties;
using Ibll_IRepository;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace jwerlery_store.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PurchaseDetailController : Controller
    {
        Ibll_IRepository.IBllPurchaseDetail p;

        public PurchaseDetailController(Ibll_IRepository.IBllPurchaseDetail p1)
        {
            this.p = p1;
        }
        [HttpPost("addNewPurchaseDetail")]
        public async Task addNewPurchaseDetail([FromBody] PurchaseDetailDTO1 purchaseDetail)
        {
            await p.addNewPurchaseDetail(purchaseDetail);
        }

    }
}