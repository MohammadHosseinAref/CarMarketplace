using System;
using System.Collections.Generic;

namespace PrgCar.Models.myDB
{
    public partial class TblHistoryClickAccessorUsers
    {
        public int Id { get; set; }
        public int? IdCarAccessori { get; set; }
        public string IdUser { get; set; }

        public TblCarAccessories IdCarAccessoriNavigation { get; set; }
        public AspNetUsers IdUserNavigation { get; set; }
    }
}
