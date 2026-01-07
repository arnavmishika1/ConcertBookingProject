using ConcertBooking.WebHost.Utility;

namespace ConcertBooking.WebHost.ViewModels
{
    public class VenueViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public int SeatCapacity { get; set; }
    }
    public class PagedVenueViewModel
    {
        public List<VenueViewModel> Venues { get; set; }
        public PageInfo PageInfo { get; set; }
    }
}
