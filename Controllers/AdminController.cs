using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using KulturTravelMVC.Models;
using KulturTravelMVC.Services;

namespace KulturTravelMVC.Controllers
{
    public class AdminController : Controller
    {
        private readonly HotelService _hotelService;
        private readonly AdminUserDbService _userDb;

        public AdminController()
        {
            _hotelService = HotelService.Instance;
            _userDb = new AdminUserDbService();
        }

        // Admin giriş sayfası
        public ActionResult Login()
        {
            return View();
        }

        // Admin giriş işlemi
        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            // Basit admin kontrolü (şimdilik sabit)
            if (email == "admin@kultur.com" && password == "admin123")
            {
                Session["AdminEmail"] = email;
                Session["AdminName"] = "Admin";
                return RedirectToAction("Dashboard");
            }

            ViewBag.Error = "Geçersiz admin bilgileri!";
            return View();
        }

        // Admin çıkış
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

        // Admin dashboard (otel yönetimi)
        public ActionResult Dashboard()
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login");

            var hotels = _hotelService.GetAllHotels();
            return View(hotels);
        }

        // Otel düzenleme sayfası
        public ActionResult EditHotel(int id)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login");

            var hotel = _hotelService.GetHotelById(id);
            if (hotel == null) return HttpNotFound();

            return View(hotel);
        }

        // Otel güncelleme
        [HttpPost]
        public ActionResult UpdateHotel(int Id, string Name, string Country, string City, string Address, string Description,
            decimal? PricePerNight, int? StarRating, string Images,
            string[] roomTypes, int[] roomMaxGuests, decimal[] roomPrices, string[] roomDescriptions, string[] roomAmenities)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login");

            var existing = _hotelService.GetHotelById(Id);
            if (existing == null)
            {
                TempData["Error"] = "Otel bulunamadı.";
                return RedirectToAction("Dashboard");
            }

            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Country) ||
                string.IsNullOrWhiteSpace(City) || string.IsNullOrWhiteSpace(Address))
            {
                TempData["Error"] = "Lütfen tüm zorunlu alanları doldurun.";
                return RedirectToAction("EditHotel", new { id = Id });
            }

            if (!PricePerNight.HasValue || PricePerNight.Value <= 0)
            {
                TempData["Error"] = "Geçerli bir fiyat giriniz.";
                return RedirectToAction("EditHotel", new { id = Id });
            }

            if (!StarRating.HasValue || StarRating.Value < 1 || StarRating.Value > 5)
            {
                TempData["Error"] = "Yıldız sayısı 1-5 arasında olmalıdır.";
                return RedirectToAction("EditHotel", new { id = Id });
            }

            existing.Name = Name;
            existing.Country = Country;
            existing.City = City;
            existing.Address = Address;
            existing.Description = Description ?? "";
            existing.PricePerNight = PricePerNight.Value;
            existing.StarRating = StarRating.Value;

            if (!string.IsNullOrEmpty(Images))
            {
                try
                {
                    var parsedImages = Newtonsoft.Json.JsonConvert.DeserializeObject<List<string>>(Images);
                    if (parsedImages != null && parsedImages.Count > 0)
                        existing.Images = parsedImages;
                }
                catch { /* mevcut görseller kalsın */ }
            }

            existing.Rooms = new List<Room>();
            if (roomTypes != null && roomTypes.Length > 0)
            {
                int roomId = 1;
                for (int i = 0; i < roomTypes.Length; i++)
                {
                    if (!string.IsNullOrEmpty(roomTypes[i]))
                    {
                        var room = new Room
                        {
                            Id = roomId++,
                            HotelId = Id,
                            Type = roomTypes[i],
                            MaxGuests = roomMaxGuests != null && i < roomMaxGuests.Length ? roomMaxGuests[i] : 2,
                            PricePerNight = roomPrices != null && i < roomPrices.Length ? roomPrices[i] : 0,
                            Description = roomDescriptions != null && i < roomDescriptions.Length ? roomDescriptions[i] : "",
                            Amenities = new List<string>()
                        };

                        if (roomAmenities != null && i < roomAmenities.Length && !string.IsNullOrEmpty(roomAmenities[i]))
                        {
                            room.Amenities = roomAmenities[i].Split(',')
                                .Select(a => a.Trim())
                                .Where(a => !string.IsNullOrEmpty(a))
                                .ToList();
                        }

                        existing.Rooms.Add(room);
                    }
                }
            }

            TempData["Message"] = "Otel başarıyla güncellendi.";
            return RedirectToAction("Dashboard");
        }

        // Otel silme
        [HttpPost]
        public ActionResult DeleteHotel(int id)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login");

            _hotelService.DeleteHotel(id);
            TempData["Message"] = "Otel başarıyla silindi.";
            return RedirectToAction("Dashboard");
        }

        // Yeni otel ekleme sayfası
        [HttpGet]
        public ActionResult AddHotel()
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login");

            return View();
        }

        // Yeni otel ekleme işlemi
        [HttpPost]
        public ActionResult AddHotel(string Name, string Country, string City, string Address, string Description,
            decimal PricePerNight, int StarRating, string Images,
            string[] roomTypes, int[] roomMaxGuests, decimal[] roomPrices, string[] roomDescriptions, string[] roomAmenities)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login");

            var hotel = new Hotel
            {
                Name = Name,
                Country = Country,
                City = City,
                Address = Address,
                Description = Description,
                PricePerNight = PricePerNight,
                StarRating = StarRating,
                Images = new List<string>(),
                Rooms = new List<Room>()
            };

            if (!string.IsNullOrEmpty(Images))
            {
                try
                {
                    hotel.Images = Newtonsoft.Json.JsonConvert.DeserializeObject<List<string>>(Images) ?? new List<string>();
                }
                catch
                {
                    hotel.Images = new List<string>();
                }
            }

            if (roomTypes != null && roomTypes.Length > 0)
            {
                int roomId = 1;
                for (int i = 0; i < roomTypes.Length; i++)
                {
                    if (!string.IsNullOrEmpty(roomTypes[i]))
                    {
                        var room = new Room
                        {
                            Id = roomId++,
                            HotelId = 0,
                            Type = roomTypes[i],
                            MaxGuests = roomMaxGuests != null && i < roomMaxGuests.Length ? roomMaxGuests[i] : 2,
                            PricePerNight = roomPrices != null && i < roomPrices.Length ? roomPrices[i] : 0,
                            Description = roomDescriptions != null && i < roomDescriptions.Length ? roomDescriptions[i] : "",
                            Amenities = new List<string>()
                        };

                        if (roomAmenities != null && i < roomAmenities.Length && !string.IsNullOrEmpty(roomAmenities[i]))
                        {
                            room.Amenities = roomAmenities[i].Split(',')
                                .Select(a => a.Trim())
                                .Where(a => !string.IsNullOrEmpty(a))
                                .ToList();
                        }

                        hotel.Rooms.Add(room);
                    }
                }
            }

            _hotelService.AddHotel(hotel);
            TempData["Message"] = "Otel başarıyla eklendi.";
            return RedirectToAction("Dashboard");
        }

        // ✅ Kullanıcı listesi (DB'den)
        public ActionResult Users()
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login");

            var users = _userDb.GetAllUsers();
            return View(users);
        }

        // ✅ Kullanıcı silme (DB'den)
        [HttpPost]
        public ActionResult DeleteUser(int id)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login");

            if (_userDb.DeleteUserById(id, out string msg))
                TempData["Message"] = msg;
            else
                TempData["Error"] = msg;

            return RedirectToAction("Users");
        }

        private bool IsAdminLoggedIn()
        {
            return Session["AdminEmail"] != null;
        }
    }
}
