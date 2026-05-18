-- ============================================================
-- OCEANGATE: DENIZALTI SEFER VE SU ALTI OTEL REZERVASYON
-- Veritabani: OceangateDB
-- Normal Form: 3NF
-- Gelistiriciler: A. Batuhan Yilmaz (230401125),
--                 Arda Arslan      (230401052),
--                 Veysel Dalci     (230401066)
-- ============================================================

USE master;
GO

-- Veritabanı yoksa oluştur
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'OceangateDB')
    CREATE DATABASE OceangateDB
    COLLATE Turkish_CI_AS;
GO

USE OceangateDB;
GO

-- ============================================================
-- 1. TABLO: Submarines (Denizalti ve Teknik Bilgiler)
-- Operasyonel kisitlar MaxDayLimit ve MaxPassengers ile
-- business-logic katmanina tasiniyor.
-- ============================================================
CREATE TABLE Submarines (
    SubmarineID    INT            IDENTITY(1,1) NOT NULL,
    SubmarineName  VARCHAR(100)   NOT NULL,
    SubType        VARCHAR(50)    NOT NULL
        CONSTRAINT CK_Submarines_SubType
        CHECK (SubType IN ('Luxury','Deep-Sea','Sport','Passenger','Yacht')),
    MaxDepthMeters INT            NOT NULL
        CONSTRAINT CK_Submarines_MaxDepth CHECK (MaxDepthMeters > 0),
    Capacity       INT            NOT NULL
        CONSTRAINT CK_Submarines_Capacity CHECK (Capacity > 0),
    MaxDayLimit    INT            NOT NULL DEFAULT 7
        CONSTRAINT CK_Submarines_MaxDayLimit CHECK (MaxDayLimit BETWEEN 1 AND 28),
    MaxPassengers  INT            NOT NULL
        CONSTRAINT CK_Submarines_MaxPassengers CHECK (MaxPassengers > 0),
    PricePerDay    DECIMAL(10,2)  NOT NULL DEFAULT 0.00
        CONSTRAINT CK_Submarines_Price CHECK (PricePerDay >= 0),
    Description    NVARCHAR(500)  NULL,
    IsActive       BIT            NOT NULL DEFAULT 1,
    CONSTRAINT PK_Submarines PRIMARY KEY (SubmarineID)
);
GO

-- ============================================================
-- 2. TABLO: Excursions (Etkinlikler ve Denizalti Iliskisi)
-- SubmarineID FK ile hangi etkinligin hangi denizaltiya
-- ozel oldugu belirlenir.
-- ============================================================
CREATE TABLE Excursions (
    ExcursionID      INT            IDENTITY(1,1) NOT NULL,
    SubmarineID      INT            NOT NULL,
    EventName        VARCHAR(100)   NOT NULL,
    EventDescription NVARCHAR(500)  NOT NULL,
    DurationHours    INT            NOT NULL DEFAULT 4
        CONSTRAINT CK_Excursions_Duration CHECK (DurationHours BETWEEN 1 AND 72),
    GPSLatitude      DECIMAL(9,6)   NULL,   -- Koordinat bilgisi (Harita entegrasyonu)
    GPSLongitude     DECIMAL(9,6)   NULL,
    PricePerPerson   DECIMAL(10,2)  NOT NULL DEFAULT 0.00,
    CONSTRAINT PK_Excursions   PRIMARY KEY (ExcursionID),
    CONSTRAINT FK_Excursions_Submarines
        FOREIGN KEY (SubmarineID) REFERENCES Submarines(SubmarineID)
        ON DELETE CASCADE
        ON UPDATE CASCADE
);
GO

-- ============================================================
-- 3. TABLO: Hotels (Su Alti Oteller)
-- IsVIP bayraği, The Muraka gibi tesisler icin
-- All-Inclusive zorunlulugunu tetikler.
-- ============================================================
CREATE TABLE Hotels (
    HotelID     INT           IDENTITY(1,1) NOT NULL,
    HotelName   VARCHAR(100)  NOT NULL,
    Location    VARCHAR(100)  NOT NULL,
    Country     VARCHAR(50)   NOT NULL,
    DepthMeters DECIMAL(5,2)  NOT NULL DEFAULT 0
        CONSTRAINT CK_Hotels_Depth CHECK (DepthMeters >= 0),
    IsVIP       BIT           NOT NULL DEFAULT 0,   -- 1 = All-Inclusive zorunlu
    IsIsolated  BIT           NOT NULL DEFAULT 1,   -- 1 = RO secilince UX uyarisi
    StarRating  TINYINT       NOT NULL DEFAULT 5
        CONSTRAINT CK_Hotels_Star CHECK (StarRating BETWEEN 1 AND 5),
    Description NVARCHAR(500) NULL,
    CONSTRAINT PK_Hotels PRIMARY KEY (HotelID)
);
GO

