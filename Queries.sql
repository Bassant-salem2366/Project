
USE Parking_System;
GO

INSERT INTO Users (Username, PasswordHash, FullName, Role)
VALUES (@Username, @PasswordHash, @FullName, @Role);

SELECT UserID, Username, FullName, Role
FROM Users
WHERE Username = @Username AND PasswordHash = @PasswordHash;

UPDATE Users
SET PasswordHash = @NewPasswordHash
WHERE UserID = @UserID AND PasswordHash = @CurrentPasswordHash;

INSERT INTO Users (Username, PasswordHash, FullName, Role)
VALUES (@NewAdminUsername, @NewAdminPasswordHash, @NewAdminFullName, 'Admin');

SELECT UserID, Username, FullName, Role, CreatedAt
FROM Users
ORDER BY CreatedAt DESC;

SELECT d.Driver_ID,
       d.Driver_Name,
       STRING_AGG(dp.Phone_Num, ', ') AS PhoneNumbers
FROM DRIVER d
LEFT JOIN DRIVER_PHONE dp ON d.Driver_ID = dp.Driver_ID
GROUP BY d.Driver_ID, d.Driver_Name
ORDER BY d.Driver_Name;

SELECT d.Driver_ID, d.Driver_Name, dp.Phone_Num
FROM DRIVER d
LEFT JOIN DRIVER_PHONE dp ON d.Driver_ID = dp.Driver_ID
WHERE d.Driver_Name LIKE '%' + @SearchName + '%';

INSERT INTO DRIVER (Driver_ID, Driver_Name)
VALUES (@Driver_ID, @Driver_Name);



INSERT INTO DRIVER_PHONE (Driver_ID, Phone_Num)
VALUES (@Driver_ID, @Phone_Num);

UPDATE DRIVER
SET Driver_Name = @Driver_Name
WHERE Driver_ID = @Driver_ID;

SELECT CONCAT(v.NUM, ' ', v.Char) AS PlateNumber,
       v.Type,
       v.color,
       v.modle AS Model,
       d.Driver_Name AS OwnerName,
       ps.Spot_Num,
       ps.Spot_Location
FROM VEHICLE v
INNER JOIN DRIVER d ON v.Driver_ID = d.Driver_ID
LEFT JOIN PARKING_SPOT ps ON v.Spot_Num = ps.Spot_Num
ORDER BY d.Driver_Name;

INSERT INTO VEHICLE (NUM, Char, Type, color, modle, Driver_ID, Spot_Num)
VALUES (@NUM, @Char, @Type, @color, @modle, @Driver_ID, NULL);

SELECT CONCAT(v.NUM, ' ', v.Char) AS PlateNumber,
       v.Type,
       v.color,
       v.modle AS Model,
       d.Driver_Name AS OwnerName,
       v.Spot_Num
FROM VEHICLE v
INNER JOIN DRIVER d ON v.Driver_ID = d.Driver_ID
WHERE CAST(v.NUM AS VARCHAR) LIKE '%' + @Query + '%'
   OR v.Char LIKE '%' + @Query + '%'
   OR d.Driver_Name LIKE '%' + @Query + '%';

SELECT Spot_Num, Spot_Location, Status
FROM PARKING_SPOT
ORDER BY Spot_Location, Spot_Num;

SELECT Spot_Num, Spot_Location
FROM PARKING_SPOT
WHERE Status = 'Available'
ORDER BY Spot_Location, Spot_Num;

UPDATE PARKING_SPOT
SET Status = @Status
WHERE Spot_Num = @Spot_Num;

SELECT s.SessionID,
       CONCAT(v.NUM, ' ', v.Char) AS PlateNumber,
       d.Driver_Name,
       v.Spot_Num,
       ps.Spot_Location,
       s.Check_in,
       s.rate AS HourlyRate
FROM PARKING_SESSION s
INNER JOIN VEHICLE v ON s.NUM = v.NUM AND s.Char = v.Char
INNER JOIN DRIVER d ON v.Driver_ID = d.Driver_ID
LEFT JOIN PARKING_SPOT ps ON v.Spot_Num = ps.Spot_Num
WHERE s.Check_out IS NULL
ORDER BY s.Check_in DESC;

INSERT INTO PARKING_SESSION (SessionID, Check_in, Check_out, Duration, rate, NUM, Char)
VALUES (@SessionID, GETDATE(), NULL, NULL, @rate, @NUM, @Char);

UPDATE VEHICLE
SET Spot_Num = @Spot_Num
WHERE NUM = @NUM AND Char = @Char;

UPDATE PARKING_SPOT
SET Status = 'Occupied'
WHERE Spot_Num = @Spot_Num;

UPDATE PARKING_SESSION
SET Check_out = GETDATE(),
    Duration  = CAST(DATEDIFF(MINUTE, Check_in, GETDATE()) / 60.0 AS DECIMAL(10, 2))
WHERE SessionID = @SessionID AND Check_out IS NULL;

UPDATE PARKING_SPOT
SET Status = 'Available'
WHERE Spot_Num = (
    SELECT v.Spot_Num
    FROM PARKING_SESSION s
    INNER JOIN VEHICLE v ON s.NUM = v.NUM AND s.Char = v.Char
    WHERE s.SessionID = @SessionID
);

