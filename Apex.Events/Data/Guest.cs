using System.ComponentModel.DataAnnotations;
namespace Apex.Events.Data
{
    public class Guest
    {
        [Key]
        public int GuestId { get; set; }

        [Required]
        public string FName { get; set; }
        [Required]
        public string LName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Phone { get; set; }

    }
}
