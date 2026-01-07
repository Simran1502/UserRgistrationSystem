using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class UserDetailDbContext : DbContext
    {
        public DbSet<UserDetail> UserDetails {  get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=WIN-J42NG5PFI2B; Database=URS_DB; trustservercertificate=True; integrated security=true");
        }
    }
}
