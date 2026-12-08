
IF DB_ID('ParkingSystemDB') IS NULL
BEGIN
    CREATE DATABASE ParkingSystemDB;
END;
GO

USE ParkingSystemDB;
GO


IF OBJECT_ID('Users', 'U') IS NULL
CREATE TABLE Users (
    UserID       INT IDENTITY(1,1) PRIMARY KEY,
    Username     VARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    FullName     VARCHAR(100) NOT NULL,
    Role         VARCHAR(20)  NOT NULL CHECK (Role IN ('Admin', 'Manager', 'Security', 'IT_Support', 'Driver')),
    CreatedAt    DATETIME     NOT NULL DEFAULT GETDATE()
);

IF OBJECT_ID('DRIVER', 'U') IS NULL
CREATE TABLE DRIVER (
    Driver_ID   INT          PRIMARY KEY,
    Driver_Name VARCHAR(100) NOT NULL
);

IF OBJECT_ID('DRIVER_PHONE', 'U') IS NULL
CREATE TABLE DRIVER_PHONE (
    Driver_ID INT         NOT NULL,
    Phone_Num VARCHAR(20) NOT NULL,
    PRIMARY KEY (Driver_ID, Phone_Num),
    FOREIGN KEY (Driver_ID) REFERENCES DRIVER(Driver_ID)
        ON DELETE CASCADE ON UPDATE CASCADE
);

IF OBJECT_ID('PARKING_SPOT', 'U') IS NULL
CREATE TABLE PARKING_SPOT (
    Spot_Num      VARCHAR(15) PRIMARY KEY,
    Status        VARCHAR(20) NOT NULL CHECK (Status IN ('Available', 'Occupied', 'Reserved', 'Maintenance')),
    Spot_Location VARCHAR(50) NOT NULL
);

IF OBJECT_ID('VEHICLE', 'U') IS NULL
CREATE TABLE VEHICLE (
    NUM       INT         NOT NULL,
    Char      VARCHAR(10) NOT NULL,
    Type      VARCHAR(30) NOT NULL,
    color     VARCHAR(30) NOT NULL,
    modle     VARCHAR(50) NOT NULL, 
    Driver_ID INT         NOT NULL,
    Spot_Num  VARCHAR(15) NULL,
    PRIMARY KEY (NUM, Char),
    FOREIGN KEY (Driver_ID) REFERENCES DRIVER(Driver_ID)
        ON DELETE CASCADE ON UPDATE CASCADE,
    FOREIGN KEY (Spot_Num)  REFERENCES PARKING_SPOT(Spot_Num)
        ON DELETE SET NULL ON UPDATE CASCADE
);

IF OBJECT_ID('PARKING_SESSION', 'U') IS NULL
CREATE TABLE PARKING_SESSION (
    SessionID INT            PRIMARY KEY,
    Check_in  DATETIME       NOT NULL,
    Check_out DATETIME       NULL,
    Duration  DECIMAL(10, 2) NULL,
    rate      DECIMAL(10, 2) NOT NULL,
    NUM       INT            NOT NULL,
    Char      VARCHAR(10)    NOT NULL,
    FOREIGN KEY (NUM, Char) REFERENCES VEHICLE(NUM, Char)
        ON DELETE CASCADE ON UPDATE CASCADE
);
GO

INSERT INTO Users (Username, PasswordHash, FullName, Role) VALUES
('admin1',      '5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8', 'Bassant Salem',    'Admin'),
('mgr_ahmed',   '6cf615d5bcaac778352a8f1f3360d23f02f34ec182e259897fd6ce485d7870d4', 'Ahmed Mansour',    'Manager'),
('sec_karim',   '6cf615d5bcaac778352a8f1f3360d23f02f34ec182e259897fd6ce485d7870d4', 'Karim Adel',       'Security'),
('it_sara',     '6cf615d5bcaac778352a8f1f3360d23f02f34ec182e259897fd6ce485d7870d4', 'Sara Nabil',       'IT_Support'),
('drv_omar',    '6cf615d5bcaac778352a8f1f3360d23f02f34ec182e259897fd6ce485d7870d4', 'Omar Hassan',      'Driver'),
('drv_nadia',   '6cf615d5bcaac778352a8f1f3360d23f02f34ec182e259897fd6ce485d7870d4', 'Nadia Farouk',     'Driver'),
('drv_youssef', '6cf615d5bcaac778352a8f1f3360d23f02f34ec182e259897fd6ce485d7870d4', 'Youssef Tarek',    'Driver'),
('drv_mariam',  '6cf615d5bcaac778352a8f1f3360d23f02f34ec182e259897fd6ce485d7870d4', 'Mariam Khaled',    'Driver');


