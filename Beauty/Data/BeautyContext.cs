using Microsoft.EntityFrameworkCore;
using Beauty.Models;

namespace Beauty.Data
{
    public class BeautyContext : DbContext
    {
        public string DbPath { get; }

        public BeautyContext()
        {
            var folder = Environment.SpecialFolder.ApplicationData;
            var path = Environment.GetFolderPath(folder);
            var dbDir = System.IO.Path.Join(path, "BeautySalon");

            // Ensure directory exists
            if (!System.IO.Directory.Exists(dbDir))
            {
                System.IO.Directory.CreateDirectory(dbDir);
            }

            DbPath = System.IO.Path.Join(dbDir, "beauty.db");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite($"Data Source={DbPath}");
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Master> Masters { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<MasterSchedule> MasterSchedules { get; set; }
        public DbSet<ClientPreference> ClientPreferences { get; set; }
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<InventoryTransaction> InventoryTransactions { get; set; }
        public DbSet<MasterPayroll> MasterPayrolls { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Client)
                .WithMany(c => c.Appointments)
                .HasForeignKey(a => a.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Master)
                .WithMany(m => m.Appointments)
                .HasForeignKey(a => a.MasterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Service)
                .WithMany(s => s.Appointments)
                .HasForeignKey(a => a.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MasterSchedule>()
                .HasOne(ms => ms.Master)
                .WithMany(m => m.Schedules)
                .HasForeignKey(ms => ms.MasterId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ClientPreference>()
                .HasOne(cp => cp.Client)
                .WithMany(c => c.Preferences)
                .HasForeignKey(cp => cp.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<InventoryTransaction>()
                .HasOne(it => it.Inventory)
                .WithMany(i => i.Transactions)
                .HasForeignKey(it => it.InventoryId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MasterPayroll>()
                .HasOne(mp => mp.Master)
                .WithMany()
                .HasForeignKey(mp => mp.MasterId)
                .OnDelete(DeleteBehavior.Restrict);

            // Set decimal precision
            modelBuilder.Entity<Service>()
                .Property(s => s.Price)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Appointment>()
                .Property(a => a.TotalPrice)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Master>()
                .Property(m => m.HourlyRate)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Inventory>()
                .Property(i => i.PricePerUnit)
                .HasPrecision(10, 2);

            modelBuilder.Entity<MasterPayroll>()
                .Property(mp => mp.BaseAmount)
                .HasPrecision(10, 2);

            modelBuilder.Entity<MasterPayroll>()
                .Property(mp => mp.Bonus)
                .HasPrecision(10, 2);

            modelBuilder.Entity<MasterPayroll>()
                .Property(mp => mp.Deductions)
                .HasPrecision(10, 2);

            modelBuilder.Entity<MasterPayroll>()
                .Property(mp => mp.NetAmount)
                .HasPrecision(10, 2);
        }
    }
}
