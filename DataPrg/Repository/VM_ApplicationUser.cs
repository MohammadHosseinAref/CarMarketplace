using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PrgCar.DataPrg.Repository
{
    public class VM_ApplicationUser
    {
        [Required(ErrorMessage = "لطفا فیلد را پر کنید")]
        public string NameFamily { get; set; }
        public string UserName { get; set; }
        public byte[] imgProfileUser { get; set; }
        public int Count_Lock_Out { get; set; }
        [Required(ErrorMessage = "لطفا فیلد را پر کنید")]
        public string  Pass { get; set; }
        [Required(ErrorMessage = "لطفا فیلد را پر کنید")]
        //[Remote("checkRepetitious", "Groups", ErrorMessage = "این نام قبلا ثبت شده است لطفا یک نام دیگر انتخاب کنید")]
        public string  EmailUser { get; set; }
        [Required(ErrorMessage = "لطفا فیلد را پر کنید")]
        //[Remote("checkRepetitious", "Groups", ErrorMessage = "این نام قبلا ثبت شده است لطفا یک نام دیگر انتخاب کنید")]
        public string Phone { get; set; }
    }
}
