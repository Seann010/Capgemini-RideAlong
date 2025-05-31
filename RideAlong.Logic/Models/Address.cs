using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RideAlong.Logic.Models
{
    [Table("addresses")]    
    public class Address
    {
        [Column("id")]
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Street { get; set; }

        [Column("city")]    
        [Required]
        [StringLength(255)]
        public string City { get; set; }

        [Column("state")]   
        [Required]
        [StringLength(255)]
        public string State { get; set; }

        [Column("country")] 
        [Required]
        [StringLength(255)]
        public string Country { get; set; }

        [Column("postal_code")] 
        [Required]
        [StringLength(20)]
        public string PostalCode { get; set; }

        public string Longitude { get; set; }
        public string Latitude { get; set; }
    }
}
