using System.Web.Mvc;
using KulturTravelMVC.Models;
using KulturTravelMVC.Services;

namespace KulturTravelMVC.Controllers
{
    public class ReservationController : Controller
    {
        private readonly ReservationDbService _reservationDb = new ReservationDbService();

        // GET: /Reservation/Create  (comes with TempData["Reservation"])
        public ActionResult Create()
        {
            if (!IsUserLoggedIn())
            {
                TempData["Message"] = "Please log in to make a reservation.";
                return RedirectToAction("Login", "Auth");
            }

            var reservationJson = TempData["Reservation"]?.ToString();
            if (string.IsNullOrEmpty(reservationJson))
                return RedirectToAction("Search", "Hotel");

            var reservation = Newtonsoft.Json.JsonConvert.DeserializeObject<Reservation>(reservationJson);
            if (reservation == null)
                return RedirectToAction("Search", "Hotel");

            reservation.UserEmail = GetUserEmail();
            reservation.UserName = GetUserName();

            return View(reservation);
        }

        // POST: /Reservation/Create  (Confirm Reservation / Proceed to Payment buraya vurur)
        [HttpPost]
        public ActionResult Create(Reservation reservation)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Auth");

            reservation.UserEmail = GetUserEmail();
            reservation.UserName = GetUserName();
            if (string.IsNullOrEmpty(reservation.Status))
                reservation.Status = "Pending";

            int newId = _reservationDb.CreateReservation(reservation);

            // ✅ TempData yerine id’yi URL ile taşıyoruz (asla kaybolmaz)
            return RedirectToAction("Payment", "Payment", new { id = newId });
        }

        public ActionResult MyReservations()
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Auth");

            var userEmail = GetUserEmail();
            var reservations = _reservationDb.GetUserReservations(userEmail);

            return View(reservations);
        }

        private bool IsUserLoggedIn() => Session["UserEmail"] != null;
        private string GetUserEmail() => Session["UserEmail"]?.ToString() ?? "";
        private string GetUserName() => Session["UserName"]?.ToString() ?? "";
    }
}
