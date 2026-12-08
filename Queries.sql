
USE ParkingSystemDB;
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
