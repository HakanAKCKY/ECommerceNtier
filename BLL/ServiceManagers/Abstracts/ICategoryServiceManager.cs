using Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.ServiceManagers.Abstracts
{
    public interface ICategoryServiceManager : IServiceManager<Category>
    {
        //Burada sadece kategoriyi temsil eden özel metotlar tanımlanır.

        string CategoryReport();
    }
}
