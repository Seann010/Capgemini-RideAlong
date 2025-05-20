using System;

namespace RideAlong.Models
{
    public class BookingViewModel
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Status { get; set; }
        public DateTime BookingDate { get; set; }
    }
}