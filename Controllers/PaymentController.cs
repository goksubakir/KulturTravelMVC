using System.Web.Mvc;
using KulturTravelMVC.Models;
using KulturTravelMVC.Services;

namespace KulturTravelMVC.Controllers
{
    public class PaymentController : Controller
    {
        private readonly ReservationDbService _db = new ReservationDbService();

        // GET: /Payment/Payment?id=123
        public ActionResult Payment(int id)
        {
            if (!IsUserLoggedIn())
            {
                TempData["Message"] = "Ödeme yapmak için lütfen giriş yapın.";
                return RedirectToAction("Login", "Auth");
            }

            var reservation = _db.GetReservationById(id);
            if (reservation == null)
                return RedirectToAction("Search", "Hotel");

            ViewBag.Reservation = reservation;

            return View(new Payment
            {
                ReservationId = reservation.Id,
                Amount = reservation.TotalPrice
            });
        }

        [HttpPost]
        public ActionResult ProcessPayment(Payment payment)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Auth");

            if (string.IsNullOrEmpty(payment.CardNumber) ||
                string.IsNullOrEmpty(payment.CardHolderName) ||
                string.IsNullOrEmpty(payment.ExpiryDate) ||
                string.IsNullOrEmpty(payment.CVV))
            {
                ModelState.AddModelError("", "Lütfen tüm ödeme bilgilerini doldurun.");
                ViewBag.Reservation = _db.GetReservationById(payment.ReservationId);
                return View("Payment", payment);
            }

            // ✅ ödeme yaz + rezervasyonu Confirmed yap
            int paymentId = _db.CreatePaymentAndConfirmReservation(payment);

            return RedirectToAction("Success", new { id = paymentId });
        }

        // GET: /Payment/Success?id=55
        public ActionResult Success(int id)
        {
            var payment = _db.GetPaymentById(id);
            if (payment == null)
                return RedirectToAction("Search", "Hotel");

            return View(payment);
        }

        private bool IsUserLoggedIn() => Session["UserEmail"] != null;
    }
}
