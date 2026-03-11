using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PrgCar.DataPrg.Repository
{
    public class VM_test
    {
        [Required(ErrorMessage = "لطفا فیلد را پر کنید")]
        public string title_car { get; set; }
    }
}
