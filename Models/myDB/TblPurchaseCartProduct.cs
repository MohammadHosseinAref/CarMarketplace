using System;
using System.Collections.Generic;

namespace PrgCar.Models.myDB
{
    public partial class TblPurchaseCartProduct
    {
        public int Id { get; set; }
        public int? IdPurchaseCart { get; set; }
        public int? Price { get; set; }
        public int? Count { get; set; }
        public int? IdCarAccessories { get; set; }

        public TblCarAccessories IdCarAccessoriesNavigation { get; set; }
        public TblPurchaseCarta IdPurchaseCartNavigation { get; set; }
    }
}
