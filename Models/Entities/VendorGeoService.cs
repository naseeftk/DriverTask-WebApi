using System.ComponentModel.DataAnnotations;

namespace Logisticstask.Models.Entities
{
    public class VendorGeoService
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int ventorId { get; set; }
        public string Address1 { get; set; }
        public string? Address2{ get; set; }
        public string? BuildingNumber{ get; set; }
        public string? Streetname{ get; set; }
        [Required]
        public string City { get; set; }    
        [Required]
        public string State { get; set; }  
        [Required]
        public string Zipcode { get; set; }
        public Vendor vendor { get; set; }
    }
}
