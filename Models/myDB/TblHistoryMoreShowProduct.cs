using System;
using System.Collections.Generic;

namespace PrgCar.Models.myDB
{
    public partial class TblHistoryMoreShowProduct
    {
        public int Id { get; set; }
        public int? IdCar { get; set; }
        public int? IdCarAccessor { get; set; }
        public int? CountShowCar { get; set; }
        public int? CountShowCarAccssesor { get; set; }

        public TblCarAccessories IdCarAccessorNavigation { get; set; }
        public TblCar IdCarNavigation { get; set; }
    }
}
