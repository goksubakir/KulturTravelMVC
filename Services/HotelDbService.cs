using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using KulturTravelMVC.Models;

namespace KulturTravelMVC.Services
{
    public class HotelDbService
    {
        private readonly string _connectionString;

        public HotelDbService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["HotelDb"].ConnectionString;
        }

        // Veritabanından tüm otelleri çek
        public List<Hotel> GetAllHotelsFromDb()
        {
            var hotels = new List<Hotel>();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                
                // Hotels tablosundan verileri çek
                var sql = @"
                    SELECT Id, Name, Country, City, Address, Description, PricePerNight, 
                           StarRating, AverageRating, TotalRatings
                    FROM dbo.Hotels
                    ORDER BY Id";

                using (var command = new SqlCommand(sql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var hotel = new Hotel
                        {
                            Id = (int)reader["Id"],
                            Name = reader["Name"].ToString(),
                            Country = reader["Country"].ToString(),
                            City = reader["City"].ToString(),
                            Address = reader["Address"].ToString(),
                            Description = reader["Description"].ToString(),
                            PricePerNight = (decimal)reader["PricePerNight"],
                            StarRating = (int)reader["StarRating"],
                            AverageRating = reader["AverageRating"] == DBNull.Value ? 0 : Convert.ToDouble(reader["AverageRating"]),
                            TotalRatings = reader["TotalRatings"] == DBNull.Value ? 0 : (int)reader["TotalRatings"]
                        };

                        // Otel resimlerini çek
                        hotel.Images = GetHotelImages((int)reader["Id"]);
                        
                        // Otel odalarını çek
                        hotel.Rooms = GetHotelRooms((int)reader["Id"]);

                        hotels.Add(hotel);
                    }
                }
            }

