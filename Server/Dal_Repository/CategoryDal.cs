using Dal_Repository.Models;
using Dal_Repository.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//יש אצל המורה עוד יוזינגים שלא שמנו

namespace Dal_Repository
{


    public class CategoryDal:IDal_IRepository.IDalCategory
    {
       Data.MyDbContext db;
        public CategoryDal(Data.MyDbContext db1)
        {
            this.db = db1;

        }
    }
}
