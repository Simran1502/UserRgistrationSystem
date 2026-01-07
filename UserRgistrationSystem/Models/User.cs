using System.ComponentModel.DataAnnotations;

namespace UserRgistrationSystem.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(35)]
        public string? FirstName { get; set; }

        [Required, MaxLength(35)]
        public string? LastName { get; set; }

        [Required, MaxLength(50)]
        public string? EmailId { get; set; }

        [Required, MaxLength(15)]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