INSERT INTO DRIVER (Driver_ID, Driver_Name) VALUES
(101, 'Omar Hassan'),      (102, 'Nadia Farouk'),     (103, 'Youssef Tarek'),    (104, 'Mariam Khaled'),    (105, 'Ali Mostafa'),
(106, 'Salma Ibrahim'),    (107, 'Hossam El-Din'),    (108, 'Dina Mahmoud'),     (109, 'Kareem Sherif'),    (110, 'Laila Samir'),
(111, 'Tarek Abdelrahman'),(112, 'Nourhan Adel'),     (113, 'Mostafa Gamal'),    (114, 'Heba Magdy'),       (115, 'Seif El-Islam'),
(116, 'Rana Ashraf'),      (117, 'Ziad Waleed'),      (118, 'Farah Hesham'),     (119, 'Amr Reda'),         (120, 'Yasmin Essam'),
(121, 'Mohamed Atef'),     (122, 'Reem Osama'),       (123, 'Khaled Nassar'),    (124, 'Hana Ayman'),       (125, 'Sherif Soliman'),
(126, 'Malak Amr'),        (127, 'Adham Mohsen'),     (128, 'Jana Sameh'),       (129, 'Fady George'),      (130, 'Mennatullah Saeed'),
(131, 'Belal Hamdy'),      (132, 'Aya Alaa'),         (133, 'Eyad Ramy'),        (134, 'Logy Wael'),        (135, 'Mazen Ehab');


INSERT INTO DRIVER_PHONE (Driver_ID, Phone_Num) VALUES
(101, '01012345601'), (101, '01112345601'),
(102, '01012345602'), (103, '01012345603'), (104, '01012345604'), (105, '01012345605'),
(105, '01212345605'),
(106, '01012345606'), (107, '01012345607'), (108, '01012345608'), (109, '01012345609'), (110, '01012345610'),
(111, '01012345611'), (112, '01012345612'), (113, '01012345613'), (114, '01012345614'), (115, '01012345615'),
(116, '01012345616'), (117, '01012345617'), (118, '01012345618'), (119, '01012345619'), (120, '01012345620'),
(120, '01512345620'),
(121, '01012345621'), (122, '01012345622'), (123, '01012345623'), (124, '01012345624'), (125, '01012345625'),
(126, '01012345626'), (127, '01012345627'), (128, '01012345628'), (129, '01012345629'), (130, '01012345630'),
(131, '01012345631'), (132, '01012345632'), (133, '01012345633'), (134, '01012345634'), (135, '01012345635');

INSERT INTO PARKING_SPOT (Spot_Num, Status, Spot_Location) VALUES
('A-01', 'Occupied',    'Zone A - Ground'), ('A-02', 'Occupied',    'Zone A - Ground'),
('A-03', 'Available',   'Zone A - Ground'), ('A-04', 'Occupied',    'Zone A - Ground'),
('A-05', 'Available',   'Zone A - Ground'), ('A-06', 'Reserved',    'Zone A - Ground'),
('A-07', 'Occupied',    'Zone A - Ground'), ('A-08', 'Available',   'Zone A - Ground'),
('A-09', 'Maintenance', 'Zone A - Ground'), ('A-10', 'Occupied',    'Zone A - Ground'),
('B-01', 'Occupied',    'Zone B - Level 1'),('B-02', 'Available',   'Zone B - Level 1'),
('B-03', 'Occupied',    'Zone B - Level 1'),('B-04', 'Available',   'Zone B - Level 1'),
('B-05', 'Occupied',    'Zone B - Level 1'),('B-06', 'Available',   'Zone B - Level 1'),
('B-07', 'Reserved',    'Zone B - Level 1'),('B-08', 'Occupied',    'Zone B - Level 1'),
('B-09', 'Available',   'Zone B - Level 1'),('B-10', 'Occupied',    'Zone B - Level 1'),
('C-01', 'Occupied',    'Zone C - Level 2'),('C-02', 'Available',   'Zone C - Level 2'),
('C-03', 'Occupied',    'Zone C - Level 2'),('C-04', 'Available',   'Zone C - Level 2'),
('C-05', 'Maintenance', 'Zone C - Level 2'),('C-06', 'Occupied',    'Zone C - Level 2'),
('C-07', 'Available',   'Zone C - Level 2'),('C-08', 'Occupied',    'Zone C - Level 2'),
('C-09', 'Available',   'Zone C - Level 2'),('C-10', 'Occupied',    'Zone C - Level 2'),
('V-01', 'Occupied',    'VIP - Gate 1'),    ('V-02', 'Reserved',    'VIP - Gate 1'),
('V-03', 'Available',   'VIP - Gate 1'),    ('V-04', 'Occupied',    'VIP - Gate 1'),
('V-05', 'Available',   'VIP - Gate 1');