UPDATE VEHICLE
SET Spot_Num = NULL
WHERE NUM = (SELECT NUM FROM PARKING_SESSION WHERE SessionID = @SessionID)
  AND Char = (SELECT Char FROM PARKING_SESSION WHERE SessionID = @SessionID);

SELECT s.SessionID,
       CONCAT(v.NUM, ' ', v.Char) AS PlateNumber,
       d.Driver_Name,
       s.Check_in,
       s.Check_out,
       s.Duration AS HoursParked,
       s.rate AS HourlyRate,
       CAST(s.Duration * s.rate AS DECIMAL(10, 2)) AS TotalFee
FROM PARKING_SESSION s
INNER JOIN VEHICLE v ON s.NUM = v.NUM AND s.Char = v.Char
INNER JOIN DRIVER d ON v.Driver_ID = d.Driver_ID
WHERE s.Check_out IS NOT NULL
ORDER BY s.Check_out DESC;
GO
SELECT 
    m.ManagerID,
    m.Manager_Name,
    m.MangZone,
    mg.SessionID,
    it.IT_Name AS Support_Engineer
FROM MANAGER m
LEFT JOIN MANAGE mg ON m.ManagerID = mg.ManagerID
LEFT JOIN IT_SUPPORT it ON mg.IT_ID = it.IT_ID
ORDER BY m.MangZone, m.Manager_Name;

SELECT 
    s.Security_ID,
    s.Security_Name,
    s.Security_sec,
    s.[Day],
    s.[Time],
    g.NUM AS Plate_Num,
    g.[Char] AS Plate_Char,
    d.Device_Kind
FROM SECURITY s
LEFT JOIN GUARD g ON s.Security_ID = g.Security_ID
LEFT JOIN DEVICE d ON g.DeviceID = d.DeviceID
ORDER BY s.[Day], s.[Time], s.Security_Name;

SELECT 
    it.IT_ID,
    it.IT_Name,
    it.IT_special,
    d.DeviceID,
    d.Device_Kind,
    d.Device_Spot
FROM IT_SUPPORT it
JOIN MAINTENANCE mt ON it.IT_ID = mt.IT_ID
JOIN DEVICE d ON mt.DeviceID = d.DeviceID
ORDER BY it.IT_Name, d.DeviceID;

SELECT 
    mb.Spot_Num,
    ps.Spot_Location,
    ps.Status AS Spot_Status,
    mb.NUM AS Plate_Num,
    mb.[Char] AS Plate_Char,
    v.[Type] AS Vehicle_Type,
    d.DeviceID,
    d.Device_Kind
FROM MONITORED_BY mb
JOIN PARKING_SPOT ps ON mb.Spot_Num = ps.Spot_Num
JOIN VEHICLE v ON mb.NUM = v.NUM AND mb.[Char] = v.[Char]
JOIN DEVICE d ON mb.DeviceID = d.DeviceID
ORDER BY mb.Spot_Num, d.DeviceID;

SELECT 
    Device_Kind,
    COUNT(*) AS Total_Devices
FROM DEVICE
GROUP BY Device_Kind
ORDER BY Total_Devices DESC;

SELECT 
    it.IT_Name,
    it.IT_special,
    COUNT(mt.DeviceID) AS Devices_Maintained
FROM IT_SUPPORT it
LEFT JOIN MAINTENANCE mt ON it.IT_ID = mt.IT_ID
GROUP BY it.IT_ID, it.IT_Name, it.IT_special
ORDER BY Devices_Maintained DESC;

SELECT 
    v.[Type] AS Vehicle_Type,
    COUNT(ps.SessionID) AS Total_Sessions,
    SUM(ISNULL(ps.Duration, 0)) AS Total_Hours,
    AVG(ISNULL(ps.Duration, 0)) AS Avg_Hours,
    SUM(ps.rate) AS Total_Rate
FROM VEHICLE v
LEFT JOIN PARKING_SESSION ps ON v.NUM = ps.NUM AND v.[Char] = ps.[Char]
GROUP BY v.[Type]
ORDER BY Total_Sessions DESC;

SELECT 
    [Day],
    COUNT(*) AS Guards_Scheduled
FROM SECURITY
GROUP BY [Day]
ORDER BY Guards_Scheduled DESC;
GO

-- Final C# operations
-- Parameters are supplied by the application.

INSERT INTO MAINTENANCE (IT_ID, DeviceID)
VALUES (@employee, @device);

INSERT INTO MONITORED_BY (NUM, [Char], Spot_Num, DeviceID)
SELECT @number, @letters, Spot_Num, @device
FROM PARKING_SPOT
WHERE CONVERT(VARCHAR(15), Spot_Num) = @spot;

INSERT INTO MANAGE (ManagerID, IT_ID, SessionID)
VALUES (@mId, @itId, @sId);

DELETE FROM MANAGE
WHERE ManagerID = @mId
AND IT_ID = @itId
AND SessionID = @sId;

UPDATE SECURITY
SET Security_sec = @sec, [Day] = @day, [Time] = @time
WHERE Security_ID = @id;

SELECT Spot_Location,
       COUNT(*) AS TotalSpots,
       SUM(CASE WHEN Status = 'Available' THEN 1 ELSE 0 END) AS AvailableSpots,
       SUM(CASE WHEN Status = 'Occupied' THEN 1 ELSE 0 END) AS OccupiedSpots
FROM PARKING_SPOT
GROUP BY Spot_Location;
