using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.ThirdProject.Users
{
    internal class PremiumUser : User
    {
        public override string? UserName { get ; set ; }

        public PremiumUser(string username)
        {
            this.UserName = username;
        }
        public override Discount GetDiscount()
        {
            //  PremiumUser: Applies a FlatDiscount of $100. 
            return new FlatDiscount(100);
        }
    }
}
