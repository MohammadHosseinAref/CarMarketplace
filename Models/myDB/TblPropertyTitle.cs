using System;
using System.Collections.Generic;

namespace PrgCar.Models.myDB
{
    public partial class TblPropertyTitle
    {
        public TblPropertyTitle()
        {
            TblPropertyValue = new HashSet<TblPropertyValue>();
        }

        public int Id { get; set; }
        public string Property { get; set; }
        public bool? IsShow { get; set; }

        public ICollection<TblPropertyValue> TblPropertyValue { get; set; }
    }
}
