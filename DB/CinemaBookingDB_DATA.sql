USE CinemaBookingDB
GO

SET NOCOUNT ON

-- =============================================
-- ROLES
-- =============================================
INSERT INTO Roles(RoleName)
VALUES 
('Admin'),
('Staff'),
('Customer')

-- =============================================
-- GENRES
-- =============================================
INSERT INTO Genres(GenreName)
VALUES
('Action'),
('Comedy'),
('Drama'),
('Horror'),
('Sci-Fi'),
('Romance'),
('Adventure'),
('Animation')

-- =============================================
-- USERS (20)
-- =============================================

DECLARE @i INT = 1

WHILE @i <= 20
BEGIN

INSERT INTO Users
(
FullName,
Email,
PasswordHash,
Phone,
RoleId
)
VALUES
(
'User '+CAST(@i AS NVARCHAR),
'user'+CAST(@i AS NVARCHAR)+'@gmail.com',
'hashed_password',
'09000000'+RIGHT('00'+CAST(@i AS NVARCHAR),2),
CASE 
WHEN @i = 1 THEN 1
WHEN @i <= 3 THEN 2
ELSE 3
END
)

SET @i = @i + 1

END

-- =============================================
-- MOVIES (10)
-- =============================================

SET @i = 1

WHILE @i <= 10
BEGIN

INSERT INTO Movies
(
Title,
Description,
Duration,
PosterUrl,
TrailerUrl,
ReleaseDate,
Status
)
VALUES
(
'Movie '+CAST(@i AS NVARCHAR),
'Description for movie '+CAST(@i AS NVARCHAR),
100,
'https://poster.com/'+CAST(@i AS NVARCHAR),
'https://trailer.com/'+CAST(@i AS NVARCHAR),
GETDATE(),
1
)

SET @i = @i + 1

END

-- =============================================
-- MOVIE GENRES
-- =============================================

INSERT INTO MovieGenres
SELECT MovieId,(ABS(CHECKSUM(NEWID()))%8)+1
FROM Movies

-- =============================================
-- ROOMS
-- =============================================

INSERT INTO Rooms(RoomName,TotalSeats)
VALUES
('Room 1',60),
('Room 2',60),
('Room 3',60)

-- =============================================
-- SEAT PRICES
-- =============================================

INSERT INTO SeatPrices(SeatType,PriceMultiplier)
VALUES
(1,1.0),
(2,1.3)

-- =============================================
-- SEATS (180)
-- =============================================

DECLARE @room INT = 1
DECLARE @row CHAR(1)
DECLARE @seat INT

WHILE @room <= 3
BEGIN

SET @row='A'

WHILE @row <= 'F'
BEGIN

SET @seat=1

WHILE @seat <= 10
BEGIN

INSERT INTO Seats
(
RoomId,
SeatRow,
SeatNumber,
SeatType
)
VALUES
(
@room,
@row,
@seat,
CASE WHEN @row IN ('E','F') THEN 2 ELSE 1 END
)

SET @seat=@seat+1

END

SET @row = CHAR(ASCII(@row)+1)

END

SET @room=@room+1

END

-- =============================================
-- SHOWTIMES (30)
-- =============================================

SET @i=1

WHILE @i<=30
BEGIN

INSERT INTO Showtimes
(
MovieId,
RoomId,
StartTime,
EndTime,
BasePrice
)
VALUES
(
(ABS(CHECKSUM(NEWID()))%10)+1,
(ABS(CHECKSUM(NEWID()))%3)+1,
DATEADD(HOUR,@i,GETDATE()),
DATEADD(HOUR,@i+2,GETDATE()),
80000
)

SET @i=@i+1

END

-- =============================================
-- BOOKINGS (40)
-- =============================================

SET @i=1

WHILE @i<=40
BEGIN

INSERT INTO Bookings
(
UserId,
ShowtimeId,
TotalPrice,
Status
)
VALUES
(
(ABS(CHECKSUM(NEWID()))%15)+5,
(ABS(CHECKSUM(NEWID()))%30)+1,
160000,
1
)

SET @i=@i+1

END

-- =============================================
-- BOOKING SEATS (80)
-- =============================================

SET @i=1

WHILE @i<=80
BEGIN

INSERT INTO BookingSeats
(
BookingId,
SeatId,
Price,
TicketCode,
TicketStatus
)
VALUES
(
(ABS(CHECKSUM(NEWID()))%40)+1,
(ABS(CHECKSUM(NEWID()))%180)+1,
80000,
'TK'+CAST(ABS(CHECKSUM(NEWID())) AS NVARCHAR),
1
)

SET @i=@i+1

END

-- =============================================
-- PAYMENTS
-- =============================================

INSERT INTO Payments
(
BookingId,
PaymentMethod,
Amount,
PaymentStatus,
PaymentTime
)
SELECT
BookingId,
'Momo',
TotalPrice,
1,
GETDATE()
FROM Bookings

-- =============================================
-- PROMOTIONS
-- =============================================

INSERT INTO Promotions
(
Title,
Description,
DiscountPercent,
StartDate,
EndDate,
IsActive
)
VALUES
('Student Discount','Student promo',15,GETDATE(),DATEADD(MONTH,2,GETDATE()),1),
('Weekend Deal','Weekend promo',20,GETDATE(),DATEADD(MONTH,1,GETDATE()),1),
('Holiday Sale','Holiday sale',25,GETDATE(),DATEADD(MONTH,3,GETDATE()),1)

-- =============================================
-- REVIEWS (20)
-- =============================================

SET @i=1

WHILE @i<=20
BEGIN

INSERT INTO MovieReviews
(
MovieId,
UserId,
Rating,
Comment
)
VALUES
(
(ABS(CHECKSUM(NEWID()))%10)+1,
(ABS(CHECKSUM(NEWID()))%20)+1,
(ABS(CHECKSUM(NEWID()))%5)+1,
'Great movie'
)

SET @i=@i+1

END

-- =============================================
-- NOTIFICATIONS (15)
-- =============================================

SET @i=1

WHILE @i<=15
BEGIN

INSERT INTO Notifications
(
UserId,
Title,
Message
)
VALUES
(
(ABS(CHECKSUM(NEWID()))%20)+1,
'Promotion',
'New discount available'
)

SET @i=@i+1

END

-- =============================================
-- SYSTEM LOGS (50)
-- =============================================

SET @i=1

WHILE @i<=50
BEGIN

INSERT INTO SystemLogs
(
UserId,
Action
)
VALUES
(
(ABS(CHECKSUM(NEWID()))%20)+1,
'System action '+CAST(@i AS NVARCHAR)
)

SET @i=@i+1

END