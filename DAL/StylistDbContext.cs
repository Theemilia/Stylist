using Common.Entities;
using Common.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols;

namespace DAL
{
    public class StylistDbContext : DbContext
    {
        public StylistDbContext()
        {
        }

        public StylistDbContext(DbContextOptions<StylistDbContext> options) : base(options)
        {
        }

        public DbSet<ApplicationRequest> ApplicationRequests { get; set; }
        public DbSet<LookToApplication> LookToApplications { get; set; }
        public DbSet<Look> Looks { get; set; }
        public DbSet<LookToCloth> LookToCloths { get; set; }
        public DbSet<Cloth> Cloths { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost\\MSSQLSERVER02;Database=StylistDB;TrustServerCertificate=True;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Look>()
                .HasMany(ltc => ltc.LookToCloth)
                .WithOne(l => l.Look)
                .HasForeignKey(ltc => ltc.LookId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Cloth>()
                .HasMany(ltc => ltc.LookToCloth)
                .WithOne(c => c.Cloth)
                .HasForeignKey(ltc => ltc.ClothId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Look>()
               .HasMany(ltc => ltc.LookToApplication)
               .WithOne(l => l.Look)
               .HasForeignKey(ltc => ltc.LookId)              
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ApplicationRequest>()
                .HasMany(ltc => ltc.LookToApplication)
                .WithOne(c => c.Application)
                .HasForeignKey(ltc => ltc.ApplicationId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Cloth>()
               .HasOne(ltc => ltc.User)
               .WithMany(c => c.Clothes)
               .HasForeignKey(ltc => ltc.UserId);

            modelBuilder.Entity<Look>()
               .HasOne(ltc => ltc.Creator)
               .WithMany(c => c.Looks)
               .HasForeignKey(ltc => ltc.CreatorId);

            modelBuilder.Entity<ApplicationRequest>()
               .HasOne(ltc => ltc.Stylist)
               .WithMany(c => c.ApplicationRequestsStylist)
               .HasForeignKey(ltc => ltc.StylistId);

            modelBuilder.Entity<ApplicationRequest>()
               .HasOne(ltc => ltc.Client)
               .WithMany(c => c.ApplicationRequestsClients)
               .HasForeignKey(ltc => ltc.ClientId);
        }
    }
}