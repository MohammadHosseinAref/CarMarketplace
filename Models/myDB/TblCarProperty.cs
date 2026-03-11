using System;
using System.Collections.Generic;

namespace PrgCar.Models.myDB
{
    public partial class TblCarProperty
    {
        public int Id { get; set; }
        public int? IdCar { get; set; }
        public int? IdProp { get; set; }
    }
}
