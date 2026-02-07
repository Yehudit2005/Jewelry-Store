using Dto_Common_Enteties;
using Ibll_IRepository;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace jwerlery_store.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : Controller
    {
        Ibll_IRepository.IBllCustomer c;
        public CustomerController(Ibll_IRepository.IBllCustomer c1)
        {
            this.c = c1;
        }

        // פונקציה שבודקת האם לקוח מסוים כבר קיים
        [HttpGet("{userEmail}")]
        public async Task<Dto_Common_Enteties.CustomerDTO1> exists(string userEmail)

        //public async Task<bool> exists(string userEmail)
        {
            return await c.exists(userEmail);
        }
        [HttpPost("newCustomer")]
        public async Task<Dto_Common_Enteties.CustomerDTO1> newCustomer([FromBody] CustomerDTO1 customer)
        {
            return await c.newCustomer(customer);
        }

        //[HttpPost("newCustomer/{userName}/{userEmail}/{userPhone}/{userBirthDate}")]
        // public async Task<Dto_Common_Enteties.CustomerDTO1> newCustomer(string userName, string userEmail, string userPhone, string userBirthDate)
        // {
        //     return await c.newCustomer(userName, userEmail, userPhone, userBirthDate);
        // }

    }
}