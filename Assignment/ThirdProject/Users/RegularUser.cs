using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.ThirdProject.Users
{
    internal class RegularUser : User
    {
        public override string? UserName { get; set; }


        public RegularUser(string username)
        {
            this.UserName = username;
        }

        public override Discount GetDiscount()
        {
            // RegularUser: Applies a PercentageDiscount of 5%.

            return new PercentageDiscount(5);

        }
    }
}
