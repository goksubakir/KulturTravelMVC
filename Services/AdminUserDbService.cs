using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using KulturTravelMVC.Models;

namespace KulturTravelMVC.Services
{
    public class AdminUserDbService
    {
        private readonly string _cs =
            ConfigurationManager.ConnectionStrings["HotelDb"].ConnectionString;

        public List<User> GetAllUsers()
        {
            var list = new List<User>();

            using (var con = new SqlConnection(_cs))
            {
                con.Open();

                var sql = @"
SELECT Id, FullName, Email, Password, Role, CreatedAt
FROM dbo.Users
ORDER BY CreatedAt DESC;
";

                using (var cmd = new SqlCommand(sql, con))
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new User
                        {
                            Id = (int)rd["Id"],
                            FullName = rd["FullName"].ToString(),
                            Email = rd["Email"].ToString(),
                            Password = rd["Password"]?.ToString(), // view'da göstermeyeceğiz
                            Role = rd["Role"].ToString(),
                            CreatedAt = (DateTime)rd["CreatedAt"]
                        });
                    }
                }
            }

            return list;
        }

        // FK patlamasın diye: önce Payments + Reservations, sonra User
        public bool DeleteUserById(int userId, out string message)
        {
            message = "";

            using (var con = new SqlConnection(_cs))
            {
                con.Open();

                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        // 1) UserEmail'i bul
                        string email = null;
                        using (var cmdEmail = new SqlCommand("SELECT TOP 1 Email FROM dbo.Users WHERE Id=@Id", con, tx))
                        {
                            cmdEmail.Parameters.AddWithValue("@Id", userId);
                            email = cmdEmail.ExecuteScalar() as string;
                        }

                        if (string.IsNullOrEmpty(email))
                        {
                            tx.Rollback();
                            message = "Kullanıcı bulunamadı.";
                            return false;
                        }

                        // 2) Payments sil (ReservationId üzerinden)
                        // Payments tablosu yoksa hata vermesin diye TRY/CATCH değil, direkt var kabul ediyoruz.
                        // Sende Payments tablosu var.
                        using (var cmdPay = new SqlCommand(@"
DELETE p
FROM dbo.Payments p
INNER JOIN dbo.Reservations r ON r.Id = p.ReservationId
WHERE r.UserEmail = @Email;
", con, tx))
                        {
                            cmdPay.Parameters.AddWithValue("@Email", email);
                            cmdPay.ExecuteNonQuery();
                        }

                        // 3) Reservations sil
                        using (var cmdRes = new SqlCommand(@"
DELETE FROM dbo.Reservations
WHERE UserEmail = @Email;
", con, tx))
                        {
                            cmdRes.Parameters.AddWithValue("@Email", email);
                            cmdRes.ExecuteNonQuery();
                        }

                        // 4) User sil
                        int affected = 0;
                        using (var cmdDel = new SqlCommand("DELETE FROM dbo.Users WHERE Id=@Id", con, tx))
                        {
                            cmdDel.Parameters.AddWithValue("@Id", userId);
                            affected = cmdDel.ExecuteNonQuery();
                        }

                        if (affected <= 0)
                        {
                            tx.Rollback();
                            message = "Kullanıcı silinemedi.";
                            return false;
                        }

                        tx.Commit();
                        message = "Kullanıcı ve ilişkili kayıtlar silindi.";
                        return true;
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        message = "Silme hatası: " + ex.Message;
                        return false;
                    }
                }
            }
        }
    }
}
