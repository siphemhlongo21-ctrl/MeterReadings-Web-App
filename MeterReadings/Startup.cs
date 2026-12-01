using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.Owin;
using Owin;
using MeterReadings.Models;

[assembly: OwinStartupAttribute(typeof(MeterReadings.Startup))]
namespace MeterReadings
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)

        {
            ConfigureAuth(app);
            //createRolesandUsers();
        }

        // In this method we will create default User roles and Admin user for login   
        private void createRolesandUsers()
        {
            ApplicationDbContext context = new ApplicationDbContext();

            var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context));
            var UserManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(context));


            // In Startup iam creating first Admin Role and creating a default Admin User    
             if (!roleManager.RoleExists("Admin"))
            {

                // first we create Admin rool   
                var role = new Microsoft.AspNet.Identity.EntityFramework.IdentityRole();
                role.Name = "Admin";
                roleManager.Create(role);

                //Here we create a Admin super user who will maintain the website                  

                var user = new ApplicationUser();
                user.UserName = "ctadmin";
                user.Email = "max@gmail.com";
                user.PhoneNumber = "0318169600";
                user.Department = "Water";
                user.ServiceNo = "W120001";
                user.Department = "Water";
                user.FirstName = "Adminstrator";
                user.LastName = "ApplicationAdmin";
                user.Position = "Admin";
                string userPWD = "P@ssw0rd1";

                var user2 = new ApplicationUser();
                user2.UserName = "mbono.mtshali";
                user2.Email = "john@gmail.com";
                user2.PhoneNumber = "0318169600";
                user2.Department = "Electricity";
                user2.ServiceNo = "E120001";
                user2.FirstName = "Adminstrator";
                user2.LastName = "ApplicationAdmin";
                user2.Position = "Admin";
                string userPWD2 = "P@ssw0rd1";

                var chkUser = UserManager.Create(user, userPWD);
                var chkUser2 = UserManager.Create(user2, userPWD2);
                //Add default User to Role Admin   
                if (chkUser.Succeeded && chkUser2.Succeeded)
                {
                    var result1 = UserManager.AddToRole(user.Id, "Admin");
                    var result2 = UserManager.AddToRole(user2.Id, "Admin");
                }
            }

            // creating Creating Manager role    
            if (!roleManager.RoleExists("Employee"))
            {
                var role = new Microsoft.AspNet.Identity.EntityFramework.IdentityRole();
                role.Name = "Employee";
                roleManager.Create(role);

            }

            // creating Creating Employee role    
            if (!roleManager.RoleExists("Manager"))
            {
                var role = new Microsoft.AspNet.Identity.EntityFramework.IdentityRole();
                role.Name = "Manager";
                roleManager.Create(role);

            }
        }
    }
}
