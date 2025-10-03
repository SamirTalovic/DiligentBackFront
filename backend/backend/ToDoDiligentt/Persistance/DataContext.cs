using Domains;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Persistance
{
    public class DataContext : IdentityDbContext<AppUser>
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }
        public DbSet<TodoItem> TodoItems { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {

            base.OnModelCreating(builder);

            // Fix for SQL Server Identity key length
            builder.Entity<AppUser>(entity =>
            {
                entity.Property(u => u.Id).HasMaxLength(450);
            });

            builder.Entity<IdentityRole>(entity =>
            {
                entity.Property(r => r.Id).HasMaxLength(450);
            });

            builder.Entity<IdentityUserLogin<string>>(entity =>
            {
                entity.Property(l => l.LoginProvider).HasMaxLength(450);
                entity.Property(l => l.ProviderKey).HasMaxLength(450);
            });

            builder.Entity<IdentityUserRole<string>>(entity =>
            {
                entity.Property(r => r.UserId).HasMaxLength(450);

                builder.Entity<AppUser>()
                            .HasMany(u => u.TodoItems)
                            .WithOne(t => t.AppUser)
                            .HasForeignKey(t => t.AppUserId)
                            .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
