USE Parking_System;
GO

-- 1. Staff & Device Tables (Safe creation if missing)
IF OBJECT_ID('SECURITY', 'U') IS NULL
CREATE TABLE SECURITY (
    Security_ID   INT PRIMARY KEY,
    Security_Name VARCHAR(100) NOT NULL,
    Security_sec  VARCHAR(50),
    [Time]        TIME,
    [Day]         VARCHAR(20)
);
GO

IF OBJECT_ID('IT_SUPPORT', 'U') IS NULL
CREATE TABLE IT_SUPPORT (
    IT_ID      INT PRIMARY KEY,
    IT_Name    VARCHAR(100) NOT NULL,
    IT_special VARCHAR(100)
);
GO

IF OBJECT_ID('MANAGER', 'U') IS NULL
CREATE TABLE MANAGER (
    ManagerID    INT PRIMARY KEY,
    Manager_Name VARCHAR(100) NOT NULL,
    MangZone     VARCHAR(50)
);
GO

IF OBJECT_ID('DEVICE', 'U') IS NULL
CREATE TABLE DEVICE (
    DeviceID    INT PRIMARY KEY,
    Device_Kind VARCHAR(50) NOT NULL,
    Device_Spot VARCHAR(100)
);
GO

IF OBJECT_ID('MAINTENANCE', 'U') IS NULL
CREATE TABLE MAINTENANCE (
    IT_ID    INT NOT NULL,
    DeviceID INT NOT NULL,
    PRIMARY KEY (IT_ID, DeviceID),
    FOREIGN KEY (IT_ID) REFERENCES IT_SUPPORT(IT_ID) ON DELETE CASCADE,
    FOREIGN KEY (DeviceID) REFERENCES DEVICE(DeviceID) ON DELETE CASCADE
);
GO

IF OBJECT_ID('MANAGE', 'U') IS NULL
CREATE TABLE MANAGE (
    ManagerID INT NOT NULL,
    IT_ID     INT NOT NULL,
    SessionID INT NOT NULL,
    PRIMARY KEY (ManagerID, IT_ID, SessionID),
    FOREIGN KEY (ManagerID) REFERENCES MANAGER(ManagerID) ON DELETE CASCADE,
    FOREIGN KEY (IT_ID) REFERENCES IT_SUPPORT(IT_ID) ON DELETE CASCADE,
    FOREIGN KEY (SessionID) REFERENCES PARKING_SESSION(SessionID) ON DELETE CASCADE
);
GO

IF OBJECT_ID('GUARD', 'U') IS NULL
CREATE TABLE GUARD (
    Security_ID INT NOT NULL,
    NUM         INT NOT NULL,
    [Char]      VARCHAR(10) NOT NULL,
    DeviceID    INT NOT NULL,
    PRIMARY KEY (Security_ID, NUM, [Char], DeviceID),
    FOREIGN KEY (Security_ID) REFERENCES SECURITY(Security_ID) ON DELETE CASCADE,
    FOREIGN KEY (NUM, [Char]) REFERENCES VEHICLE(NUM, [Char]) ON DELETE CASCADE,
    FOREIGN KEY (DeviceID) REFERENCES DEVICE(DeviceID) ON DELETE CASCADE
);
GO

IF OBJECT_ID('MONITORED_BY', 'U') IS NULL
CREATE TABLE MONITORED_BY (
    NUM      INT NOT NULL,
    [Char]   VARCHAR(10) NOT NULL,
    Spot_Num VARCHAR(15) NOT NULL,
    DeviceID INT NOT NULL,
    PRIMARY KEY (NUM, [Char], Spot_Num, DeviceID),
    FOREIGN KEY (NUM, [Char]) REFERENCES VEHICLE(NUM, [Char]) ON DELETE CASCADE,
    FOREIGN KEY (Spot_Num) REFERENCES PARKING_SPOT(Spot_Num),
    FOREIGN KEY (DeviceID) REFERENCES DEVICE(DeviceID) ON DELETE CASCADE
);
GO