INSERT INTO VEHICLE (NUM, Char, Type, color, modle, Driver_ID, Spot_Num) VALUES
(1234, 'ABC', 'Sedan',     'Silver', 'Toyota Corolla',    101, 'A-01'),
(5678, 'DEF', 'SUV',       'Black',  'Kia Sportage',      102, 'A-02'),
(9012, 'GHI', 'Sedan',     'White',  'Hyundai Elantra',   103, 'A-04'),
(3456, 'JKL', 'Hatchback', 'Blue',   'Volkswagen Golf',   104, 'A-07'),
(7890, 'MNO', 'SUV',       'Grey',   'Hyundai Tucson',    105, 'A-10'),
(2345, 'PQR', 'Sedan',     'Red',    'Nissan Sunny',      106, 'B-01'),
(6789, 'STU', 'Sedan',     'Black',  'Mercedes C180',     107, 'B-03'),
(1122, 'VWX', 'SUV',       'White',  'MG ZS',             108, 'B-05'),
(3344, 'YZA', 'Hatchback', 'Silver', 'Suzuki Swift',      109, 'B-08'),
(5566, 'BCD', 'Sedan',     'Blue',   'Chevrolet Optra',   110, 'B-10'),
(7788, 'EFG', 'SUV',       'Green',  'Jeep Compass',      111, 'C-01'),
(9900, 'HIJ', 'Sedan',     'White',  'Renault Megane',    112, 'C-03'),
(1357, 'KLM', 'Motorcycle','Black',  'Honda CBR',         113, 'C-06'),
(2468, 'NOP', 'Sedan',     'Grey',   'Skoda Octavia',     114, 'C-08'),
(3691, 'QRS', 'SUV',       'Silver', 'Nissan Qashqai',    115, 'C-10'),
(4820, 'TUV', 'Sedan',     'Black',  'BMW 320i',          116, 'V-01'),
(5931, 'WXY', 'SUV',       'White',  'Volvo XC60',        117, 'V-04'),
(6042, 'ZAB', 'Hatchback', 'Red',    'Peugeot 208',       118, NULL),
(7153, 'CDE', 'Sedan',     'Blue',   'Kia Cerato',        119, NULL),
(8264, 'FGH', 'Pickup',    'White',  'Toyota Hilux',      120, NULL),
(9375, 'IJK', 'Sedan',     'Silver', 'Honda Civic',       121, NULL),
(1486, 'LMN', 'SUV',       'Black',  'Chery Tiggo 7',     122, NULL),
(2597, 'OPQ', 'Sedan',     'Grey',   'Mazda 3',           123, NULL),
(3608, 'RST', 'Hatchback', 'Yellow', 'Opel Corsa',        124, NULL),
(4719, 'UVW', 'Sedan',     'White',  'Mitsubishi Lancer', 125, NULL),
(5820, 'XYZ', 'SUV',       'Blue',   'Peugeot 3008',      126, NULL),
(6931, 'AAA', 'Sedan',     'Black',  'Audi A4',           127, NULL),
(7042, 'BBB', 'Motorcycle','Red',    'Yamaha R3',         128, NULL),
(8153, 'CCC', 'Sedan',     'Silver', 'Toyota Yaris',      129, NULL),
(9264, 'DDD', 'SUV',       'Grey',   'Ford Kuga',         130, NULL),
(1035, 'EEE', 'Sedan',     'White',  'Hyundai Accent',    131, NULL),
(2146, 'FFF', 'Hatchback', 'Blue',   'Renault Sandero',   132, NULL),
(3257, 'GGG', 'Sedan',     'Red',    'Fiat Tipo',         133, NULL),
(4368, 'HHH', 'SUV',       'Black',  'Subaru Forester',   134, NULL),
(5479, 'III', 'Sedan',     'Silver', 'MG 5',              135, NULL);

