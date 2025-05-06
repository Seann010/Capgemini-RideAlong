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

        [Required]
        [Column("festival_name")]
        public string FestivalName { get; set; }

        [Column("latitude")]
        public int Latitude { get; set; }

        [Column("longitude")]
        public int Longitude { get; set; }

        [Column("address")]
        public string Address { get; set; }

        [Column("music_type")]
        public string MusicType { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Column("picture")]
        public string Picture { get; set; }

        // Navigation property for posts
        public virtual ICollection<Post> Posts { get; set; }
    }
}