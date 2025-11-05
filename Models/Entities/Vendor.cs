using System.ComponentModel.DataAnnotations;

namespace Logisticstask.Models.Entities
{
    public class Vendor
    {
        public int Id { get; set; }
        [Required]
        public string pan {  get; set; }
        [Required]
        public string vendorDescription { get; set; }
        public string? financeVendorId { get; set; }
        public string? vendorGroupName { get; set; } 
        public string? vendorGroupId { get; set; } 
        public List<VendorContactPerson> ContactPersons { get; set; }
        public VendorGeoService GeoService { get; set; }

    }
}
