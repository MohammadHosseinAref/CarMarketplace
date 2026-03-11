using System;
using System.Collections.Generic;

namespace PrgCar.Models.myDB
{
    public partial class TblProvince
    {
        public TblProvince()
        {
            TblCity = new HashSet<TblCity>();
        }

        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<TblCity> TblCity { get; set; }
    }
}
