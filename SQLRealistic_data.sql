USE Parking_System;
GO

-- 1. MANAGER 
INSERT INTO MANAGER (ManagerID, Manager_Name, MangZone) VALUES
(1, 'Tamer Mansour', 'Zone A'),
(2, 'Dina Samir', 'Zone B'),
(3, 'Hany Fawzy', 'Zone C'),
(4, 'Rania Kamal', 'Main Gate'),
(5, 'Sherif Nabil', 'Basement');

-- 2. SECURITY
INSERT INTO SECURITY (Security_ID, Security_Name, Security_sec, [Time], [Day]) VALUES
(1, 'Mahmoud Ali', 'Gate A', '08:00:00', 'Wednesday'),
(2, 'Ibrahim Hassan', 'Zone B', '16:00:00', 'Wednesday'),
(3, 'Ahmed Reda', 'Zone C', '00:00:00', 'Thursday'),
(4, 'Mostafa Ezz', 'Main Entrance', '08:00:00', 'Thursday'),
(5, 'Khaled Yasser', 'Basement', '16:00:00', 'Friday');

-- 3. IT_SUPPORT 
INSERT INTO IT_SUPPORT (IT_ID, IT_Name, IT_special) VALUES
(1, 'Mona Ibrahim', 'Cameras & Sensors'),
(2, 'Karim Adel', 'Gate Barriers'),
(3, 'Laila Mahmoud', 'Network & Servers'),
(4, 'Ziad Hossam', 'Payment Kiosks'),
(5, 'Nadia Fathy', 'Access Control');

-- 4. DEVICE
INSERT INTO DEVICE (DeviceID, Device_Kind, Device_Spot) VALUES
(10, 'ANPR Camera', 'Zone A - Ground Floor'),
(11, 'Entry Barrier', 'Zone A - Ground Floor'),
(12, 'Motion Sensor', 'Zone B - Level 1'),
(13, 'ANPR Camera', 'Zone B - Level 1'),
(14, 'Exit Barrier', 'Zone C - Basement'),
(15, 'CCTV Camera', 'Zone C - Basement');

-- 5. MAINTENANCE
INSERT INTO MAINTENANCE (IT_ID, DeviceID) VALUES
(1, 10),
(2, 11),
(1, 12),
(1, 13),
(2, 14),
(3, 15);

-- 6. MANAGE
INSERT INTO MANAGE (ManagerID, IT_ID, SessionID) VALUES
(1, 1, 1),
(1, 2, 2),
(2, 1, 3),
(3, 2, 4),
(5, 3, 5);

-- 7. GUARD
INSERT INTO GUARD (Security_ID, NUM, [Char], DeviceID) VALUES
(1, 123, 'ABC', 10),
(1, 123, 'ABC', 11),
(2, 456, 'DEF', 12),
(2, 789, 'GHI', 13),
(3, 654, 'MNO', 14),
(5, 654, 'MNO', 15);

-- 8. MONITORED_BY
INSERT INTO MONITORED_BY (NUM, [Char], Spot_Num, DeviceID) VALUES
(123, 'ABC', 101, 10),
(123, 'ABC', 101, 11),
(456, 'DEF', 102, 12),
(789, 'GHI', 104, 13),
(654, 'MNO', 105, 14),
(654, 'MNO', 105, 15);
GO