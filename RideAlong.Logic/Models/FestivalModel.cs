using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RideAlong.Logic.Models
{
    [Table("festivals")]
    public class FestivalModel
    {
        [Key]
        [Column("id")]
        public int FestivalId { get; set; }

        [Column("festival_name")]
        public string FestivalName { get; set; }
        //public int Latitude { get; set; }
        //public int Longitude { get; set; }
        [Column("address_id")]
        public int AddressId { get; set; } = 0;
        [Column("music_type")]  
        public string MusicType { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Column("picture")]
        public string? Picture { get; set; }

        public virtual ICollection<Post>? Posts { get; set; }
        public Address? Address { get; set; }
    }
}