-- ============================================================
-- 4. TABLO: BoardTypes (Yemek / Konaklama Planlari)
-- ============================================================
CREATE TABLE BoardTypes (
    BoardTypeID  INT           IDENTITY(1,1) NOT NULL,
    BoardCode    VARCHAR(10)   NOT NULL UNIQUE,
    BoardName    NVARCHAR(50)  NOT NULL,
    BoardNameTR  NVARCHAR(50)  NOT NULL,
    DailyCost    DECIMAL(10,2) NOT NULL
        CONSTRAINT CK_BoardTypes_Cost CHECK (DailyCost >= 0),
    Description  NVARCHAR(255) NULL,
    CONSTRAINT PK_BoardTypes PRIMARY KEY (BoardTypeID)
);
GO

-- ============================================================
-- 5. TABLO: HotelRooms (Otel Odalari)
-- RoomType ile panoramik, coral view vb. ayirt edilir.
-- ============================================================
CREATE TABLE HotelRooms (
    RoomID      INT          IDENTITY(1,1) NOT NULL,
    HotelID     INT          NOT NULL,
    RoomNumber  VARCHAR(20)  NOT NULL,
    RoomType    VARCHAR(50)  NOT NULL DEFAULT 'Standard'
        CONSTRAINT CK_HotelRooms_Type
        CHECK (RoomType IN ('Standard','Deluxe','Suite','VIP Suite','Panoramic')),
    FloorLevel  SMALLINT     NOT NULL DEFAULT 1,
    IsOccupied  BIT          NOT NULL DEFAULT 0,  -- 0: Bos, 1: Dolu
    PricePerNight DECIMAL(10,2) NOT NULL DEFAULT 0.00
        CONSTRAINT CK_HotelRooms_Price CHECK (PricePerNight >= 0),
    CONSTRAINT PK_HotelRooms    PRIMARY KEY (RoomID),
    CONSTRAINT FK_HotelRooms_Hotels
        FOREIGN KEY (HotelID) REFERENCES Hotels(HotelID)
        ON DELETE CASCADE
        ON UPDATE CASCADE,
    CONSTRAINT UQ_HotelRooms UNIQUE (HotelID, RoomNumber)
);
GO

-- ============================================================
-- 6. TABLO: Customers (Musteri Bilgileri)
-- Ayri tablo ile 3NF saglanir; TCKN benzersiz indeks.
-- ============================================================
CREATE TABLE Customers (
    CustomerID    INT           IDENTITY(1,1) NOT NULL,
    Username      VARCHAR(50)   NOT NULL UNIQUE,
    Password      VARCHAR(256)  NOT NULL,
    TCKN          VARCHAR(11)   NOT NULL UNIQUE,
    FullName      NVARCHAR(100) NOT NULL,
    PhoneNumber   VARCHAR(20)   NOT NULL,
    Email         VARCHAR(150)  NULL,
    IsVIPMember   BIT           NOT NULL DEFAULT 0,
    CreatedAt     DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK_Customers PRIMARY KEY (CustomerID)
);
GO

-- ============================================================
-- 7. TABLO: Bookings (Ana Rezervasyon Tablosu)
-- Tum FK iliskileri burada birlesir.
-- ============================================================
CREATE TABLE Bookings (
    BookingID     INT           IDENTITY(1,1) NOT NULL,
    CustomerID    INT           NOT NULL,
    SubmarineID   INT           NOT NULL,
    ExcursionID   INT           NULL,   -- Opsiyonel etkinlik
    HotelID       INT           NULL,   -- Konaklama zorunlu degil
    RoomID        INT           NULL,
    BoardTypeID   INT           NULL,
    DepartureDate DATETIME      NOT NULL,
    ReturnDate    DATETIME      NOT NULL,
    PassengerCount INT          NOT NULL DEFAULT 1
        CONSTRAINT CK_Bookings_Passengers CHECK (PassengerCount >= 1),
    TotalCost     DECIMAL(12,2) NOT NULL DEFAULT 0.00
        CONSTRAINT CK_Bookings_Cost CHECK (TotalCost >= 0),
    BookingStatus VARCHAR(20)   NOT NULL DEFAULT 'Pending'
        CONSTRAINT CK_Bookings_Status
        CHECK (BookingStatus IN ('Pending','Confirmed','Cancelled','Completed')),
    CreatedAt     DATETIME      NOT NULL DEFAULT GETDATE(),
    Notes         NVARCHAR(500) NULL,
    CONSTRAINT PK_Bookings PRIMARY KEY (BookingID),
    CONSTRAINT FK_Bookings_Customers
        FOREIGN KEY (CustomerID)  REFERENCES Customers(CustomerID),
    CONSTRAINT FK_Bookings_Submarines
        FOREIGN KEY (SubmarineID) REFERENCES Submarines(SubmarineID),
    CONSTRAINT FK_Bookings_Excursions
        FOREIGN KEY (ExcursionID) REFERENCES Excursions(ExcursionID),
    CONSTRAINT FK_Bookings_Hotels
        FOREIGN KEY (HotelID)     REFERENCES Hotels(HotelID),
    CONSTRAINT FK_Bookings_Rooms
        FOREIGN KEY (RoomID)      REFERENCES HotelRooms(RoomID),
    CONSTRAINT FK_Bookings_BoardTypes
        FOREIGN KEY (BoardTypeID) REFERENCES BoardTypes(BoardTypeID),
    -- Isletme kurali: Donus tarihi gidisten once olamaz
    CONSTRAINT CK_Bookings_Dates
        CHECK (ReturnDate > DepartureDate)
);
GO