            return hotels;
        }

        // Veritabanından belirli bir oteli çek
        public Hotel GetHotelByIdFromDb(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                var sql = @"
                    SELECT Id, Name, Country, City, Address, Description, PricePerNight, 
                           StarRating, AverageRating, TotalRatings
                    FROM dbo.Hotels
                    WHERE Id = @Id";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var hotel = new Hotel
                            {
                                Id = (int)reader["Id"],
                                Name = reader["Name"].ToString(),
                                Country = reader["Country"].ToString(),
                                City = reader["City"].ToString(),
                                Address = reader["Address"].ToString(),
                                Description = reader["Description"].ToString(),
                                PricePerNight = (decimal)reader["PricePerNight"],
                                StarRating = (int)reader["StarRating"],
                                AverageRating = reader["AverageRating"] == DBNull.Value ? 0 : Convert.ToDouble(reader["AverageRating"]),
                                TotalRatings = reader["TotalRatings"] == DBNull.Value ? 0 : (int)reader["TotalRatings"]
                            };

                            // Otel resimlerini çek
                            hotel.Images = GetHotelImages((int)reader["Id"]);
                            
                            // Otel odalarını çek
                            hotel.Rooms = GetHotelRooms((int)reader["Id"]);

                            return hotel;
                        }
                    }
                }
            }

            return null;
        }

        // Otel resimlerini çek
        private List<string> GetHotelImages(int hotelId)
        {
            var images = new List<string>();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                var sql = "SELECT ImagePath FROM dbo.HotelImages WHERE HotelId = @HotelId ORDER BY Id";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@HotelId", hotelId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            images.Add(reader["ImagePath"].ToString());
                        }
                    }
                }
            }

            // Eğer hiç resim yoksa varsayılan resim ekle
            if (images.Count == 0)
            {
                images.Add($"/Content/images/otel{hotelId}.jpg");
            }

            return images;
        }

        // Otel odalarını çek
        private List<Room> GetHotelRooms(int hotelId)
        {
            var rooms = new List<Room>();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                var sql = @"
                    SELECT Id, HotelId, Type, MaxGuests, PricePerNight, Description
                    FROM dbo.Rooms
                    WHERE HotelId = @HotelId
                    ORDER BY Id";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@HotelId", hotelId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var room = new Room
                            {
                                Id = (int)reader["Id"],
                                HotelId = (int)reader["HotelId"],
                                Type = reader["Type"].ToString(),
                                MaxGuests = (int)reader["MaxGuests"],
                                PricePerNight = (decimal)reader["PricePerNight"],
                                Description = reader["Description"].ToString()
                            };

                            // Oda olanaklarını çek
                            room.Amenities = GetRoomAmenities((int)reader["Id"]);

                            rooms.Add(room);
                        }
                    }
                }
            }

            return rooms;
        }

        // Oda olanaklarını çek
        private List<string> GetRoomAmenities(int roomId)
        {
            var amenities = new List<string>();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                var sql = "SELECT Amenity FROM dbo.RoomAmenities WHERE RoomId = @RoomId ORDER BY Id";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@RoomId", roomId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            amenities.Add(reader["Amenity"].ToString());
                        }
                    }
                }
            }

            return amenities;
        }

        // Yeni bir otel ekle
        public int AddHotelToDb(Hotel hotel)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Otel ekle
                        var sql = @"
                            INSERT INTO dbo.Hotels 
                            (Name, Country, City, Address, Description, PricePerNight, StarRating, AverageRating, TotalRatings)
                            VALUES 
                            (@Name, @Country, @City, @Address, @Description, @PricePerNight, @StarRating, @AverageRating, @TotalRatings);
                            SELECT CAST(SCOPE_IDENTITY() as int);";

                        int hotelId;
                        using (var command = new SqlCommand(sql, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@Name", hotel.Name ?? "");
                            command.Parameters.AddWithValue("@Country", hotel.Country ?? "");
                            command.Parameters.AddWithValue("@City", hotel.City ?? "");
                            command.Parameters.AddWithValue("@Address", hotel.Address ?? "");
                            command.Parameters.AddWithValue("@Description", hotel.Description ?? "");
                            command.Parameters.AddWithValue("@PricePerNight", hotel.PricePerNight);
                            command.Parameters.AddWithValue("@StarRating", hotel.StarRating);
                            command.Parameters.AddWithValue("@AverageRating", hotel.AverageRating);
                            command.Parameters.AddWithValue("@TotalRatings", hotel.TotalRatings);

                            hotelId = (int)command.ExecuteScalar();
                        }

                        // Otel resimlerini ekle
                        if (hotel.Images != null && hotel.Images.Count > 0)
                        {
                            foreach (var image in hotel.Images)
                            {
                                var imageSql = @"
                                    INSERT INTO dbo.HotelImages (HotelId, ImagePath, IsPrimary)
                                    VALUES (@HotelId, @ImagePath, @IsPrimary)";

                                using (var command = new SqlCommand(imageSql, connection, transaction))
                                {
                                    command.Parameters.AddWithValue("@HotelId", hotelId);
                                    command.Parameters.AddWithValue("@ImagePath", image ?? "");
                                    command.Parameters.AddWithValue("@IsPrimary", 0); // Varsayılan olarak primary değil

                                    command.ExecuteNonQuery();
                                }
                            }
                        }

                        // Odaları ekle
                        if (hotel.Rooms != null && hotel.Rooms.Count > 0)
                        {
                            foreach (var room in hotel.Rooms)
                            {
                                var roomSql = @"
                                    INSERT INTO dbo.Rooms 
                                    (HotelId, Type, MaxGuests, PricePerNight, Description)
                                    VALUES 
                                    (@HotelId, @Type, @MaxGuests, @PricePerNight, @Description);
                                    SELECT CAST(SCOPE_IDENTITY() as int);";

                                int roomId;
                                using (var command = new SqlCommand(roomSql, connection, transaction))
                                {
                                    command.Parameters.AddWithValue("@HotelId", hotelId);
                                    command.Parameters.AddWithValue("@Type", room.Type ?? "");
                                    command.Parameters.AddWithValue("@MaxGuests", room.MaxGuests);
                                    command.Parameters.AddWithValue("@PricePerNight", room.PricePerNight);
                                    command.Parameters.AddWithValue("@Description", room.Description ?? "");

                                    roomId = (int)command.ExecuteScalar();
                                }

                                // Oda olanaklarını ekle
                                if (room.Amenities != null && room.Amenities.Count > 0)
                                {
                                    foreach (var amenity in room.Amenities)
                                    {
                                        var amenitySql = @"
                                            INSERT INTO dbo.RoomAmenities (RoomId, Amenity)
                                            VALUES (@RoomId, @Amenity)";

                                        using (var command = new SqlCommand(amenitySql, connection, transaction))
                                        {
                                            command.Parameters.AddWithValue("@RoomId", roomId);
                                            command.Parameters.AddWithValue("@Amenity", amenity ?? "");

                                            command.ExecuteNonQuery();
                                        }
                                    }
                                }
                            }
                        }

                        transaction.Commit();
                        return hotelId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // Yorumu veritabanına ekle
        public int AddRatingToDb(Rating rating)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                var sql = @"
                    INSERT INTO dbo.Ratings 
                    (HotelId, UserEmail, UserName, Stars, Comment)
                    VALUES 
                    (@HotelId, @UserEmail, @UserName, @Stars, @Comment);
                    SELECT CAST(SCOPE_IDENTITY() as int);";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@HotelId", rating.HotelId);
                    command.Parameters.AddWithValue("@UserEmail", rating.UserEmail ?? "");
                    command.Parameters.AddWithValue("@UserName", rating.UserName ?? "");
                    command.Parameters.AddWithValue("@Stars", rating.Stars);
                    command.Parameters.AddWithValue("@Comment", rating.Comment ?? "");

                    return (int)command.ExecuteScalar();
                }
            }
        }

        // Bir otelin tüm yorumlarını çek
        public List<Rating> GetHotelRatingsFromDb(int hotelId)
        {
            var ratings = new List<Rating>();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                var sql = @"
                    SELECT Id, HotelId, UserEmail, UserName, Stars, Comment, CreatedAt
                    FROM dbo.Ratings
                    WHERE HotelId = @HotelId
                    ORDER BY CreatedAt DESC";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@HotelId", hotelId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var rating = new Rating
                            {
                                Id = (int)reader["Id"],
                                HotelId = (int)reader["HotelId"],
                                UserEmail = reader["UserEmail"].ToString(),
                                UserName = reader["UserName"].ToString(),
                                Stars = (int)reader["Stars"],
                                Comment = reader["Comment"].ToString(),
                                CreatedAt = (DateTime)reader["CreatedAt"]
                            };

                            ratings.Add(rating);
                        }
                    }
                }
            }

            return ratings;
        }
    }
}