using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PrgCar.DataPrg.Interface
{
    public interface IApplicationUser : IDisposable
    {
        bool checkRepetitious(string Name);
    }
}