-- ============================================================
-- INDEKSLER (Performans)
-- ============================================================
CREATE NONCLUSTERED INDEX IX_Bookings_Dates
    ON Bookings (DepartureDate, ReturnDate);
GO
CREATE NONCLUSTERED INDEX IX_HotelRooms_Hotel
    ON HotelRooms (HotelID, IsOccupied);
GO
CREATE NONCLUSTERED INDEX IX_Excursions_Submarine
    ON Excursions (SubmarineID);
GO

-- ============================================================
-- TOHUM VERILERi (SEED DATA)
-- ============================================================

-- 1. Denizaltilar
INSERT INTO Submarines (SubmarineName, SubType, MaxDepthMeters, Capacity, MaxDayLimit, MaxPassengers, PricePerDay, Description)
VALUES
('Migaloo M5',          'Luxury',    250,  50, 28, 50, 125000.00,
 'Dünyanin en büyük özel dalgic süper yati. 165 metre uzunlugunda, 4 haftaya kadar su alti konaklaması.'),
('Triton 3300/3',       'Deep-Sea', 1000,   3,  5,  2,  45000.00,
 'Akrilik seffaf küre yapisiyla panoramik manzara. Pilot + 2 yolcu kapasiteli derin deniz kesif araci.'),
('DeepFlight Super Falcon 3S','Sport', 100, 3, 3, 2,  18000.00,
 'Deniz memelileriyle yan yana hareket için tasarlandi. Mercan resifi safarileri icin ideal.'),
('Cruise Sub 7',        'Passenger',1700, 10,  7, 10,  32000.00,
 'Döner koltuklari ile panoramik turlar. Ticari su alti turizminin en cok satan modeli.'),
('Nautilus',            'Yacht',    150,  10, 10, 10,  55000.00,
 '50 m2 yemek ve dinlenme salonu ile VIP organizasyonlar icin tasarlanmis lüks su alti yati.');
GO

-- 2. Etkinlikler (Her denizaltiya özel)
-- SubmarineID: 1=Migaloo, 2=Triton, 3=DeepFlight, 4=CruiseSub7, 5=Nautilus
INSERT INTO Excursions (SubmarineID, EventName, EventDescription, DurationHours, GPSLatitude, GPSLongitude, PricePerPerson)
VALUES
-- Migaloo M5 Etkinlikleri
(1, 'Mariana Çukuru VIP Turu',
   'Dünyanin en derin noktasina yapilan özel VIP kesifte nihai okyanus deneyimi.',
   48, 11.3733, 142.5917, 25000.00),
(1, 'Kuzey Kutbu Alti Kamp',
   'Arktik su alti kampinda ekzotik deniz canlilariyla bulus, 28 günlük mega sefer.',
   336, 81.1234, -10.5678, 80000.00),

-- Triton 3300/3 Etkinlikleri
(2, 'Biolüminesans Gece Dalisi',
   'Dinoflagellat organizmalarinin olusturduğu fosforlu mavi isik gösterisi. Yalnizca geceleri.',
   6, 18.4655, -66.1057, 8500.00),
(2, 'Kittiwake Batik Dalisi',
   'Cayman Adalari açiklarindaki USS Kittiwake batigi. Yapay resife dönüsmüs tarihi enkaz.',
   8, 19.3372, -81.3824, 6200.00),

-- DeepFlight Super Falcon 3S Etkinlikleri
(3, 'Mercan Resifi Safari',
   'Sigh su mercan resiflerinde deniz memelileriyle yan yana yüzme deneyimi.',
   4, 25.1234, -77.5678, 3500.00),
(3, 'Yunus Sürüsü Takibi',
   'Açik denizde özgür yasayan yunus sürülerini kendi habitatlarinda takip edin.',
   3, 24.9876, -78.1234, 2800.00),

