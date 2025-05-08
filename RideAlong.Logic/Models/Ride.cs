using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAlong.Logic.Models
{
    public class Ride
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int id { get; set; }
        [Column("user_id")]
        public int? user_id { get; set; }
        [Column("start_location_id")]
        public int? start_location_id { get; set; }
        [Column("end_location_id")]
        public int? end_location_id { get; set; }
   
        // Note: Changed from Departure_time to departure_time to match view
        [Column("departure_time")]
        public DateTime departure_time { get; set; }

        [Column("available_seats")]
        public int available_seats { get; set; }
        [Column("notes")]
        public string? notes { get; set; }
        [Column("festival_id")]
        public int? festivalId { get; set; }
    }
}