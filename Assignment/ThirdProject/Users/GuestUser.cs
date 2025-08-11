using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.ThirdProject.Users
{
    internal class GuestUser : User
    {
        public override string? UserName { get; set; }

        public GuestUser(string username)
        {
            this.UserName = username;
        }
        public override Discount? GetDiscount()
        {
            //  GuestUser: No discount is applied 
            return null;
        }
    }
}
