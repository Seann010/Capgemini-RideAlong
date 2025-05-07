using System.ComponentModel.DataAnnotations;

namespace RideAlong.Logic.Models
{
    public class Address
    {
        [Key]
        public int id { get; set; }

        [Required]
        [StringLength(255)]
        public string street { get; set; }

        [Required]
        [StringLength(255)]
        public string city { get; set; }

        [Required]
        [StringLength(255)]
        public string state { get; set; }

        [Required]
        [StringLength(255)]
        public string country { get; set; }

        [Required]
        [StringLength(20)]
        public string postal_code { get; set; }

        public string longitude { get; set; }

        public string latitude { get; set; }
    }
}
