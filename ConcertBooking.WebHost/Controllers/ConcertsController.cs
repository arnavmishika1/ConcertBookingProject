using ConcertBooking.Entities;
using ConcertBooking.Repositories.Interfaces;
using ConcertBooking.WebHost.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace ConcertBooking.WebHost.Controllers
{
    public class ConcertsController : Controller
    {
        private readonly IConcertRepo _concertRepo;
        private readonly IVenueRepo _venueRepo;
        private readonly IArtistRepo _artistRepo;
        private readonly IUtilityRepo _utilityRepo;
        private string containerName = "ConcertImage";
        private readonly IBookingRepo _bookingRepo;

        public ConcertsController(IConcertRepo concertRepo,
            IVenueRepo venueRepo, IArtistRepo artistRepo,
            IUtilityRepo utilityRepo, IBookingRepo bookingRepo)
        {
            _concertRepo = concertRepo;
            _venueRepo = venueRepo;
            _artistRepo = artistRepo;
            _utilityRepo = utilityRepo;
            _bookingRepo = bookingRepo;
        }

        public async Task<IActionResult> Index()
        {
            var concerts = await _concertRepo.GetAll();
            List<ConcertViewModel> vm = new List<ConcertViewModel>();
            foreach (var concert in concerts)
            {
                vm.Add(new ConcertViewModel
                {
                    Id = concert.Id,
                    Name = concert.Name,
                    DateTime = concert.DateTime,
                    VenueName = concert.Venue.Name,
                    ArtistName = concert.Artist.Name
                });
            }
            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var venues = await _venueRepo.GetAll();
            ViewBag.VenueList = new SelectList(venues, "Id", "Name");
            var artists = await _artistRepo.GetAll();
            ViewBag.ArtistList = new SelectList(artists, "Id", "Name");

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateConcertViewModel vm)
        {
            var concert = new Concert
            {
                Name = vm.Name,
                Description = vm.Description,
                DateTime = vm.DateTime,
                VenueId = vm.VenueId,
                ArtistId = vm.ArtistId,
            };
            if(vm.ImageUrl != null)
            {
                concert.ImageUrl = await _utilityRepo.SaveImage(containerName, vm.ImageUrl);
            }
            await _concertRepo.Save(concert);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var concert = await _concertRepo.GetById(id);
            var venues = await _venueRepo.GetAll();
            var artists = await _artistRepo.GetAll();

            ViewBag.VenueList = new SelectList(venues, "Id", "Name");
            ViewBag.ArtistList = new SelectList(artists, "Id", "Name");
            UpdateConcertViewModel vm = new UpdateConcertViewModel
            {
                Id = concert.Id,
                Name = concert.Name,
                Description = concert.Description,
                DateTime = concert.DateTime,
                VenueId = concert.VenueId,
                ArtistId = concert.ArtistId,
                ImageUrl = concert.ImageUrl
            };
            return View(vm);
        }
        public async Task<IActionResult> Edit(UpdateConcertViewModel vm)
        {
            var concert = await _concertRepo.GetById(vm.Id);
            concert.Name = vm.Name;
            concert.Description = vm.Description;
            concert.DateTime = vm.DateTime;
            concert.VenueId = vm.VenueId;
            concert.ArtistId = vm.ArtistId;
            if(vm.ImageUrlFile != null)
            {
                concert.ImageUrl = await _utilityRepo.EditImage(containerName, vm.ImageUrlFile, concert.ImageUrl);
            }
            await _concertRepo.Edit(concert);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var concert = await _concertRepo.GetById(id);
            await _concertRepo.RemoveData(concert);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> GetTickets(int id)
        {
            var bookings = await _bookingRepo.GetAll(id);
            var vm = bookings.Select(b => new DashboardViewModel
            {
                UserName = b.User.UserName,
                ConcertName = b.Concert.Name,
                SeatNumber = string.Join(",", b.Tickets.Select(t => t.SeatNumber))
            });

            return View(vm);
        }
    }
}
