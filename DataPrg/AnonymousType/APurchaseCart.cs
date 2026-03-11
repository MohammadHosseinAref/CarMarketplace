using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PrgCar.DataPrg.AnonymousType
{
    public class APurchaseCart
    {
        public int id_PurchaseCart { get; set; }
        public int id_CarAccessories { get; set; }
        public string title_CarAccessories { get; set; }
        public byte[] img { get; set; }
        public int count_CarAccessoriesRequestUser { get; set; }
        public int countAll_CarAccessories { get; set; }
        public int price_CarAccessories { get; set; }
    }
}
