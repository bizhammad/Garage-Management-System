using Microsoft.EntityFrameworkCore;

namespace GMS_Project.Models
{
    public class UserDB : DbContext
    {
        public UserDB(DbContextOptions<UserDB> options) : base(options)
        {

        }
        public DbSet<User> Users { get; set; }

    }
}
