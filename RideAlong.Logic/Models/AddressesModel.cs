using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAlong.Logic.Models
{
    public class AddressesModel
    {
        public int AdressId { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string postal_code { get; set; }
        public int FestivalId { get; set; }
        public int Latitude { get; set; }
        public int Longitude { get; set; }
    }
}
