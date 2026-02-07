using Dto_Common_Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDal_IRepository
{
    public interface IDalCustomer
    {
        Task<Dto_Common_Enteties.CustomerDTO1> exists(string userEmail);
        //Task<Dto_Common_Enteties.CustomerDTO1> newCustomer(Dto_Common_Enteties.CustomerDTO1 customerDto);
        Task<Dto_Common_Enteties.CustomerDTO1> newCustomer(CustomerDTO1 customer);
        //Task<Dto_Common_Enteties.CustomerDTO1> newCustomer(string userName, string userEmail, string userPhone, string userBirthDate);

    }
}