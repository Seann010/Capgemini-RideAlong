using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RideAlong.Logic.Models
{
    public class RideBooking
    {
        [Key]
        public int id { get; set; }
        
        [Column("user_id")]
        public int? UserId { get; set; }
        
        [Column("ride_id")]
        public int? RideId { get; set; }
        
        public string status { get; set; }
        
        [Column("booking_date")]
        [Required]
        public DateTime BookingDate { get; set; }
    }
}