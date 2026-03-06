

using Microsoft.AspNetCore.Identity;

namespace DigitalCertificates.Models
{
    public class ApplicationUser : IdentityUser
    {
        // 1 = Admin, 2 = Others (User/Employee/Student)
        public int UserType { get; set; }

        //Add Approval Flag(ONE TIME)
        //✔ New users = NOT approved
        //✔ Admin flips it to true
        public bool IsApproved { get; set; } = false;
    }
}






