<<<<<<< HEAD
﻿using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
=======
﻿using System.Configuration;
using System.Data.SqlClient;
>>>>>>> origin/yeni-branch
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
<<<<<<< HEAD
                    "SELECT TOP 1 hotel_name FROM dbo.Hotels",
=======
                    "SELECT TOP 1 Name FROM dbo.Hotels",
>>>>>>> origin/yeni-branch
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

        // POST: /Home/SendContactEmail
        [HttpPost]
        public JsonResult SendContactEmail(string name, string email, string message)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(message))
                {
                    return Json(new { success = false, message = "Lütfen tüm alanları doldurun." });
                }

                // SMTP ayarlarını Web.config'den al
                string smtpHost = ConfigurationManager.AppSettings["SmtpHost"] ?? "smtp.gmail.com";
                int smtpPort = int.Parse(ConfigurationManager.AppSettings["SmtpPort"] ?? "587");
                string smtpUser = ConfigurationManager.AppSettings["SmtpUser"] ?? "";
                string smtpPassword = ConfigurationManager.AppSettings["SmtpPassword"] ?? "";
                bool enableSsl = bool.Parse(ConfigurationManager.AppSettings["SmtpEnableSsl"] ?? "true");
                string recipientEmail = "2100003985@stu.iku.edu.tr";

                // SMTP ayarlarını kontrol et
                if (string.IsNullOrWhiteSpace(smtpUser) || smtpUser.Contains("your-email") || 
                    string.IsNullOrWhiteSpace(smtpPassword) || smtpPassword.Contains("your-app-password"))
                {
                    return Json(new { success = false, message = "SMTP ayarları yapılandırılmamış. Lütfen Web.config dosyasındaki SmtpUser ve SmtpPassword değerlerini gerçek e-posta bilgilerinizle güncelleyin." });
                }

                // Mail mesajı oluştur
                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(smtpUser, "Kültür Travel Contact Form");
                    mail.To.Add(recipientEmail);
                    mail.Subject = $"İletişim Formu: {name}";
                    mail.Body = $"Gönderen Adı Soyadı: {name}\n" +
                               $"Gönderen E-posta: {email}\n\n" +
                               $"Mesaj:\n{message}";
                    mail.IsBodyHtml = false;

                    // SMTP client oluştur ve gönder
                    using (SmtpClient smtp = new SmtpClient(smtpHost, smtpPort))
                    {
                        smtp.Credentials = new NetworkCredential(smtpUser, smtpPassword);
                        smtp.EnableSsl = enableSsl;
                        smtp.Send(mail);
                    }
                }

                return Json(new { success = true, message = "Mesajınız başarıyla gönderildi!" });
            }
            catch (SmtpException ex)
            {
                string errorMessage = "E-posta gönderilirken bir hata oluştu: " + ex.Message;
                
                // Gmail authentication hatası için özel mesaj
                if (ex.Message.Contains("Authentication Required") || ex.Message.Contains("5.7.0"))
                {
                    errorMessage = "Gmail kimlik doğrulama hatası! Gmail normal şifre kabul etmez. " +
                                  "Lütfen Google Hesabınızda 2 Adımlı Doğrulama'yı açın ve " +
                                  "https://myaccount.google.com/apppasswords adresinden App Password (Uygulama Şifresi) oluşturup " +
                                  "Web.config dosyasındaki SmtpPassword değerine bu App Password'ü girin.";
                }
                
                return Json(new { success = false, message = errorMessage });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Bir hata oluştu: " + ex.Message });
            }
        }
    }
}
