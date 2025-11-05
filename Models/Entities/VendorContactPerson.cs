using System.ComponentModel.DataAnnotations;

namespace Logisticstask.Models.Entities
{
    public class VendorContactPerson
    {
        [Key]

        public int Id { get; set; }
        public int vendorId { get; set; }
        public bool isdeleted { get; set; }=false;

        [Required]
        public string Name { get; set; }
        public string mobileNumber { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public Vendor Vendor { get; set; }

    }
}
