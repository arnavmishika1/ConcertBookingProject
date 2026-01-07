using ConcertBooking.WebHost.Utility;

namespace ConcertBooking.WebHost.ViewModels
{
    public class ArtistViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Bio { get; set; }
        public string ImageUrl { get; set; }
    }

    public class PagedArtistViewModel
    {
        public List<ArtistViewModel> Artists { get; set; }
        public PageInfo PageInfo { get; set; }
    }
}
