using Microsoft.EntityFrameworkCore;
using TP.Recitales.Api.Models;

namespace TP.Recitales.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Privilege> Privileges { get; set; }
        public DbSet<UserPrivilege> UsersPrivileges { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Recital> Recitales { get; set; }
    }
}