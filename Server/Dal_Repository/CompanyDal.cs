using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository
{
    public class CompanyDal : IDal_IRepository.IDalCompany
    {
        Data.MyDbContext db;
        public CompanyDal(Data.MyDbContext db1)
        {
            this.db = db1;

        }
    }
}

