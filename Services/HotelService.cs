using System;
using System.Collections.Generic;
using System.Linq;
using KulturTravelMVC.Models;
using KulturTravelMVC.Services;

namespace KulturTravelMVC.Services
{
    public class HotelService
    {
        private static HotelService _instance;
        private static readonly object _lock = new object();
        private readonly HotelDbService _hotelDbService;

        public static HotelService Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new HotelService();
                        }
                    }
                }
                return _instance;
            }
        }

        private HotelService()
        {
            _hotelDbService = new HotelDbService();
        }

        // Veritabanından oteller çekilecek, bu yüzden statik liste gerekmiyor

        // Veritabanı işlemleri için bu alanlara artık gerek yok
        // private static List<Reservation> _reservations = new List<Reservation>();
        // private static List<Rating> _ratings = new List<Rating>();
        // private static int _nextReservationId = 1;
        // private static int _nextRatingId = 1;

    public List<Hotel> GetAllHotels()
    {
        // Veritabanından otelleri çek
        return _hotelDbService.GetAllHotelsFromDb();
    }

        public Hotel GetHotelById(int id)
        {
            // Veritabanından belirli bir oteli çek
            return _hotelDbService.GetHotelByIdFromDb(id);
        }

    public List<Hotel> SearchHotels(SearchViewModel search)
    {
        // Tüm otelleri veritabanından çek
        var hotels = GetAllHotels().AsQueryable();

        if (!string.IsNullOrEmpty(search.Country))
            hotels = hotels.Where(h => h.Country != null && h.Country.IndexOf(search.Country, StringComparison.OrdinalIgnoreCase) >= 0);

        if (!string.IsNullOrEmpty(search.City))
            hotels = hotels.Where(h => h.City != null && h.City.IndexOf(search.City, StringComparison.OrdinalIgnoreCase) >= 0);

        if (search.MinPrice.HasValue)
            hotels = hotels.Where(h => h.PricePerNight >= search.MinPrice.Value);

        if (search.MaxPrice.HasValue)
            hotels = hotels.Where(h => h.PricePerNight <= search.MaxPrice.Value);

        if (search.StarRating.HasValue)
            hotels = hotels.Where(h => h.StarRating >= search.StarRating.Value);

        return hotels.ToList();
    }

    public List<string> GetCountries()
    {
        // Tüm otelleri veritabanından çek ve ülkeleri döndür
        var hotels = GetAllHotels();
        return hotels.Select(h => h.Country).Distinct().OrderBy(c => c).ToList();
    }

    public List<string> GetCities(string country = "")
    {
        // Tüm otelleri veritabanından çek
        var hotels = GetAllHotels().AsQueryable();
        if (!string.IsNullOrEmpty(country))
            hotels = hotels.Where(h => h.Country == country);
        
        return hotels.Select(h => h.City).Distinct().OrderBy(c => c).ToList();
    }

    public Reservation CreateReservation(Reservation reservation)
    {
        // Veritabanı işlemleri için bu metod güncellenmeli
        // Şimdilik sadece temel işlemleri yapıyoruz
        reservation.CreatedAt = DateTime.Now;
        return reservation;
    }

    public List<Reservation> GetUserReservations(string userEmail)
    {
        // Veritabanı işlemleri için bu metod güncellenmeli
        // Şimdilik boş liste döndürüyoruz
        return new List<Reservation>();
    }

        public Reservation GetReservationById(int id)
        {
            // Veritabanı işlemleri için bu metod güncellenmeli
            // Şimdilik null döndürüyoruz
            return null;
        }

    public Rating AddRating(Rating rating)
    {
        // Veritabanına yorum ekle
        int ratingId = _hotelDbService.AddRatingToDb(rating);
        rating.Id = ratingId;
        rating.CreatedAt = DateTime.Now;

        // Otelin ortalama puanını güncelle
        var hotel = GetHotelById(rating.HotelId);
        if (hotel != null)
        {
            var ratings = GetHotelRatings(rating.HotelId);
            if (ratings.Count > 0)
            {
                hotel.AverageRating = ratings.Average(r => r.Stars);
                hotel.TotalRatings = ratings.Count;
            }
            else
            {
                hotel.AverageRating = 0;
                hotel.TotalRatings = 0;
            }
        }

        return rating;
    }

    public List<Rating> GetHotelRatings(int hotelId)
    {
        // Veritabanından otel yorumlarını çek
        return _hotelDbService.GetHotelRatingsFromDb(hotelId);
    }

    public void UpdateHotel(Hotel hotel)
    {
        // TODO: Veritabanında otel güncelleme işlemi eklenebilir
        // Şimdilik sadece mevcut bellek işlemlerini yapıyoruz
        var existing = GetHotelById(hotel.Id);
        if (existing != null)
        {
            existing.Name = hotel.Name;
            existing.Country = hotel.Country;
            existing.City = hotel.City;
            existing.Address = hotel.Address;
            existing.Description = hotel.Description;
            existing.PricePerNight = hotel.PricePerNight;
            existing.StarRating = hotel.StarRating;
            existing.Images = hotel.Images;
            existing.Rooms = hotel.Rooms;
        }
    }

    public void DeleteHotel(int id)
    {
        // TODO: Veritabanından otel silme işlemi eklenebilir
        // Şimdilik sadece mevcut bellek işlemlerini yapıyoruz
        var hotel = GetHotelById(id);
        if (hotel != null)
        {
            // _hotels.Remove(hotel); // Artık gerekli değil çünkü veritabanı işlemleri yapıyoruz
        }
        }

    public void AddHotel(Hotel hotel)
    {
        // Veritabanına yeni otel ekle
        int newId = _hotelDbService.AddHotelToDb(hotel);
        hotel.Id = newId;

        // Varsayılan değerler
        if (hotel.Images == null || hotel.Images.Count == 0)
        {
            hotel.Images = new List<string> { $"/Content/images/otel{newId}.jpg" };
        }

        if (hotel.AverageRating == 0)
        {
            hotel.AverageRating = 0;
            hotel.TotalRatings = 0;
        }
    }
    }
}

