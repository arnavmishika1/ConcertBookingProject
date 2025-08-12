namespace ConcertBooking.WebHost.ViewModels.HomePageViewModels
{
    public class AvailableTicketViewModel
    {
        public int ConcertId { get; set; }
        public string Concertname { get; set; }
        public List<int> AvailableSeats { get; set; }
    }
}
