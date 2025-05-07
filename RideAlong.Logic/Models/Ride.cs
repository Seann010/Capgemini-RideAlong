using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RideAlong.Logic.Models
{
    public class Ride
    {
        [Key]
        public int id { get; set; }

        public int? user_id { get; set; }

        public int? start_location_id { get; set; }

        public int? end_location_id { get; set; }

        [Required]
        public DateTime Departure_time { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Available seats must be at least 1")]
        public int available_seats { get; set; }

        public string notes { get; set; }

        [Column("festival_id")]
        public int? FestivalId { get; set; }
    }
}
