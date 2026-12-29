using Microsoft.EntityFrameworkCore;

namespace SchoolMS.Models
{
    public class dbContext : DbContext
    {
        public dbContext(DbContextOptions<dbContext> options) : base(options)
        {
        }
        public DbSet<Guest> guests { get; set; }

        public DbSet<Staff> staff { get; set; }
        public DbSet<Departement> departements { get; set; }
        public DbSet<Room> rooms { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Staff>()
                .HasMany(a => a.guests)
                .WithMany(a => a.staff);

            modelBuilder.Entity<Guest>()
                .HasOne(a => a.Room)
                .WithOne(a => a.Guest)
                .HasForeignKey<Guest>(a => a.RoomId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Staff>()
           .HasOne(a => a.Departement)
           .WithMany(a => a.staffs)
           .HasForeignKey(a => a.DepartementId)
           .OnDelete(DeleteBehavior.NoAction);


            //modelBuilder.Entity<Room>().HasIndex(a=>a.RoomNumber).IsUnique();
        }
    }
}
