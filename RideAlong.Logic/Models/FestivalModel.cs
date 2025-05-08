using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAlong.Logic.Models
{
    public  class FestivalModel
    {
        public int FestivalId { get; set; }
        public string FestivalName { get; set; }
        //public int Latitude { get; set; }
        //public int Longitude { get; set; }
        public string Address { get; set; }
        public string MusicType { get; set; }
        public string Description { get; set; }
        public string Picture { get; set; }
    }
}
