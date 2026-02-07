using Dto_Common_Enteties;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository
{
    public class CustomerDal : IDal_IRepository.IDalCustomer
    {
        Data.MyDbContext db;
        public CustomerDal(Data.MyDbContext db1)
        {
            this.db = db1;
        }

        // פונקציה שבודקת האם משתמש קיים כבר
        public async Task<Dto_Common_Enteties.CustomerDTO1> exists(string userEmail)
        {
            var user = await db.Customers
                               .FirstOrDefaultAsync(c => c.Email == userEmail);

            if (user == null) return null;
            return Converters.CustomerConverters.ToDto1(user);
        }

        public async Task<Dto_Common_Enteties.CustomerDTO1> newCustomer(CustomerDTO1 customer)
        {
            var newCustomer = new Models.Customer
            {
                FullName = customer.FullName,
                Email = customer.Email,
                Phone = customer.Phone,
                BirthDate = customer.BirthDate
            };

            db.Customers.Add(newCustomer);
            await db.SaveChangesAsync();

            return Converters.CustomerConverters.ToDto1(newCustomer);
        }

        // פונקציה להוספת לקוח חדש
        //public async Task<Dto_Common_Enteties.CustomerDTO1> newCustomer(
        //    string userName, string userEmail, string userPhone, string userBirthDate)
        //{
        //    DateOnly? birthDate = null;
        //    if (DateTime.TryParse(userBirthDate, out DateTime bd))
        //    {
        //        birthDate = DateOnly.FromDateTime(bd);
        //    }
        //    var newCustomer = new Models.Customer
        //    {
        //        FullName = userName,
        //        Email = userEmail,
        //        Phone = userPhone,
        //        BirthDate = birthDate
        //    };

        //    db.Customers.Add(newCustomer);

        //    await db.SaveChangesAsync();

        //    return Converters.CustomerConverters.ToDto1(newCustomer);
        //}



    }
}

