using System;
using System.Collections.Generic;

namespace PrgCar.Models.myDB
{
    public partial class TblPurchaseCarta
    {
        public TblPurchaseCarta()
        {
            TblPurchaseCartProduct = new HashSet<TblPurchaseCartProduct>();
        }

        public int Id { get; set; }
        public bool? IsPaid { get; set; }
        public string IdUser { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? PaidDate { get; set; }

        public AspNetUsers IdUserNavigation { get; set; }
        public ICollection<TblPurchaseCartProduct> TblPurchaseCartProduct { get; set; }
    }
}
