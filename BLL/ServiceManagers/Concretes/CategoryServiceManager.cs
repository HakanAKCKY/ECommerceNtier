using BLL.ServiceManagers.Abstracts;
using DAL.Repositories;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.ServiceManagers.Concretes
{
    public class CategoryServiceManager : ServiceManager<Category>, ICategoryServiceManager
    {
        public CategoryServiceManager(IBaseRepository<Category> baseRepository) : base(baseRepository)
        {
        }

        public string CategoryReport()
        {
            throw new NotImplementedException();
        }
    }
}
