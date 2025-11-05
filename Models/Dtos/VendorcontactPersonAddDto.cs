using Logisticstask.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace Logisticstask.Models.Dtos
{
    public class VendorcontactPersonAddDto
    {
        

        [Required]
        public string Name { get; set; }
        [StringLength(10,MinimumLength =10)]
        public string mobileNumber { get; set; }
        [EmailAddress(ErrorMessage ="Invalid email format")]
        public string Email { get; set; }
       

    }   
    public class VendorcontactPersonUpdateDto
    {
        

        public string? Name { get; set; }
        [StringLength(10,MinimumLength =10)]
        public string? mobileNumber { get; set; }
        [EmailAddress(ErrorMessage ="Invalid email format")]
        public string? Email { get; set; }
       

    }

}
