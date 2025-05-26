using RideAlong.Logic.Models;

namespace RideAlong.Models
{
    public class FestivalViewModel
    {
        public int Id { get; set; }
        public int FestivalId { get; set; }
        public string FestivalName { get; set; }
        //public int Latitude { get; set; }
        //public int Longitude { get; set; }
        public int AddressId { get; set; }
        public string MusicType { get; set; }
        public string Description { get; set; }
        public string Picture { get; set; }
        public AdressesViewModel Address { get; set; }   
        //public FestivalPictureViewModel FestivalPicture { get; set; }
    }
}