-- Cruise Sub 7 Etkinlikleri
(4, 'Panoramik Okyanus Turu',
   'Döner koltuklar sayesinde 360° görüs acisiyla derin okyanus yasamini izleyin.',
   6, 14.5678, -90.1234, 4500.00),
(4, 'Gece Köpekbaligi Dalisi',
   'Aydinlatilmis panoramik kubbeyle okyanus gece yasaminini yakin mesafeden izleyin.',
   5, 13.9876, -89.5678, 5200.00),

-- Nautilus Etkinlikleri
(5, 'Su Alti Gurme Aksami',
   '50 m2 salon eşliginde michelin yildizli seflerin hazirladigi su alti yemek organizasyonu.',
   4, 23.4567, 58.9012, 9500.00),
(5, 'Özel Su Alti Parti',
   'Genis katilimli kurumsal etkinlikler veya özel kutlamalar icin tam donanimli su alti mekani.',
   6, 23.1234, 58.5678, 15000.00);
GO

-- 3. Oteller
INSERT INTO Hotels (HotelName, Location, Country, DepthMeters, IsVIP, IsIsolated, StarRating, Description)
VALUES
('The Muraka',
 'Conrad Rangali Island, Maldivler', 'Maldives',
 5.00, 1, 1, 5,
 'Dünyanin ilk su alti villasi. Yüzeyin 5 m altinda tam seffaf akrilik tünel. AI plani zorunludur.'),
('Atlantis The Palm Underwater Suite',
 'The Palm, Dubai', 'UAE',
 0.00, 1, 0, 5,
 '65,000 deniz canlisina ev sahipligi yapan Ambassador Laguü''ne bakan tabandan tavana pencereli süitler.'),
('The Manta Resort',
 'Pemba Adasi, Zanzibar', 'Tanzania',
 4.00, 0, 1, 5,
 'Kiyidan 250 m açikta demirli yüzen yapi. Alt kati yüzeyin 4 m altindadir. Ekolojik konaklama.');
GO

-- 4. Yemek Planlari
INSERT INTO BoardTypes (BoardCode, BoardName, BoardNameTR, DailyCost, Description)
VALUES
('RO', 'Room Only',     'Sadece Oda',    0.00,
 'Sadece konaklama. Tüm yemekler ekstra ücrete tabidir. Izole otellerde uyari tetiklenir.'),
('HB', 'Half Board',    'Yarım Pansiyon', 180.00,
 'Kahvalti + aksam yemegi dahil. Gündüzleri aktif denizalti turlarıyla uyumlu.'),
('FB', 'Full Board',    'Tam Pansiyon',   320.00,
 'Kahvalti + ögle yemegi + aksam yemegi dahil. Gün boyu tesiste kalan misafirler icin ideal.'),
('AI', 'All-Inclusive', 'Her Sey Dahil',  550.00,
 'Tüm ögunler + sinirirsiz icecek + premium hizmetler. The Muraka icin zorunludur.');
GO

-- 5. Otel Odalari
-- The Muraka (HotelID=1)
INSERT INTO HotelRooms (HotelID, RoomNumber, RoomType, FloorLevel, IsOccupied, PricePerNight)
VALUES
(1, 'MURAKA-001', 'VIP Suite',    -1, 0, 50000.00),
(1, 'MURAKA-002', 'VIP Suite',    -1, 1, 50000.00),
(1, 'MURAKA-003', 'Panoramic',    -1, 0, 35000.00),
(1, 'MURAKA-004', 'Panoramic',    -1, 0, 35000.00);

-- Atlantis The Palm (HotelID=2)
INSERT INTO HotelRooms (HotelID, RoomNumber, RoomType, FloorLevel, IsOccupied, PricePerNight)
VALUES
(2, 'ATLNT-101', 'Suite',       1, 0, 15000.00),
(2, 'ATLNT-102', 'Suite',       1, 1, 15000.00),
(2, 'ATLNT-103', 'Deluxe',      1, 0,  8500.00),
(2, 'ATLNT-104', 'Deluxe',      1, 0,  8500.00),
(2, 'ATLNT-201', 'Standard',    2, 1,  4500.00),
(2, 'ATLNT-202', 'Standard',    2, 0,  4500.00);

-- The Manta Resort (HotelID=3)
INSERT INTO HotelRooms (HotelID, RoomNumber, RoomType, FloorLevel, IsOccupied, PricePerNight)
VALUES
(3, 'MANTA-UW1', 'Panoramic',  -1, 0, 12000.00),
(3, 'MANTA-UW2', 'Panoramic',  -1, 1, 12000.00),
(3, 'MANTA-S01', 'Suite',       1, 0,  6000.00),
(3, 'MANTA-S02', 'Standard',    1, 0,  3500.00);
GO

PRINT 'OceangateDB basariyla olusturuldu ve seed data eklendi.';
GO
