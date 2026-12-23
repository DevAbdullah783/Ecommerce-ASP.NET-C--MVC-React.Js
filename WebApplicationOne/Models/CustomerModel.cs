using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationOne.Models
{
    [Table("Customers")]
    public class CustomerModel
    {
        [Key]
        public int CustomerId { get; set; }
 
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? StreetAddress { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public int? ZipCode { get; set; }
        public string? Country { get; set; }

         public string? UserName { get; set; }
        public string Password { get; set; } = string.Empty;
        public string? AccountType { get; set; }
        public string? StoreName { get; set; }

    }
}
