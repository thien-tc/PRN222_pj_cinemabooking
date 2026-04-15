-- =============================================
-- CINEMA BOOKING SYSTEM (SINGLE CINEMA VERSION)
-- SQL SERVER
-- ONLY TABLE STRUCTURE
-- =============================================
USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'CinemaBookingDB')
BEGIN
    DROP DATABASE CinemaBookingDB;
END
GO
CREATE DATABASE CinemaBookingDB;
GO

USE CinemaBookingDB;
GO

-- =============================================
-- ROLES
-- =============================================
CREATE TABLE Roles (
RoleId INT IDENTITY PRIMARY KEY,
RoleName NVARCHAR(50) NOT NULL
);

-- =============================================
-- USERS
-- =============================================
CREATE TABLE Users (
UserId INT IDENTITY PRIMARY KEY,
FullName NVARCHAR(100),
Email NVARCHAR(100) UNIQUE,
PasswordHash NVARCHAR(255),
Phone NVARCHAR(20),
RoleId INT,
CreatedAt DATETIME DEFAULT GETDATE(),
IsActive BIT DEFAULT 1,


FOREIGN KEY(RoleId) REFERENCES Roles(RoleId)


);

-- =============================================
-- GENRES
-- =============================================
CREATE TABLE Genres (
GenreId INT IDENTITY PRIMARY KEY,
GenreName NVARCHAR(100)
);

-- =============================================
-- MOVIES
-- =============================================
CREATE TABLE Movies (
MovieId INT IDENTITY PRIMARY KEY,
Title NVARCHAR(200) NOT NULL,
Description NVARCHAR(MAX),
Duration INT,
PosterUrl NVARCHAR(500),
TrailerUrl NVARCHAR(500),
ReleaseDate DATE,
Status INT,
CreatedAt DATETIME DEFAULT GETDATE()
);

-- =============================================
-- MOVIE GENRES
-- =============================================
CREATE TABLE MovieGenres (
MovieId INT,
GenreId INT,


PRIMARY KEY(MovieId, GenreId),

FOREIGN KEY(MovieId) REFERENCES Movies(MovieId),
FOREIGN KEY(GenreId) REFERENCES Genres(GenreId)


);

-- =============================================
-- ROOMS (PHÒNG CHIẾU)
-- =============================================
CREATE TABLE Rooms (
RoomId INT IDENTITY PRIMARY KEY,
RoomName NVARCHAR(100),
TotalSeats INT
);

-- =============================================
-- SEATS
-- =============================================
CREATE TABLE Seats (
SeatId INT IDENTITY PRIMARY KEY,
RoomId INT,
SeatRow NVARCHAR(5),
SeatNumber INT,
SeatType INT,


FOREIGN KEY(RoomId) REFERENCES Rooms(RoomId)


);

-- =============================================
-- SEAT PRICES
-- =============================================
CREATE TABLE SeatPrices (
SeatPriceId INT IDENTITY PRIMARY KEY,
SeatType INT,
PriceMultiplier DECIMAL(5,2)
);

-- =============================================
-- SHOWTIMES
-- =============================================
CREATE TABLE Showtimes (
ShowtimeId INT IDENTITY PRIMARY KEY,
MovieId INT,
RoomId INT,
StartTime DATETIME,
EndTime DATETIME,
BasePrice DECIMAL(10,2),


FOREIGN KEY(MovieId) REFERENCES Movies(MovieId),
FOREIGN KEY(RoomId) REFERENCES Rooms(RoomId)


);

-- =============================================
-- SEAT HOLDS (GIỮ GHẾ TẠM)
-- =============================================
CREATE TABLE SeatHolds (
SeatHoldId INT IDENTITY PRIMARY KEY,
SeatId INT,
ShowtimeId INT,
UserId INT,
ExpireTime DATETIME,


FOREIGN KEY(SeatId) REFERENCES Seats(SeatId),
FOREIGN KEY(ShowtimeId) REFERENCES Showtimes(ShowtimeId),
FOREIGN KEY(UserId) REFERENCES Users(UserId)


);

