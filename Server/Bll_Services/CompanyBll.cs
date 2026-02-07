using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bll_Services
{
    public class CompanyBll : Ibll_IRepository.IBllCompany
    {
        IDal_IRepository.IDalCompany c;
        public CompanyBll(IDal_IRepository.IDalCompany c1)
        {
            this.c = c1;
        }
    }
}
