using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace PrgCar.Models
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        public string Name_Family { get; set; }
        public byte[] imgProfileUser { get; set; }
        public int CountLockOut { get; set; }
    }
}
