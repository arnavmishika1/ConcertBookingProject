using ConcertBooking.Entities;
using ConcertBooking.Repositories.Interfaces;
using ConcertBooking.WebHost.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ConcertBooking.WebHost.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ArtistsController : Controller
    {
        private readonly IArtistRepo _artistRepo;
        private readonly IUtilityRepo _utilityRepo;
        private readonly string containerName = "ArtistImage";

        public ArtistsController(IArtistRepo artistRepo, IUtilityRepo utilityRepo)
        {
            _artistRepo = artistRepo;
            _utilityRepo = utilityRepo;
        }

        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 2, string searchText = null)
        {
            var artists = await _artistRepo.GetAll();

            if(!string.IsNullOrEmpty(searchText))
            {
                artists = artists.Where(x => x.Name.Contains(searchText));
            }

            var totalItems = artists.ToList().Count;

            artists = artists.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            List<ArtistViewModel> vm = new List<ArtistViewModel>();
            foreach(var artist in artists)
            {
                vm.Add(new ArtistViewModel
                {
                    Id = artist.Id,
                    Name = artist.Name,
                    Bio = artist.Bio,
                    ImageUrl = artist.ImageUrl,
                });
            }

            var pvm = new PagedArtistViewModel
            {
                Artists = vm,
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
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateArtistViewModel vm)
        {
            var artist = new Artist
            {
                Name = vm.Name,
                Bio = vm.Bio
            };
            if(vm.ImageUrl != null)
            {
                artist.ImageUrl = await _utilityRepo.SaveImage(containerName, vm.ImageUrl);
            }

            await _artistRepo.Save(artist);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var artist = await _artistRepo.GetById(id);
            var vm = new EditArtistViewModel
            {
                Id = artist.Id,
                Name = artist.Name,
                Bio = artist.Bio,
                ImageUrl = artist.ImageUrl
            };

            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(EditArtistViewModel vm)
        {
            //var artist = new Artist
            //{
            //    Id = vm.Id,
            //    Name = vm.Name,
            //    Bio = vm.Bio
            //};
            //if(vm.ImageUrlFile != null)
            //{
            //    artist.ImageUrl = await _utilityRepo.EditImage(containerName, vm.ImageUrlFile, vm.ImageUrl);
            //}

            var artist = await _artistRepo.GetById(vm.Id);
            artist.Name = vm.Name;
            artist.Bio = vm.Bio;
            if(vm.ImageUrlFile != null)
            {
                artist.ImageUrl = await _utilityRepo.EditImage(containerName, vm.ImageUrlFile, artist.ImageUrl);
            }

            await _artistRepo.Edit(artist);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var artist = await _artistRepo.GetById(id);
            await _artistRepo.RemoveData(artist);
            return RedirectToAction("Index");
        }
    }
}
