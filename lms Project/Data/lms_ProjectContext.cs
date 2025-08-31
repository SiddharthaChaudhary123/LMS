using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using lms_Project.Models;
using lms_Project.Enum;
using System.Text;
using System.Security.Cryptography;

namespace lms_Project.Data
{
    public class lms_ProjectContext : DbContext
    {
        public lms_ProjectContext (DbContextOptions<lms_ProjectContext> options)
            : base(options)
        {
        }

        public DbSet<lms_Project.Models.Book> Book { get; set; } = default!;
        public DbSet<lms_Project.Models.BorrowRecord> BorrowRecord { get; set; } = default!;
        public DbSet<lms_Project.Models.User> User { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    FullName = "Super Admin",
                    Email = "superadmin@admin.com",
                    Password = HashPassword("SuperAdmin123!"), // Hash the password for security
                    Roles = Roles.Admin
                }
            );

        }
        private static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();
            }
        }
    }
}
