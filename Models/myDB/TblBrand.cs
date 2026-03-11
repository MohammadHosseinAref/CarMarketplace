using System;
using System.Collections.Generic;

namespace PrgCar.Models.myDB
{
    public partial class TblBrand
    {
        public TblBrand()
        {
            TblTypesCars = new HashSet<TblTypesCars>();
        }

        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<TblTypesCars> TblTypesCars { get; set; }
    }
}
