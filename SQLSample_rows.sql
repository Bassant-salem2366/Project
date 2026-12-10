USE Parking_System;
GO

INSERT INTO DRIVER (Driver_ID, Driver_Name) VALUES
(1, 'Omar Hassan'),
(2, 'Salma Khaled'),
(3, 'Youssef Adel'),
(4, 'Nourhan Tarek'),
(5, 'Karim Mostafa');

INSERT INTO PARKING_SPOT (Spot_Num, Status, Spot_Location) VALUES
(101, 'Occupied', 'Zone A - Ground Floor'),
(102, 'Occupied', 'Zone A - Ground Floor'),
(103, 'Available', 'Zone B - Level 1'),
(104, 'Occupied', 'Zone B - Level 1'),
(105, 'Available', 'Zone C - Basement');

INSERT INTO VEHICLE (NUM, [Char], [Type], color, modle, Driver_ID, Spot_Num) VALUES
(123, 'ABC', 'Sedan', 'White', 'Corolla', 1, 101),
(456, 'DEF', 'SUV', 'Black', 'Sportage', 2, 102),
(789, 'GHI', 'Hatchback', 'Silver', 'i20', 3, 104),
(321, 'JKL', 'Sedan', 'Blue', 'Elantra', 4, NULL),
(654, 'MNO', 'SUV', 'Gray', 'Tucson', 5, NULL);

INSERT INTO PARKING_SESSION (SessionID, Check_in, Check_out, Duration, rate, NUM, [Char]) VALUES
(1, '2026-12-09 08:00:00', '2026-12-09 10:30:00', 2.50, 25.00, 123, 'ABC'),
(2, '2026-12-09 09:00:00', '2026-12-09 11:00:00', 2.00, 20.00, 456, 'DEF'),
(3, '2026-12-09 09:30:00', NULL, NULL, 15.00, 789, 'GHI'),
(4, '2026-12-08 14:00:00', '2026-12-08 17:00:00', 3.00, 30.00, 321, 'JKL'),
(5, '2026-12-08 16:00:00', '2026-12-08 18:00:00', 2.00, 20.00, 654, 'MNO');
GO