
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideAlong.Data.Repositories;
using RideAlong.Logic.IRepositories;
using RideAlong.Logic.Models;
using RideAlong.Models;


namespace RideAlong.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IFestivalRepository _festivalRepository;
        private readonly IAddressRepository _addressRepository;
        private readonly IUserRepository _userRepository;

        public AdminController(IFestivalRepository festivalRepository, IAddressRepository addressRepository, IUserRepository userRepository)
        {
            _festivalRepository = festivalRepository;
            _addressRepository = addressRepository;
            _userRepository = userRepository;
        }

        [HttpGet]
        public IActionResult CreateFestival()
        {
            var model = new FestivalCreateViewModel
            {
                Festival = new FestivalModel(),
                Address = new Address()
            };

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFestival(FestivalCreateViewModel model)
        {
            try
            {
                Console.WriteLine($"ModelState.IsValid: {ModelState.IsValid}");

                foreach (var entry in ModelState)
                {
                    foreach (var error in entry.Value.Errors)
                    {
                        Console.WriteLine($"[Model Error] {entry.Key}: {error.ErrorMessage}");
                    }
                }


                if (!ModelState.IsValid)
                {
                    foreach (var entry in ModelState)
                    {
                        foreach (var error in entry.Value.Errors)
                        {
                            Console.WriteLine($"ModelState error on '{entry.Key}': {error.ErrorMessage}");
                        }
                    }

                    return View(model);
                }

                
                var savedAddress = await _addressRepository.AddAsync(model.Address);

                
                model.Festival.AddressId = savedAddress.Id;
                model.Festival.Picture = "image/festivals/10.jpg";

                
                await _festivalRepository.AddAsync(model.Festival);

                TempData["SuccessMessage"] = "Festival created successfully!";
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error: {ex.Message}");
                return View(model);
            }
        }
        public async Task<IActionResult> Index()
        {
            var festivals = await _festivalRepository.GetAllAsync();
            return View(festivals);
        }
        [HttpGet]
        public async Task<IActionResult> AddAdmin(string searchTerm)
        {
            var users = string.IsNullOrEmpty(searchTerm)
                ? (await _userRepository.GetAllAsync()).ToList()
                : (await _userRepository.SearchUserByNameOrEmailAsync(searchTerm)).ToList();

            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleAdmin(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return NotFound();

            user.Role = user.Role == "Admin" ? "User" : "Admin";
            await _userRepository.UpdateAsync(user);

            TempData["Message"] = $"User '{user.Username}' role updated to {user.Role}";
            return RedirectToAction("AddAdmin");
        }

    }
}