INSERT INTO PARKING_SESSION (SessionID, Check_in, Check_out, Duration, rate, NUM, Char) VALUES
(1001, '2025-12-01 08:00:00', '2025-12-01 11:30:00', 3.50, 20.00, 6042, 'ZAB'),
(1002, '2025-12-01 09:15:00', '2025-12-01 13:15:00', 4.00, 20.00, 7153, 'CDE'),
(1003, '2025-12-01 10:00:00', '2025-12-01 12:00:00', 2.00, 25.00, 8264, 'FGH'),
(1004, '2025-12-02 08:30:00', '2025-12-02 16:30:00', 8.00, 20.00, 9375, 'IJK'),
(1005, '2025-12-02 11:00:00', '2025-12-02 14:30:00', 3.50, 25.00, 1486, 'LMN'),
(1006, '2025-12-03 07:45:00', '2025-12-03 09:45:00', 2.00, 20.00, 2597, 'OPQ'),
(1007, '2025-12-03 12:00:00', '2025-12-03 17:00:00', 5.00, 20.00, 3608, 'RST'),
(1008, '2025-12-04 09:00:00', '2025-12-04 15:00:00', 6.00, 20.00, 4719, 'UVW'),
(1009, '2025-12-04 10:30:00', '2025-12-04 13:30:00', 3.00, 25.00, 5820, 'XYZ'),
(1010, '2025-12-05 14:00:00', '2025-12-05 18:30:00', 4.50, 35.00, 6931, 'AAA'),
(1011, '2025-12-05 15:00:00', '2025-12-05 17:00:00', 2.00, 15.00, 7042, 'BBB'),
(1012, '2025-12-06 08:00:00', '2025-12-06 10:30:00', 2.50, 20.00, 8153, 'CCC'),
(1013, '2025-12-06 11:00:00', '2025-12-06 16:00:00', 5.00, 25.00, 9264, 'DDD'),
(1014, '2025-12-07 09:00:00', '2025-12-07 12:00:00', 3.00, 20.00, 1035, 'EEE'),
(1015, '2025-12-07 13:00:00', '2025-12-07 19:00:00', 6.00, 20.00, 2146, 'FFF'),
(1016, '2025-12-08 08:15:00', '2025-12-08 11:15:00', 3.00, 20.00, 3257, 'GGG'),
(1017, '2025-12-08 09:30:00', '2025-12-08 14:30:00', 5.00, 25.00, 4368, 'HHH'),
(1018, '2025-12-08 10:00:00', '2025-12-08 13:00:00', 3.00, 20.00, 5479, 'III'),
(1019, '2025-12-09 08:00:00', NULL, NULL, 20.00, 1234, 'ABC'),
(1020, '2025-12-09 08:15:00', NULL, NULL, 25.00, 5678, 'DEF'),
(1021, '2025-12-09 08:30:00', NULL, NULL, 20.00, 9012, 'GHI'),
(1022, '2025-12-09 08:45:00', NULL, NULL, 20.00, 3456, 'JKL'),
(1023, '2025-12-09 09:00:00', NULL, NULL, 25.00, 7890, 'MNO'),
(1024, '2025-12-09 09:10:00', NULL, NULL, 20.00, 2345, 'PQR'),
(1025, '2025-12-09 09:20:00', NULL, NULL, 20.00, 6789, 'STU'),
(1026, '2025-12-09 09:30:00', NULL, NULL, 25.00, 1122, 'VWX'),
(1027, '2025-12-09 09:40:00', NULL, NULL, 20.00, 3344, 'YZA'),
(1028, '2025-12-09 09:50:00', NULL, NULL, 20.00, 5566, 'BCD'),
(1029, '2025-12-09 10:00:00', NULL, NULL, 25.00, 7788, 'EFG'),
(1030, '2025-12-09 10:10:00', NULL, NULL, 20.00, 9900, 'HIJ'),
(1031, '2025-12-09 10:20:00', NULL, NULL, 15.00, 1357, 'KLM'),
(1032, '2025-12-09 10:30:00', NULL, NULL, 20.00, 2468, 'NOP'),
(1033, '2025-12-09 10:40:00', NULL, NULL, 25.00, 3691, 'QRS'),
(1034, '2025-12-09 10:50:00', NULL, NULL, 40.00, 4820, 'TUV'),
(1035, '2025-12-09 11:00:00', NULL, NULL, 40.00, 5931, 'WXY');
GO
