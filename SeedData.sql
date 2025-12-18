-- Sample data insertion script for KulturHotel_db
-- This script adds sample data required for the application to function properly

-- Insert sample hotels
INSERT INTO dbo.Hotels (Name, Country, City, Address, Description, PricePerNight, StarRating, AverageRating, TotalRatings)
VALUES 
('Grand Istanbul Hotel', 'Turkey', 'Istanbul', 'Sultanahmet, Istanbul', 'Luxury accommodation in the historic peninsula with 5-star service.', 2500.00, 5, 4.5, 120),
('Cappadocia Cave Hotel', 'Turkey', 'Nevsehir', 'Goreme, Nevsehir', 'Cave hotel with fairy chimney views.', 1800.00, 4, 4.8, 85),
('Antalya Beach Resort', 'Turkey', 'Antalya', 'Lara, Antalya', '5-star beach resort right on the sea.', 3200.00, 5, 4.6, 200),
('Bodrum Marina Hotel', 'Turkey', 'Bodrum', 'Marina, Bodrum', 'Luxury boutique hotel with marina views, blue cruise experience.', 2800.00, 5, 4.7, 150),
('Cappadocia Luxury Suites', 'Turkey', 'Urgup', 'Urgup, Nevsehir', 'The most luxurious cave hotel in Goreme, with hot air balloon views.', 3500.00, 5, 4.9, 95);

-- Insert sample rooms
INSERT INTO dbo.Rooms (HotelId, Type, MaxGuests, PricePerNight, Description)
VALUES 
-- Grand Istanbul Hotel rooms
(1, 'Single', 1, 2000.00, 'Single room'),
(1, 'Double', 2, 2500.00, 'Double room'),
(1, 'Suite', 4, 5000.00, 'Luxury suite'),

-- Cappadocia Cave Hotel rooms
(2, 'Cave Room', 2, 1800.00, 'Traditional cave room'),
(2, 'Deluxe Cave', 3, 2500.00, 'Spacious cave room'),

-- Antalya Beach Resort rooms
(3, 'Sea View', 2, 3200.00, 'Sea view room'),
(3, 'Family Room', 4, 4500.00, 'Family room'),

-- Bodrum Marina Hotel rooms
(4, 'Marina View', 2, 2800.00, 'Marina view room'),
(4, 'Deluxe Suite', 3, 4000.00, 'Sea view suite'),

-- Cappadocia Luxury Suites rooms
(5, 'Cave Suite', 2, 3500.00, 'Fairy chimney view cave suite'),
(5, 'Royal Cave', 4, 5500.00, 'Premium cave room');

-- Insert sample room amenities
INSERT INTO dbo.RoomAmenities (RoomId, Amenity)
VALUES 
-- Grand Istanbul Hotel - Single room amenities
(1, 'WiFi'), (1, 'TV'), (1, 'Air Conditioning'),

-- Grand Istanbul Hotel - Double room amenities
(2, 'WiFi'), (2, 'TV'), (2, 'Air Conditioning'), (2, 'Balcony'),

-- Grand Istanbul Hotel - Suite room amenities
(3, 'WiFi'), (3, 'TV'), (3, 'Air Conditioning'), (3, 'Jacuzzi'), (3, 'Balcony'),

-- Cappadocia Cave Hotel - Cave Room amenities
(4, 'WiFi'), (4, 'TV'), (4, 'Fireplace'),

-- Cappadocia Cave Hotel - Deluxe Cave amenities
(5, 'WiFi'), (5, 'TV'), (5, 'Fireplace'), (5, 'Balcony'),

-- Antalya Beach Resort - Sea View room amenities
(6, 'WiFi'), (6, 'TV'), (6, 'Air Conditioning'), (6, 'Balcony'),

-- Antalya Beach Resort - Family Room amenities
(7, 'WiFi'), (7, 'TV'), (7, 'Air Conditioning'), (7, 'Balcony'), (7, 'Jacuzzi'),

-- Bodrum Marina Hotel - Marina View room amenities
(8, 'WiFi'), (8, 'TV'), (8, 'Air Conditioning'), (8, 'Balcony'), (8, 'Minibar'),

-- Bodrum Marina Hotel - Deluxe Suite amenities
(9, 'WiFi'), (9, 'TV'), (9, 'Air Conditioning'), (9, 'Jacuzzi'), (9, 'Balcony'),

-- Cappadocia Luxury Suites - Cave Suite amenities
(10, 'WiFi'), (10, 'TV'), (10, 'Fireplace'), (10, 'Jacuzzi'), (10, 'Balcony'),

-- Cappadocia Luxury Suites - Royal Cave amenities
(11, 'WiFi'), (11, 'TV'), (11, 'Fireplace'), (11, 'Jacuzzi'), (11, 'Private Terrace');

-- Insert sample hotel images
INSERT INTO dbo.HotelImages (HotelId, ImagePath, IsPrimary)
VALUES 
(1, '/Content/images/otel1.jpg', 1),
(2, '/Content/images/otel2.jpg', 1),
(3, '/Content/images/otel3.jpg', 1),
(4, '/Content/images/otel4.jpg', 1),
(5, '/Content/images/otel5.jpg', 1);

-- Insert sample users
INSERT INTO dbo.Users (FullName, Email, Password, Role)
VALUES 
('Admin User', 'admin@kultur.com', 'admin123', 'Admin'),
('Test User', 'test@example.com', 'password123', 'User'),
('Another User', 'another@example.com', 'password456', 'User');

-- Insert sample ratings
INSERT INTO dbo.Ratings (HotelId, UserEmail, UserName, Stars, Comment)
VALUES 
(1, 'test@example.com', 'Test User', 5, 'Great hotel, excellent service quality.'),
(1, 'another@example.com', 'Another User', 4, 'I was satisfied overall.'),
(2, 'test@example.com', 'Test User', 5, 'We had a wonderful experience in Cappadocia.'),
(3, 'another@example.com', 'Another User', 4, 'One of Antalya''s beautiful hotels.'),
(4, 'test@example.com', 'Test User', 5, 'We had a great vacation in Bodrum.');

-- Insert sample reservations
INSERT INTO dbo.Reservations (HotelId, HotelName, UserEmail, UserName, RoomId, RoomType, CheckInDate, CheckOutDate, NumberOfGuests, Adults, Children, TotalPrice, Status)
VALUES 
(1, 'Grand Istanbul Hotel', 'test@example.com', 'Test User', 2, 'Double', '2026-06-15', '2026-06-20', 2, 2, 0, 12500.00, 'Confirmed'),
(2, 'Cappadocia Cave Hotel', 'another@example.com', 'Another User', 4, 'Cave Room', '2026-07-10', '2026-07-15', 2, 2, 0, 9000.00, 'Confirmed');