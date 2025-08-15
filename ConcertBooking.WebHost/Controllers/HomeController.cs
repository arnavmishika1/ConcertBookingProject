using ConcertBooking.Entities;
using ConcertBooking.Repositories.Interfaces;
using ConcertBooking.WebHost.Models;
using ConcertBooking.WebHost.ViewModels.HomePageViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace ConcertBooking.WebHost.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IConcertRepo _concertRepo;
        private readonly ITicketRepo _ticketRepo;
        private readonly IBookingRepo _bookingRepo;

        public HomeController(ILogger<HomeController> logger,
            IConcertRepo concertRepo,
            ITicketRepo ticketRepo,
            IBookingRepo bookingRepo)
        {
            _logger = logger;
            _concertRepo = concertRepo;
            _ticketRepo = ticketRepo;
            _bookingRepo = bookingRepo;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var concerts = await _concertRepo.GetAll();
            var vm = concerts.Where(x => x.DateTime.Date >= today).Select(x => new HomeConcertViewModel
            {
                ConcertId = x.Id,
                ConcertName = x.Name,
                ArtistName = x.Artist.Name,
                ConcertImage = x.ImageUrl,
                Description = x.Description.Length > 100 ? x.Description.Substring(0, 100) : x.Description
            }).ToList();
            return View(vm);
        }

        public async Task<IActionResult> Details (int id)
        {
            var concert = await _concertRepo.GetById(id);
            if(concert == null)
            {
                return NotFound();
            }
            var vm = new HomeConcertDetailViewModel
            {
                ConcertId = concert.Id,
                ConcertName = concert.Name,
                Description = concert.Description,
                ConcertDateTime = concert.DateTime,
                ConcertImage = concert.ImageUrl,
                VenueName = concert.Venue.Name,
                VenueAddress = concert.Venue.Address,
                ArtistName = concert.Artist.Name,
                ArtistImage = concert.Artist.ImageUrl
            };
            return View(vm);
        }

        [Authorize]
        public async Task<IActionResult> AvailableTickets(int id)
        {
            var concert = await _concertRepo.GetById(id);
            if(concert == null)
            {
                return NotFound();
            }
            var allSeats = Enumerable.Range(1, concert.Venue.SeatCapacity).ToList(); // 1,2,3,4,5
            var bookedTickets = await _ticketRepo.GetBookedTickets(concert.Id); // 2,3
            var availableSeats = allSeats.Except(bookedTickets).ToList();

            var vm = new AvailableTicketViewModel
            {
                ConcertId = concert.Id,
                Concertname = concert.Name,
                AvailableSeats = availableSeats
            }; 

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> BookTickets(int ConcertId, List<int> selectedSeats)
        {
            if(selectedSeats == null || selectedSeats.Count == 0)
            {
                ModelState.AddModelError("", "Please select at least one seat to book.");
                return RedirectToAction("AvailableTickets", new { id = ConcertId });
            }
            // Get user user info
            var claimsIdentity = (ClaimsIdentity)User.Identity;

            // Find a claim
            // In Cookies authentication, NameIdentifier set as a UserId
            var claim = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            var userId = claim.Value;

            var booking = new Booking
            {
                ConcertId = ConcertId,
                BookingDate = DateTime.Now,
                UserId = userId,
            };
            foreach (var seat in selectedSeats)
            {
                booking.Tickets.Add(new Ticket
                {
                    SeatNumber = seat,
                    IsBooked = true
                });
            }
            await _bookingRepo.AddBooking(booking);

            return RedirectToAction("Index");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
