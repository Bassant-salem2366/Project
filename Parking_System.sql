USE Parking_System;
GO

-- 1. MANAGER ZONES & MANAGED SESSIONS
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

-- 2. SECURITY SHIFTS & GUARD ASSIGNMENTS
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

-- 3. IT MAINTENANCE SCHEDULE / ASSIGNMENTS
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

-- 4. DEVICE MONITORING (SPOTS & VEHICLES)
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

-- 5. STATISTICAL & MANAGERIAL REPORTS
SELECT 
    Device_Kind,
    COUNT(*) AS Total_Devices
FROM DEVICE
GROUP BY Device_Kind
ORDER BY Total_Devices DESC;

--Count of maintained devices per IT support member
SELECT 
    it.IT_Name,
    it.IT_special,
    COUNT(mt.DeviceID) AS Devices_Maintained
FROM IT_SUPPORT it
LEFT JOIN MAINTENANCE mt ON it.IT_ID = mt.IT_ID
GROUP BY it.IT_ID, it.IT_Name, it.IT_special
ORDER BY Devices_Maintained DESC;

--Total and average session duration & rate by vehicle type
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

--Count of security guards per day
SELECT 
    [Day],
    COUNT(*) AS Guards_Scheduled
FROM SECURITY
GROUP BY [Day]
ORDER BY Guards_Scheduled DESC;
GO