-- 2. Seed Data (aligned with bassant_schema_and_seed.sql IDs)
IF NOT EXISTS (SELECT 1 FROM MANAGER WHERE ManagerID = 1)
INSERT INTO MANAGER (ManagerID, Manager_Name, MangZone) VALUES
(1, 'Tamer Mansour', 'Zone A'),
(2, 'Dina Samir',    'Zone B'),
(3, 'Hany Fawzy',    'Zone C'),
(4, 'Rania Kamal',   'Main Gate'),
(5, 'Sherif Nabil',  'Basement');
GO

IF NOT EXISTS (SELECT 1 FROM SECURITY WHERE Security_ID = 1)
INSERT INTO SECURITY (Security_ID, Security_Name, Security_sec, [Time], [Day]) VALUES
(1, 'Mahmoud Ali',    'Gate A',        '08:00:00', 'Wednesday'),
(2, 'Ibrahim Hassan', 'Zone B',        '16:00:00', 'Wednesday'),
(3, 'Ahmed Reda',     'Zone C',        '00:00:00', 'Thursday'),
(4, 'Mostafa Ezz',    'Main Entrance', '08:00:00', 'Thursday'),
(5, 'Khaled Yasser',  'Basement',      '16:00:00', 'Friday');
GO

IF NOT EXISTS (SELECT 1 FROM IT_SUPPORT WHERE IT_ID = 1)
INSERT INTO IT_SUPPORT (IT_ID, IT_Name, IT_special) VALUES
(1, 'Mona Ibrahim',  'Cameras & Sensors'),
(2, 'Karim Adel',    'Gate Barriers'),
(3, 'Laila Mahmoud', 'Network & Servers'),
(4, 'Ziad Hossam',   'Payment Kiosks'),
(5, 'Nadia Fathy',   'Access Control');
GO

IF NOT EXISTS (SELECT 1 FROM DEVICE WHERE DeviceID = 10)
INSERT INTO DEVICE (DeviceID, Device_Kind, Device_Spot) VALUES
(10, 'ANPR Camera',   'Zone A - Ground'),
(11, 'Entry Barrier', 'Zone A - Ground'),
(12, 'Motion Sensor', 'Zone B - Level 1'),
(13, 'ANPR Camera',   'Zone B - Level 1'),
(14, 'Exit Barrier',  'Zone C - Level 2'),
(15, 'CCTV Camera',   'Zone C - Level 2');
GO

IF NOT EXISTS (SELECT 1 FROM MAINTENANCE)
INSERT INTO MAINTENANCE (IT_ID, DeviceID) VALUES
(1, 10), (2, 11), (1, 12), (1, 13), (2, 14), (3, 15);
GO

IF NOT EXISTS (SELECT 1 FROM MANAGE)
INSERT INTO MANAGE (ManagerID, IT_ID, SessionID) VALUES
(1, 1, 1001),
(1, 2, 1002),
(2, 1, 1003),
(3, 2, 1004),
(5, 3, 1005);
GO

IF NOT EXISTS (SELECT 1 FROM GUARD)
INSERT INTO GUARD (Security_ID, NUM, [Char], DeviceID) VALUES
(1, 1234, 'ABC', 10),
(1, 1234, 'ABC', 11),
(2, 5678, 'DEF', 12),
(2, 9012, 'GHI', 13),
(3, 7890, 'MNO', 14),
(5, 7890, 'MNO', 15);
GO

IF NOT EXISTS (SELECT 1 FROM MONITORED_BY)
INSERT INTO MONITORED_BY (NUM, [Char], Spot_Num, DeviceID) VALUES
(1234, 'ABC', 'A-01', 10),
(1234, 'ABC', 'A-01', 11),
(5678, 'DEF', 'A-02', 12),
(9012, 'GHI', 'A-04', 13),
(7890, 'MNO', 'A-10', 14),
(7890, 'MNO', 'A-10', 15);
GO