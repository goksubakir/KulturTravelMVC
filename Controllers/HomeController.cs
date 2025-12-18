using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;
using KulturTravelMVC.Models;

namespace KulturTravelMVC.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            return View();
        }

        public ActionResult Contact()
        {
            return View();
        }

        public ActionResult Privacy()
        {
            return View();
        }

        // 🔴 DB BAĞLANTI TESTİ
        public ActionResult DbTest()
        {
            string cs = ConfigurationManager
                .ConnectionStrings["HotelDb"]
                .ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT TOP 1 Name FROM dbo.Hotels",
                    con
                );

                var hotelName = cmd.ExecuteScalar()?.ToString();
                return Content("DB OK ✅ First hotel: " + hotelName);
            }
        }

        public ActionResult Error()
        {
            var requestId = System.Guid.NewGuid().ToString();
            return View(new ErrorViewModel { RequestId = requestId });
        }
    }
}
