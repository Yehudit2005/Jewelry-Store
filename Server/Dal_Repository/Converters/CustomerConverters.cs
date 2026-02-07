using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository.Converters
{
    internal class CustomerConverters
    {
        //בנאי מספר 1
        public static Dto_Common_Enteties.CustomerDTO1 ToDto1(Models.Customer c)
        {
            Dto_Common_Enteties.CustomerDTO1 pnew = new Dto_Common_Enteties.CustomerDTO1();
        pnew.CustomerId = c.CustomerId;
            pnew.FullName = c.FullName;
            pnew.Phone = c.Phone;
            pnew.Email = c.Email;
            pnew.BirthDate = c.BirthDate;
            return pnew;
        }
        //עבור בנאי מספר 1
        public static List<Dto_Common_Enteties.CustomerDTO1> ToDtoList1(List<Models.Customer> lp)
        {
            List<Dto_Common_Enteties.CustomerDTO1> lnew = new List<Dto_Common_Enteties.CustomerDTO1>();
            foreach (var item in lp)
            {
                lnew.Add(ToDto1(item));
            }
            return lnew;
        }

    }
}
