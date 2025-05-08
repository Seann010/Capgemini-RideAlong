namespace RideAlong.Models
{
    public class RidesViewModel
    {
        public int id { get; set; }
        public int user_id { get; set; }
        public int start_location_id { get; set; }
        public int end_location_id { get; set; }
        //public datetime departure_time { get; set; }
        public int availaible_seats {get; set;}
        public string notes { get; set;}
    }
}
