using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bll_Services
{
    public class CategoryBll:Ibll_IRepository.IBllCategory
    
    {
        IDal_IRepository.IDalCategory c;
        public CategoryBll(IDal_IRepository.IDalCategory c1)
        {
            this.c = c1;
        }

    }
}
