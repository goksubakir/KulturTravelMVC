using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace KulturTravelMVC.Controllers
{
    public class AuthController : Controller
    {
        // GET: /Auth/Login
        public ActionResult Login()
        {
            return View();
        }

        // GET: /Auth/Signup
        public ActionResult Signup()
        {
            return View();
        }

        // ✅ POST: /Auth/Register  (signup.js buraya vuracak)
        [HttpPost]
        public JsonResult Register(string fullName, string email, string password)
        {
            try
            {
                string cs = ConfigurationManager.ConnectionStrings["HotelDb"].ConnectionString;

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    // Email var mı?
                    using (SqlCommand check = new SqlCommand(
                        "SELECT COUNT(1) FROM dbo.Users WHERE Email=@Email", con))
                    {
                        check.Parameters.AddWithValue("@Email", email);
                        int exists = Convert.ToInt32(check.ExecuteScalar());
                        if (exists > 0)
                            return Json(new { success = false, message = "Bu email zaten kayıtlı." });
                    }

                    // Insert user
                    using (SqlCommand cmd = new SqlCommand(@"
INSERT INTO dbo.Users (FullName, Email, Password, Role, CreatedAt)
VALUES (@FullName, @Email, @Password, 'User', SYSUTCDATETIME());
", con))
                    {
                        cmd.Parameters.AddWithValue("@FullName", fullName);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Password", password); // şimdilik düz (demo)
                        cmd.ExecuteNonQuery();
                    }
                }

                // ✅ Session aç
                Session["UserEmail"] = email;
                Session["UserName"] = fullName;
                Session["UserRole"] = "User";

                // ✅ JS tarafı localStorage'a yazabilsin diye bilgileri dön
                return Json(new
                {
                    success = true,
                    email = email,
                    fullName = fullName,
                    role = "User"
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Register hata: " + ex.Message });
            }
        }

        // ✅ POST: /Auth/DoLogin  (login.js buraya vuracak)
        [HttpPost]
        public JsonResult DoLogin(string email, string password)
        {
            try
            {
                string cs = ConfigurationManager.ConnectionStrings["HotelDb"].ConnectionString;

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1 FullName, Email, Role
FROM dbo.Users
WHERE Email=@Email AND Password=@Password
", con))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Password", password);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                                return Json(new { success = false, message = "Email veya şifre hatalı!" });

                            string fullName = reader["FullName"].ToString();
                            string role = reader["Role"].ToString();

                            // ✅ Session set
                            Session["UserEmail"] = email;
                            Session["UserName"] = fullName;
                            Session["UserRole"] = role;

                            // ✅ JSON response -> login.js localStorage'a yazsın
                            return Json(new
                            {
                                success = true,
                                email = email,
                                fullName = fullName,
                                role = role
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Login hata: " + ex.Message });
            }
        }

        // (Opsiyonel) Eski endpoint - artık şart değil ama dursun
        [HttpPost]
        public JsonResult SetSession(string email, string name)
        {
            Session["UserEmail"] = email;
            Session["UserName"] = name;
            return Json(new { success = true });
        }

        // GET: /Auth/Logout
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
