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
        public int id { get; set; }
        public int? user_id { get; set; }
        public int? start_location_id { get; set; }
        public int? end_location_id { get; set; }
        public DateTime Departure_time { get; set; }
        public int available_seats { get; set; }
        public string notes { get; set; }
    }
}
