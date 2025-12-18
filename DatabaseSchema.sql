-- KulturHotel_db Database Schema
-- This script creates the necessary tables for storing hotels and ratings in the database

-- 1. Hotels Table
CREATE TABLE dbo.Hotels (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(255) NOT NULL,
    Country NVARCHAR(100) NOT NULL,
    City NVARCHAR(100) NOT NULL,
    Address NVARCHAR(500) NOT NULL,
    Description NVARCHAR(MAX),
    PricePerNight DECIMAL(10, 2) NOT NULL,
    StarRating INT NOT NULL CHECK (StarRating BETWEEN 1 AND 5),
    AverageRating DECIMAL(3, 2) DEFAULT 0,
    TotalRatings INT DEFAULT 0,
    CreatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 DEFAULT SYSUTCDATETIME()
);

-- 2. Rooms Table
CREATE TABLE dbo.Rooms (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    HotelId INT NOT NULL,
    Type NVARCHAR(100) NOT NULL,
    MaxGuests INT NOT NULL,
    PricePerNight DECIMAL(10, 2) NOT NULL,
    Description NVARCHAR(MAX),
    FOREIGN KEY (HotelId) REFERENCES dbo.Hotels(Id) ON DELETE CASCADE
);

-- 3. RoomAmenities Table (Many-to-Many between Rooms and Amenities)
CREATE TABLE dbo.RoomAmenities (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RoomId INT NOT NULL,
    Amenity NVARCHAR(100) NOT NULL,
    FOREIGN KEY (RoomId) REFERENCES dbo.Rooms(Id) ON DELETE CASCADE
);

-- 4. HotelImages Table
CREATE TABLE dbo.HotelImages (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    HotelId INT NOT NULL,
    ImagePath NVARCHAR(500) NOT NULL,
    IsPrimary BIT DEFAULT 0,
    FOREIGN KEY (HotelId) REFERENCES dbo.Hotels(Id) ON DELETE CASCADE
);

-- 5. Ratings Table
CREATE TABLE dbo.Ratings (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    HotelId INT NOT NULL,
    UserEmail NVARCHAR(255) NOT NULL,
    UserName NVARCHAR(255) NOT NULL,
    Stars INT NOT NULL CHECK (Stars BETWEEN 1 AND 5),
    Comment NVARCHAR(MAX),
    CreatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    FOREIGN KEY (HotelId) REFERENCES dbo.Hotels(Id) ON DELETE CASCADE
);

-- 6. Users Table (already exists but adding for completeness)
CREATE TABLE dbo.Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(255) NOT NULL,
    Email NVARCHAR(255) UNIQUE NOT NULL,
    Password NVARCHAR(255) NOT NULL,
    Role NVARCHAR(50) DEFAULT 'User',
    CreatedAt DATETIME2 DEFAULT SYSUTCDATETIME()
);

-- 7. Reservations Table (already exists but adding for completeness)
CREATE TABLE dbo.Reservations (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    HotelId INT NOT NULL,
    HotelName NVARCHAR(255) NOT NULL,
    UserEmail NVARCHAR(255) NOT NULL,
    UserName NVARCHAR(255) NOT NULL,
    RoomId INT NOT NULL,
    RoomType NVARCHAR(100) NOT NULL,
    CheckInDate DATE NOT NULL,
    CheckOutDate DATE NOT NULL,
    NumberOfGuests INT NOT NULL,
    Adults INT NOT NULL,
    Children INT NOT NULL,
    TotalPrice DECIMAL(10, 2) NOT NULL,
    Status NVARCHAR(50) DEFAULT 'Pending',
    CreatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    FOREIGN KEY (HotelId) REFERENCES dbo.Hotels(Id)
);

-- Indexes for better performance
CREATE INDEX IX_Hotels_Country_City ON dbo.Hotels(Country, City);
CREATE INDEX IX_Hotels_Price ON dbo.Hotels(PricePerNight);
CREATE INDEX IX_Hotels_StarRating ON dbo.Hotels(StarRating);
CREATE INDEX IX_Rooms_HotelId ON dbo.Rooms(HotelId);
CREATE INDEX IX_Ratings_HotelId ON dbo.Ratings(HotelId);
CREATE INDEX IX_Ratings_UserEmail ON dbo.Ratings(UserEmail);
CREATE INDEX IX_Reservations_UserEmail ON dbo.Reservations(UserEmail);
CREATE INDEX IX_Reservations_HotelId ON dbo.Reservations(HotelId);

-- Sample data insertion for testing
/*
INSERT INTO dbo.Hotels (Name, Country, City, Address, Description, PricePerNight, StarRating)
VALUES 
('Grand Istanbul Hotel', 'Turkey', 'Istanbul', 'Sultanahmet, Istanbul', 'Luxury accommodation in the historic peninsula with 5-star service.', 2500.00, 5),
('Cappadocia Cave Hotel', 'Turkey', 'Nevsehir', 'Goreme, Nevsehir', 'Cave hotel with fairy chimney views.', 1800.00, 4);

INSERT INTO dbo.Rooms (HotelId, Type, MaxGuests, PricePerNight, Description)
VALUES 
(1, 'Single', 1, 2000.00, 'Single room'),
(1, 'Double', 2, 2500.00, 'Double room'),
(2, 'Cave Room', 2, 1800.00, 'Traditional cave room');

INSERT INTO dbo.RoomAmenities (RoomId, Amenity)
VALUES 
(1, 'WiFi'), (1, 'TV'), (1, 'Air Conditioning'),
(2, 'WiFi'), (2, 'TV'), (2, 'Air Conditioning'), (2, 'Balcony'),
(3, 'WiFi'), (3, 'TV'), (3, 'Fireplace');

INSERT INTO dbo.HotelImages (HotelId, ImagePath, IsPrimary)
VALUES 
(1, '/Content/images/otel1.jpg', 1),
(2, '/Content/images/otel2.jpg', 1);

INSERT INTO dbo.Ratings (HotelId, UserEmail, UserName, Stars, Comment)
VALUES 
(1, 'user@example.com', 'Test User', 5, 'Great hotel, excellent service quality.'),
(1, 'another@example.com', 'Another User', 4, 'I was satisfied overall.');
*/