using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using RideAlong.Logic.Models;

namespace RideAlong.Models
{
    public class RideCreateViewModel
    {
        public Ride Ride { get; set; }
        public Address StartAddress { get; set; }
        public Address EndAddress { get; set; }
        
        [ValidateNever]
        public FestivalModel festival { get; set; }
    }
}

