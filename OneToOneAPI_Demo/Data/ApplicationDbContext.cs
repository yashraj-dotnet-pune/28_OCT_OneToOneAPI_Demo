using Microsoft.EntityFrameworkCore;
using OneToOneAPI_Demo.Models;

namespace OneToOneAPI_Demo.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Person> Persons { get; set; } = null!;
        public DbSet<Passport> Passports { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure one-to-one relationship:
            modelBuilder.Entity<Person>()
                .HasOne(p => p.Passport)
                .WithOne(pf => pf.Person)
                .HasForeignKey<Passport>(pf => pf.PersonId);

            // Optionally: make PersonId unique on Passport to enforce one-to-one
            modelBuilder.Entity<Passport>()
                .HasIndex(p => p.PersonId)
                .IsUnique();
        }
    }
}
