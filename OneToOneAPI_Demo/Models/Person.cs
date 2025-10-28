using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OneToOneAPI_Demo.Models
{
    public class Person
    {
        [Key]
        public int PersonId { get; set; }

        [Required]
        public string? Name { get; set; }

        // Navigation property (one-to-one)
        public Passport? Passport { get; set; }
    }
}
