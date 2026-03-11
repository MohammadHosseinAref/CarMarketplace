using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PrgCar.DataPrg.Repository
{
    public class VM_CarCarAccessories
    {
        public int idCar { get; set; }
        public int idCarAccessor { get; set; }
        public string Title { get; set; }
        public string Price { get; set; }
        public byte[] Img { get; set; }
    }
}
