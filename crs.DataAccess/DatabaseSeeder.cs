using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crs.DataAccess
{
    public class DatabaseSeeder
    {
        private readonly ApplicationDbContext _context;

        public DatabaseSeeder(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            await SeedRolesAsync();
            await SeedAdminUserAsync();
        }

        private async Task SeedRolesAsync()
        {
            if (!await _context.Roles.AnyAsync())
            {
                var roles = new[]
                {
                    new IdentityRole
                    {
                        Name = "Admin",
                        NormalizedName = "ADMIN"
                    },
                    new IdentityRole
                    {
                        Name = "User",
                        NormalizedName = "USER"
                    }
                };

                await _context.Roles.AddRangeAsync(roles);
                await _context.SaveChangesAsync();
            }
        }

        private async Task SeedAdminUserAsync()
        {
            if (!await _context.Users.AnyAsync(u => u.Email == "bishwacrs@yopmail.com"))
            {
                var hasher = new PasswordHasher<IdentityUser>();
                var admin = new IdentityUser
                {
                    Id = Guid.NewGuid().ToString(),
                    UserName = "bishwacrs@yopmail.com",
                    NormalizedUserName = "BISHWACRS@YOPMAIL.COM",
                    Email = "bishwacrs@yopmail.com",
                    NormalizedEmail = "BISHWACRS@YOPMAIL.COM",
                    EmailConfirmed = true,
                    SecurityStamp = Guid.NewGuid().ToString()
                };

                admin.PasswordHash = hasher.HashPassword(admin, "admin123");

                await _context.Users.AddAsync(admin);
                await _context.SaveChangesAsync();

                // Ensure role exists
                var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.NormalizedName == "ADMIN");
                if (adminRole != null)
                {
                    _context.UserRoles.Add(new IdentityUserRole<string>
                    {
                        UserId = admin.Id,
                        RoleId = adminRole.Id
                    });

                    await _context.SaveChangesAsync();
                }
            }
        }
    }
}
