using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyClub
{
    using System.Data.Entity;

    public class MyClubDbInitializer : CreateDatabaseIfNotExists<MyClubDbContext>
    {
        protected override void Seed(MyClubDbContext context)
        {
            // Seed default admin user
            context.Users.Add(new User
            {
                UserName = "admin",
                Password = "admin",
               
            });

            context.SaveChanges();

            base.Seed(context);
        }
    }

}