-- =============================================
-- BOOKINGS
-- =============================================
CREATE TABLE Bookings (
BookingId INT IDENTITY PRIMARY KEY,
UserId INT,
ShowtimeId INT,
BookingTime DATETIME DEFAULT GETDATE(),
TotalPrice DECIMAL(10,2),
Status INT,


FOREIGN KEY(UserId) REFERENCES Users(UserId),
FOREIGN KEY(ShowtimeId) REFERENCES Showtimes(ShowtimeId)


);

-- =============================================
-- BOOKING SEATS (VÉ)
-- =============================================
CREATE TABLE BookingSeats (
BookingSeatId INT IDENTITY PRIMARY KEY,
BookingId INT,
SeatId INT,
Price DECIMAL(10,2),
TicketCode NVARCHAR(100) UNIQUE,
TicketStatus INT,


FOREIGN KEY(BookingId) REFERENCES Bookings(BookingId),
FOREIGN KEY(SeatId) REFERENCES Seats(SeatId)


);

-- =============================================
-- PAYMENTS
-- =============================================
CREATE TABLE Payments (
PaymentId INT IDENTITY PRIMARY KEY,
BookingId INT,
PaymentMethod NVARCHAR(50),
Amount DECIMAL(10,2),
PaymentStatus INT,
PaymentTime DATETIME,


FOREIGN KEY(BookingId) REFERENCES Bookings(BookingId)


);

-- =============================================
-- PROMOTIONS
-- =============================================
CREATE TABLE Promotions (
PromotionId INT IDENTITY PRIMARY KEY,
Title NVARCHAR(200),
Description NVARCHAR(MAX),
DiscountPercent INT,
StartDate DATETIME,
EndDate DATETIME,
IsActive BIT
);

-- =============================================
-- BOOKING PROMOTIONS
-- =============================================
CREATE TABLE BookingPromotions (
BookingId INT,
PromotionId INT,


PRIMARY KEY(BookingId, PromotionId),

FOREIGN KEY(BookingId) REFERENCES Bookings(BookingId),
FOREIGN KEY(PromotionId) REFERENCES Promotions(PromotionId)


);

-- =============================================
-- MOVIE REVIEWS
-- =============================================
CREATE TABLE MovieReviews (
ReviewId INT IDENTITY PRIMARY KEY,
MovieId INT,
UserId INT,
Rating INT,
Comment NVARCHAR(MAX),
CreatedAt DATETIME DEFAULT GETDATE(),


FOREIGN KEY(MovieId) REFERENCES Movies(MovieId),
FOREIGN KEY(UserId) REFERENCES Users(UserId)


);

-- =============================================
-- NOTIFICATIONS
-- =============================================
CREATE TABLE Notifications (
NotificationId INT IDENTITY PRIMARY KEY,
UserId INT,
Title NVARCHAR(200),
Message NVARCHAR(MAX),
IsRead BIT DEFAULT 0,
CreatedAt DATETIME DEFAULT GETDATE(),


FOREIGN KEY(UserId) REFERENCES Users(UserId)


);

-- =============================================
-- SYSTEM LOGS
-- =============================================
CREATE TABLE SystemLogs (
LogId INT IDENTITY PRIMARY KEY,
UserId INT,
Action NVARCHAR(200),
LogTime DATETIME DEFAULT GETDATE(),


FOREIGN KEY(UserId) REFERENCES Users(UserId)


);

-- =============================================
-- INDEXES
-- =============================================

CREATE INDEX IDX_Showtimes_MovieId ON Showtimes(MovieId);
CREATE INDEX IDX_Showtimes_RoomId ON Showtimes(RoomId);

CREATE INDEX IDX_Seats_RoomId ON Seats(RoomId);

CREATE INDEX IDX_Bookings_UserId ON Bookings(UserId);

CREATE INDEX IDX_BookingSeats_BookingId ON BookingSeats(BookingId);

CREATE INDEX IDX_SeatHolds_ShowtimeId ON SeatHolds(ShowtimeId);

CREATE INDEX IDX_Payments_BookingId ON Payments(BookingId);
