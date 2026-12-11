using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto1API.Models
{
    public class VendorModel
    {
        [Key]
        public int VendorId { get; set; }
        public required string PName { get; set; }
        public string? UserId { get; set; }
        public string? Telephone { get; set; }
        public string? Mobilephone { get; set; }
        
    }
}
