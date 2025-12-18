using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using KulturTravelMVC.Models;

namespace KulturTravelMVC.Services
{
    public class ReservationDbService
    {
        private readonly string _cs =
            ConfigurationManager.ConnectionStrings["HotelDb"].ConnectionString;

        // ✅ Reservation INSERT -> new Id döndürür
        public int CreateReservation(Reservation r)
        {
            using (var con = new SqlConnection(_cs))
            {
                con.Open();

                var sql = @"
INSERT INTO dbo.Reservations
(HotelId, HotelName, UserEmail, UserName, RoomId, RoomType,
 CheckInDate, CheckOutDate, NumberOfGuests, Adults, Children, TotalPrice, Status, CreatedAt)
OUTPUT INSERTED.Id
VALUES
(@HotelId, @HotelName, @UserEmail, @UserName, @RoomId, @RoomType,
 @CheckInDate, @CheckOutDate, @NumberOfGuests, @Adults, @Children, @TotalPrice, @Status, SYSUTCDATETIME());
";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@HotelId", r.HotelId);
                    cmd.Parameters.AddWithValue("@HotelName", r.HotelName ?? "");
                    cmd.Parameters.AddWithValue("@UserEmail", r.UserEmail ?? "");
                    cmd.Parameters.AddWithValue("@UserName", r.UserName ?? "");
                    cmd.Parameters.AddWithValue("@RoomId", r.RoomId);
                    cmd.Parameters.AddWithValue("@RoomType", r.RoomType ?? "");
                    cmd.Parameters.AddWithValue("@CheckInDate", r.CheckInDate);
                    cmd.Parameters.AddWithValue("@CheckOutDate", r.CheckOutDate);
                    cmd.Parameters.AddWithValue("@NumberOfGuests", r.NumberOfGuests);
                    cmd.Parameters.AddWithValue("@Adults", r.Adults);
                    cmd.Parameters.AddWithValue("@Children", r.Children);
                    cmd.Parameters.AddWithValue("@TotalPrice", r.TotalPrice);
                    cmd.Parameters.AddWithValue("@Status", string.IsNullOrEmpty(r.Status) ? "Pending" : r.Status);

                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        // ✅ Kullanıcının rezervasyonları (MyReservations)
        public List<Reservation> GetUserReservations(string userEmail)
        {
            var list = new List<Reservation>();

            using (var con = new SqlConnection(_cs))
            {
                con.Open();

                var sql = @"
SELECT Id, HotelId, HotelName, UserEmail, UserName, RoomId, RoomType,
       CheckInDate, CheckOutDate, NumberOfGuests, Adults, Children, TotalPrice, Status, CreatedAt
FROM dbo.Reservations
WHERE UserEmail = @UserEmail
ORDER BY CreatedAt DESC;
";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@UserEmail", userEmail ?? "");

                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            list.Add(new Reservation
                            {
                                Id = (int)rd["Id"],
                                HotelId = (int)rd["HotelId"],
                                HotelName = rd["HotelName"].ToString(),
                                UserEmail = rd["UserEmail"].ToString(),
                                UserName = rd["UserName"].ToString(),
                                RoomId = (int)rd["RoomId"],
                                RoomType = rd["RoomType"].ToString(),
                                CheckInDate = (DateTime)rd["CheckInDate"],
                                CheckOutDate = (DateTime)rd["CheckOutDate"],
                                NumberOfGuests = (int)rd["NumberOfGuests"],
                                Adults = (int)rd["Adults"],
                                Children = (int)rd["Children"],
                                TotalPrice = Convert.ToDecimal(rd["TotalPrice"]),
                                Status = rd["Status"].ToString(),
                                CreatedAt = (DateTime)rd["CreatedAt"]
                            });
                        }
                    }
                }
            }

            return list;
        }

        // ✅ Payment ekranı için: ReservationId ile rezervasyonu çekmek gerekiyordu (HotelService'den kurtulduk)
        public Reservation GetReservationById(int reservationId)
        {
            using (var con = new SqlConnection(_cs))
            {
                con.Open();

                var sql = @"
SELECT TOP 1 Id, HotelId, HotelName, UserEmail, UserName, RoomId, RoomType,
       CheckInDate, CheckOutDate, NumberOfGuests, Adults, Children, TotalPrice, Status, CreatedAt
FROM dbo.Reservations
WHERE Id = @Id;
";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Id", reservationId);

                    using (var rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) return null;

                        return new Reservation
                        {
                            Id = (int)rd["Id"],
                            HotelId = (int)rd["HotelId"],
                            HotelName = rd["HotelName"].ToString(),
                            UserEmail = rd["UserEmail"].ToString(),
                            UserName = rd["UserName"].ToString(),
                            RoomId = (int)rd["RoomId"],
                            RoomType = rd["RoomType"].ToString(),
                            CheckInDate = (DateTime)rd["CheckInDate"],
                            CheckOutDate = (DateTime)rd["CheckOutDate"],
                            NumberOfGuests = (int)rd["NumberOfGuests"],
                            Adults = (int)rd["Adults"],
                            Children = (int)rd["Children"],
                            TotalPrice = Convert.ToDecimal(rd["TotalPrice"]),
                            Status = rd["Status"].ToString(),
                            CreatedAt = (DateTime)rd["CreatedAt"]
                        };
                    }
                }
            }
        }

        // ✅ Payment INSERT + Reservation.Status='Confirmed' (tek transaction)
        public int CreatePaymentAndConfirmReservation(Payment p)
        {
            using (var con = new SqlConnection(_cs))
            {
                con.Open();

                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        var insertPayment = @"
INSERT INTO dbo.Payments
(ReservationId, CardNumber, CardHolderName, ExpiryDate, CVV,
 Amount, PaymentMethod, PaymentDate, Status)
OUTPUT INSERTED.Id
VALUES
(@ReservationId, @CardNumber, @CardHolderName, @ExpiryDate, @CVV,
 @Amount, @PaymentMethod, SYSUTCDATETIME(), 'Completed');
";

                        int paymentId;

                        using (var cmd = new SqlCommand(insertPayment, con, tx))
                        {
                            cmd.Parameters.AddWithValue("@ReservationId", p.ReservationId);
                            cmd.Parameters.AddWithValue("@CardNumber", p.CardNumber ?? "");
                            cmd.Parameters.AddWithValue("@CardHolderName", p.CardHolderName ?? "");
                            cmd.Parameters.AddWithValue("@ExpiryDate", p.ExpiryDate ?? "");
                            cmd.Parameters.AddWithValue("@CVV", p.CVV ?? "");
                            cmd.Parameters.AddWithValue("@Amount", p.Amount);
                            cmd.Parameters.AddWithValue("@PaymentMethod", string.IsNullOrEmpty(p.PaymentMethod) ? "Credit Card" : p.PaymentMethod);

                            paymentId = (int)cmd.ExecuteScalar();
                        }

                        var updateReservation = @"
UPDATE dbo.Reservations
SET Status = 'Confirmed'
WHERE Id = @Id;
";

                        using (var cmd2 = new SqlCommand(updateReservation, con, tx))
                        {
                            cmd2.Parameters.AddWithValue("@Id", p.ReservationId);
                            cmd2.ExecuteNonQuery();
                        }

                        tx.Commit();
                        return paymentId;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        // ✅ Success sayfası için Payment getir
        public Payment GetPaymentById(int paymentId)
        {
            using (var con = new SqlConnection(_cs))
            {
                con.Open();

                var sql = @"
SELECT *
FROM dbo.Payments
WHERE Id = @Id;
";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Id", paymentId);

                    using (var rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) return null;

                        return new Payment
                        {
                            Id = (int)rd["Id"],
                            ReservationId = (int)rd["ReservationId"],
                            CardNumber = rd["CardNumber"].ToString(),
                            CardHolderName = rd["CardHolderName"].ToString(),
                            ExpiryDate = rd["ExpiryDate"].ToString(),
                            CVV = rd["CVV"].ToString(),
                            Amount = Convert.ToDecimal(rd["Amount"]),
                            PaymentMethod = rd["PaymentMethod"].ToString(),
                            PaymentDate = Convert.ToDateTime(rd["PaymentDate"]),
                            Status = rd["Status"].ToString()
                        };
                    }
                }
            }
        }
    }
}
