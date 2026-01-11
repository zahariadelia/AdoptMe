using Microsoft.EntityFrameworkCore;
using AdoptMe.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace AdoptMe.Data
{
    public class AdoptMeContext : IdentityDbContext<IdentityUser>
    {
        public AdoptMeContext(DbContextOptions<AdoptMeContext> options) : base(options) { }

        public DbSet<Animal> Animals { get; set; }
        public DbSet<Shelter> Shelters { get; set; }
        public DbSet<AdoptionRequest> AdoptionRequests { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            modelBuilder.Entity<Shelter>()
                .HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId);

            modelBuilder.Entity<AdoptionRequest>()
                .HasOne(ar => ar.Adopter)
                .WithMany()
                .HasForeignKey(ar => ar.AdopterId);
        }
    }
}