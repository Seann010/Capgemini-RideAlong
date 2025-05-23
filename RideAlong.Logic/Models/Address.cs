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
        public int id { get; set; }
        [Column("street")]  

        [Required]
        [StringLength(255)]
        public string street { get; set; }

        [Column("city")]    
        [Required]
        [StringLength(255)]
        public string city { get; set; }

        [Column("state")]   
        [Required]
        [StringLength(255)]
        public string state { get; set; }

        [Column("country")] 
        [Required]
        [StringLength(255)]
        public string country { get; set; }

        [Column("postal_code")] 
        [Required]
        [StringLength(20)]
        public string postal_code { get; set; }
        [Column("longitude")]    
        public string longitude { get; set; }
        [Column("latitude")]    
        public string latitude { get; set; }

    }
}
