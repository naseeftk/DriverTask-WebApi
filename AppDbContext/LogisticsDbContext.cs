using Logisticstask.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Logisticstask.AppDbContext
{
    public class LogisticsDbContext:DbContext
    {
        public LogisticsDbContext(DbContextOptions<LogisticsDbContext> options) : base(options) { }
        public DbSet<Vendor> Vendor { get; set; }
        public DbSet<VendorContactPerson> VendorContactPerson { get; set; }
        public DbSet<VendorGeoService> VendorGeoService { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<VendorContactPerson>().HasOne(vc=>vc.Vendor).WithMany(v=>v.ContactPersons).HasForeignKey(vc=>vc.vendorId).OnDelete(DeleteBehavior.Cascade);  
            modelBuilder.Entity<VendorGeoService>().HasOne(vg=>vg.vendor).WithOne(v=>v.GeoService).HasForeignKey<VendorGeoService>(vc=>vc.ventorId).OnDelete(DeleteBehavior.Cascade);

        }



    }
}
