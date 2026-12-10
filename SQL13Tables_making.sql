
USE Parking_System;
GO
-- 0. DRIVER
CREATE TABLE DRIVER (
    Driver_ID INT PRIMARY KEY,
    Driver_Name VARCHAR(100) NOT NULL
);
GO

-- 1. DRIVER_PHONE

CREATE TABLE DRIVER_PHONE (
    Driver_ID INT,
    Phone_Num VARCHAR(20),

    PRIMARY KEY (Driver_ID, Phone_Num),

    FOREIGN KEY (Driver_ID)
        REFERENCES DRIVER(Driver_ID)
);
GO

-- 2. PARKING_SPOT

CREATE TABLE PARKING_SPOT (
    Spot_Num INT PRIMARY KEY,
    Status VARCHAR(30),
    Spot_Location VARCHAR(100)
);
GO

-- 3. VEHICLE

CREATE TABLE VEHICLE (
    NUM INT,
    [Char] VARCHAR(10),
    [Type] VARCHAR(50),
    color VARCHAR(30),
    modle VARCHAR(50),
    Driver_ID INT NOT NULL,
    Spot_Num INT,

    PRIMARY KEY (NUM, [Char]),

    FOREIGN KEY (Driver_ID)
        REFERENCES DRIVER(Driver_ID),

    FOREIGN KEY (Spot_Num)
        REFERENCES PARKING_SPOT(Spot_Num)
);
GO

-- 4. PARKING_SESSION

CREATE TABLE PARKING_SESSION (
    SessionID INT PRIMARY KEY,
    Check_in DATETIME2,
    Check_out DATETIME2,
    Duration DECIMAL(8,2),
    rate DECIMAL(10,2),
    NUM INT NOT NULL,
    [Char] VARCHAR(10) NOT NULL,

    FOREIGN KEY (NUM, [Char])
        REFERENCES VEHICLE(NUM, [Char])
);
GO

-- 5. SECURITY

CREATE TABLE SECURITY (
    Security_ID INT PRIMARY KEY,
    Security_Name VARCHAR(100),
    Security_sec VARCHAR(50),
    [Time] TIME,
    [Day] VARCHAR(20)
);
GO

-- 6. IT_SUPPORT

CREATE TABLE IT_SUPPORT (
    IT_ID INT PRIMARY KEY,
    IT_Name VARCHAR(100),
    IT_special VARCHAR(100)
);
GO

-- 7. MANAGER

CREATE TABLE MANAGER (
    ManagerID INT PRIMARY KEY,
    Manager_Name VARCHAR(100),
    MangZone VARCHAR(50)
);
GO

-- 8. DEVICE

CREATE TABLE DEVICE (
    DeviceID INT PRIMARY KEY,
    Device_Kind VARCHAR(50),
    Device_Spot VARCHAR(100)
);
GO

-- 9. MAINTENANCE

CREATE TABLE MAINTENANCE (
    IT_ID INT,
    DeviceID INT,

    PRIMARY KEY (IT_ID, DeviceID),

    FOREIGN KEY (IT_ID)
        REFERENCES IT_SUPPORT(IT_ID),

    FOREIGN KEY (DeviceID)
        REFERENCES DEVICE(DeviceID)
);
GO

-- 10. MANAGE

CREATE TABLE MANAGE (
    ManagerID INT,
    IT_ID INT,
    SessionID INT,

    PRIMARY KEY (ManagerID, IT_ID, SessionID),

    FOREIGN KEY (ManagerID)
        REFERENCES MANAGER(ManagerID),

    FOREIGN KEY (IT_ID)
        REFERENCES IT_SUPPORT(IT_ID),

    FOREIGN KEY (SessionID)
        REFERENCES PARKING_SESSION(SessionID)
);
GO

-- 11. GUARD

CREATE TABLE GUARD (
    Security_ID INT,
    NUM INT,
    [Char] VARCHAR(10),
    DeviceID INT,

    PRIMARY KEY (Security_ID, NUM, [Char], DeviceID),

    FOREIGN KEY (Security_ID)
        REFERENCES SECURITY(Security_ID),

    FOREIGN KEY (NUM, [Char])
        REFERENCES VEHICLE(NUM, [Char]),

    FOREIGN KEY (DeviceID)
        REFERENCES DEVICE(DeviceID)
);
GO

-- 12. MONITORED_BY

CREATE TABLE MONITORED_BY (
    NUM INT,
    [Char] VARCHAR(10),
    Spot_Num INT,
    DeviceID INT,

    PRIMARY KEY (NUM, [Char], Spot_Num, DeviceID),

    FOREIGN KEY (NUM, [Char])
        REFERENCES VEHICLE(NUM, [Char]),

    FOREIGN KEY (Spot_Num)
        REFERENCES PARKING_SPOT(Spot_Num),

    FOREIGN KEY (DeviceID)
        REFERENCES DEVICE(DeviceID)
);
GO
