using Microsoft.EntityFrameworkCore;
using NewApplication.Models.Entities;


namespace StudyConfigurationWizard.Infrastructure.DbContexts
{
    public class AllInOneServices : DbContext
    {
        public AllInOneServices(DbContextOptions<AllInOneServices> options) : base(options) { }

     
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Configure additional options if needed
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users", schema: "config");

            });

            modelBuilder.Entity<Provider>(entity =>
            {
                entity.ToTable("Providers", schema: "config");
                entity.HasOne(d => d.Servicees).WithMany(p => p.ProviderU)
                   .HasPrincipalKey(p => p.Uid)
                   .HasForeignKey(d => d.ServiceId)
                   .OnDelete(DeleteBehavior.ClientSetNull)
                   .HasConstraintName("FK_Providers_Services");

                entity.HasOne(d => d.Users).WithMany(p => p.ProvidersU)
                  .HasPrincipalKey(p => p.Uid)
                  .HasForeignKey(d => d.UserID)
                  .OnDelete(DeleteBehavior.ClientSetNull)
                  .HasConstraintName("FK_Providers_Users");

            });

            modelBuilder.Entity<Categories>(entity =>
            {
                entity.ToTable("Categories", schema: "config");

            });
            //modelBuilder.ApplyConfigurationsFromAssembly(typeof(CentralAdminDbContext).Assembly);

            modelBuilder.Entity<Servicee>(entity =>
            {
                entity.ToTable("Services","config");

                entity.HasOne(d => d.categories).WithMany(p => p.servicesU)
                    .HasPrincipalKey(p => p.Uid)
                    .HasForeignKey(d => d.CategoryId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Services_Categories");

            });

            modelBuilder.Entity<Addresses>(entity =>
            {
                entity.ToTable("Addresses", "config");

                entity.HasOne(d => d.Users).WithMany(p => p.AddressesU)
                    .HasPrincipalKey(p => p.Uid)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Addresses_Users");

            });

            modelBuilder.Entity<Booking>(entity =>
            {
                entity.ToTable("Bookings", "config");

                entity.HasOne(d => d.Users).WithMany(p => p.BookingU)
                    .HasPrincipalKey(p => p.Uid)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Bookings_Users");

                entity.HasOne(d => d.Servicees).WithMany(p => p.BookingU)
                   .HasPrincipalKey(p => p.Uid)
                   .HasForeignKey(d => d.ServiceId)
                   .OnDelete(DeleteBehavior.ClientSetNull)
                   .HasConstraintName("FK_Bookings_Services");

                entity.HasOne(d => d.Providers).WithMany(p => p.BookingU)
                   .HasPrincipalKey(p => p.Uid)
                   .HasForeignKey(d => d.ProviderId)
                   .OnDelete(DeleteBehavior.ClientSetNull)
                   .HasConstraintName("FK_Bookings_Providers");

                entity.HasOne(d => d.Addressess).WithMany(p => p.BookingU)
                   .HasPrincipalKey(p => p.Uid)
                   .HasForeignKey(d => d.AddressId)
                   .OnDelete(DeleteBehavior.ClientSetNull)
                   .HasConstraintName("FK_Bookings_Addresses");

            });

            modelBuilder.Entity<Ratings>(entity =>
            {
                entity.ToTable("Ratings", "config");

                entity.HasOne(d => d.Providersss).WithMany(p => p.RatingsU)
                    .HasPrincipalKey(p => p.Uid)
                    .HasForeignKey(d => d.ProviderId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Ratings_Providers");

                entity.HasOne(d => d.Users).WithMany(p => p.RatingsU)
                   .HasPrincipalKey(p => p.Uid)
                   .HasForeignKey(d => d.UserId)
                   .OnDelete(DeleteBehavior.ClientSetNull)
                   .HasConstraintName("FK_Ratings_Users");

                entity.HasOne(d => d.Bookings).WithMany(p => p.RatingsU)
                   .HasPrincipalKey(p => p.Uid)
                   .HasForeignKey(d => d.BookingId)
                   .OnDelete(DeleteBehavior.ClientSetNull)
                   .HasConstraintName("FK_Ratings_Bookings");

             
            });

            modelBuilder.Entity<Notifications>(entity =>
            {
                entity.ToTable("Notifications", "config");

                entity.HasOne(d => d.users).WithMany(p => p.NotificationsU)
                    .HasPrincipalKey(p => p.Uid)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Notifications_Users");

                entity.HasOne(d => d.providers).WithMany(p => p.NotificationsU)
                   .HasPrincipalKey(p => p.Uid)
                   .HasForeignKey(d => d.ProviderId)
                   .OnDelete(DeleteBehavior.ClientSetNull)
                   .HasConstraintName("FK_Notifications_Providers");

                entity.HasOne(d => d.bookings).WithMany(p => p.NotificationsU)
                   .HasPrincipalKey(p => p.Uid)
                   .HasForeignKey(d => d.BookingId)
                   .OnDelete(DeleteBehavior.ClientSetNull)
                   .HasConstraintName("FK_Notifications_Bookings");

            });

            base.OnModelCreating(modelBuilder);
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Provider> Providers { get; set; }
        public DbSet<Categories> Categoriess { get; set; }
        public DbSet<Servicee> serviceses { get; set; }
        public DbSet<Addresses> Address { get; set; }
        public DbSet<Booking> Bookingses { get; set; }
        public DbSet<Ratings> Ratingss { get; set; }
        public DbSet<Notifications> Notifications { get; set; }
    }
}