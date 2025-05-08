using RideAlong.Logic.Models;

namespace RideAlong.Models
{
    public class RideCreateViewModel
    {
        public Ride Ride { get; set; }
        public Address StartAddress { get; set; }
        public FestivalModel festival { get; set; }
    }
}

