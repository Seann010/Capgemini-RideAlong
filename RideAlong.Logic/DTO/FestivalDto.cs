using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAlong.Logic.DTO
{
    public class FestivalDto
    {
        public int id { get; set; }
        public string FestivalName { get; set; }
        public int AddressId { get; set; }
        public string MusicType { get; set; }
        public string Description { get; set; }
        public string Picture { get; set; }
    }
}
