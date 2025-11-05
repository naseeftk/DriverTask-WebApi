using Logisticstask.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace Logisticstask.Models.Dtos
{
    public class VendorAddDto
    {
        [Required]
        [StringLength(10,MinimumLength =10,ErrorMessage ="10 lenght PanNumber")]
        public string pan { get; set; }
        [Required]
        public string vendorDescription { get; set; }
        public string? financeVendorId { get; set; }
        public string? vendorGroupName { get; set; }
        public string? vendorGroupId { get; set; }

        public VendorAddressDto Address { get; set; }
    }
    public class vendorUpdateDto {
       
        [StringLength(10, MinimumLength = 10, ErrorMessage = "10 lenght PanNumber")]
        public string? pan { get; set; }
      
        public string? vendorDescription { get; set; }
        public string? financeVendorId { get; set; }
        public string? vendorGroupName { get; set; }
        public string? vendorGroupId { get; set; }
               public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public string? BuildingNumber { get; set; }
        public string? Streetname { get; set; }

        public string? City { get; set; }
        
        public string? State { get; set; }
     
       
        public string? Zipcode { get; set; }


    }

    public class vendorViewDto
    { 
        public int vendorId { get; set; }
        public string pan { get; set; }
       
        public string vendorDescription { get; set; }
        public string financeVendorId { get; set; }
        public string vendorGroupName { get; set; }
        public string vendorGroupId { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string BuildingNumber { get; set; }
        public string Streetname { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Zipcode { get; set; }

        public List<vendorPersonViewDto> Persons { get; set; }
    }
    public class vendorPersonViewDto

    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string mobileNumber { get; set; }
 
        public string Email { get; set; }

    }


}
