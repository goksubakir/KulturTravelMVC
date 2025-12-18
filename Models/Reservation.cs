using System;

namespace KulturTravelMVC.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public int HotelId { get; set; }
        public string HotelName { get; set; }
        public string UserEmail { get; set; }
        public string UserName { get; set; }
        public int RoomId { get; set; }
        public string RoomType { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int NumberOfGuests { get; set; }
        public int Adults { get; set; }
        public int Children { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } // Pending, Confirmed, Cancelled
        public DateTime CreatedAt { get; set; }

        public Reservation()
        {
            Status = "Pending";
            CreatedAt = DateTime.Now;
            Adults = 1;
            Children = 0;
        }

        /// <summary>
        /// Calculates total price based on room price, nights, and guest multiplier
        /// Formula: TotalPrice = PricePerNight × Nights × (Adults + Children × 0.5)
        /// Adults pay full price, children pay 50%
        /// </summary>
        public static decimal CalculateTotalPrice(decimal pricePerNight, int nights, int adults, int children)
        {
            decimal guestMultiplier = adults + (children * 0.5m);
            return pricePerNight * nights * guestMultiplier;
        }
    }
}


