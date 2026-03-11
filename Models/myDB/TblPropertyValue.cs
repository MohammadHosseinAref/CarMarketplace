using System;
using System.Collections.Generic;

namespace PrgCar.Models.myDB
{
    public partial class TblPropertyValue
    {
        public int Id { get; set; }
        public string Value { get; set; }
        public int? IdProperty { get; set; }
        public int? IdCar { get; set; }
        public bool? IsShow { get; set; }

        public TblCar IdCarNavigation { get; set; }
        public TblPropertyTitle IdPropertyNavigation { get; set; }
    }
}
