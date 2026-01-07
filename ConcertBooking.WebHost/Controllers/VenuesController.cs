using ConcertBooking.Entities;
using ConcertBooking.Repositories.Interfaces;
using ConcertBooking.WebHost.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ConcertBooking.WebHost.Controllers
{
    public class VenuesController : Controller
    {
        private readonly IVenueRepo _venueRepo;

        public VenuesController(IVenueRepo venueRepo)
        {
            _venueRepo = venueRepo;
        }

        public async Task<IActionResult> Index(string sortOrder, string filterText, int pageNumber = 1, int pageSize = 2, string searchText = null)
        {
            //Set sorting view data:
            ViewData["SortingOrder"] = sortOrder;
            ViewData["Id_Sort"] = sortOrder == "Id_desc" ? "" : "Id_desc";
            ViewData["Name_Sort"] = sortOrder == "Name_desc" ? "Name_asc" : "Name_desc";


            var venues = await _venueRepo.GetAll();

            if(searchText != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchText = filterText;
            }
            ViewData["filterData"] = searchText;

            // sorting
            switch (sortOrder)
            {
                case "Id_desc":
                    venues = venues.OrderByDescending(x => x.Id).ToList();
                    break;
                case "Name_desc":
                    venues = venues.OrderByDescending(x => x.Name).ToList();
                    break;
                case "Name_asc":
                    venues = venues.OrderBy(x => x.Name).ToList();
                    break;
                default:
                    venues = venues.OrderBy(x => x.Id).ToList();
                    break;
            }


            if(!string.IsNullOrEmpty(searchText))
            {
                venues = venues.Where(x => x.Name.Contains(searchText));
            }

            int totalItems = venues.ToList().Count;

            venues = venues.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            List<VenueViewModel> vm = new List<VenueViewModel>();
            foreach(var venue in venues)
            {
                vm.Add(new VenueViewModel
                {
                    Id = venue.Id,
                    Name = venue.Name,
                    Address = venue.Address,
                    SeatCapacity = venue.SeatCapacity
                });
            }

            var pvm = new PagedVenueViewModel
            {
                Venues = vm,
                PageInfo = new Utility.PageInfo
                {
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalItems = totalItems
                }
            };

            return View(pvm);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateVenueViewModel vm)
        {
            var venue = new Venue
            {
                Name = vm.Name,
                Address = vm.Address,
                SeatCapacity = vm.SeatCapacity
            };
            await _venueRepo.Save(venue);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var venue = await _venueRepo.GetById(id);
            var vm = new VenueViewModel
            {
                Id = venue.Id,
                Name = venue.Name,
                Address = venue.Address,
                SeatCapacity = venue.SeatCapacity
            };
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(VenueViewModel vm)
        {
            var venue = new Venue
            {
                Id = vm.Id,
                Name = vm.Name,
                Address = vm.Address,
                SeatCapacity = vm.SeatCapacity
            };
            await _venueRepo.Edit(venue);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var venue = await _venueRepo.GetById(id);
            await _venueRepo.RemoveData(venue);
            return RedirectToAction("Index");
        }
    }
}
