using PrgCar.DataPrg.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PrgCar.DataPrg.Abstract
{
    public class Application_User : IApplicationUser
    {
        public bool checkRepetitious(string Name)
        {
            return true;// !(db.TblProductGroup.Where(x => x.Name == Name).Any());
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

    }
}
