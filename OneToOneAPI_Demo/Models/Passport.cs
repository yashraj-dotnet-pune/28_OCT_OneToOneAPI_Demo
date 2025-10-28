using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OneToOneAPI_Demo.Models
{
    public class Passport
    {
        [Key]
        public int PassportId { get; set; }

        // Foreign key to Person
        [ForeignKey(nameof(Person))]
        public int PersonId { get; set; }

        [Required]
        public string? PassportNumber { get; set; }

        public DateTime IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }

        // Navigation property
        public Person? Person { get; set; }
    }
}
