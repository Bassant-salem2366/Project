import hashlib
import pyodbc
from flask import Flask, render_template, request, redirect, session
from db import get_connection

app = Flask(__name__)
app.secret_key = "parking-system-secret-key"

def hash_pw(pw):
    return hashlib.sha256(pw.encode()).hexdigest()

@app.route("/")
def home():
    return redirect("/sessions" if "user_id" in session else "/login")

@app.route("/login", methods=["GET", "POST"])
def login():
    if request.method == "POST":
        conn = get_connection()
        cursor = conn.cursor()
        cursor.execute(
            "SELECT UserID, FullName, Role FROM Users WHERE Username = ? AND PasswordHash = ?",
            (request.form["username"].strip(), hash_pw(request.form["password"])),
        )
        user = cursor.fetchone()
        conn.close()
        if user:
            session["user_id"] = user.UserID
            session["full_name"] = user.FullName
            session["role"] = user.Role
            return redirect("/sessions")
        return render_template("login.html", error="Invalid username or password.")
    return render_template("login.html")

@app.route("/signup", methods=["POST"])
def signup():
    conn = get_connection()
    cursor = conn.cursor()
    try:
        cursor.execute(
            "INSERT INTO Users (Username, PasswordHash, FullName, Role) VALUES (?, ?, ?, ?)",
            (
                request.form["username"].strip(),
                hash_pw(request.form["password"]),
                request.form["full_name"].strip(),
                request.form["role"],
            ),
        )
        conn.commit()
    except pyodbc.IntegrityError:
        conn.rollback()
        conn.close()
        return render_template("login.html", error="Username already exists. Please choose another.")
    conn.close()
    return render_template("login.html", error="Account created! Please log in.")

@app.route("/account")
def account():
    if "user_id" not in session:
        return redirect("/login")
    return render_template("account.html")

@app.route("/change-password", methods=["POST"])
def change_password():
    if "user_id" not in session:
        return redirect("/login")
    conn = get_connection()
    cursor = conn.cursor()
    cursor.execute(
        "UPDATE Users SET PasswordHash = ? WHERE UserID = ? AND PasswordHash = ?",
        (hash_pw(request.form["new_password"]), session["user_id"], hash_pw(request.form["current_password"])),
    )
    updated = cursor.rowcount
    conn.commit()
    conn.close()
    msg = "Password updated!" if updated else "Current password is incorrect."
    return render_template("account.html", msg=msg)

@app.route("/create-admin", methods=["POST"])
def create_admin():
    if session.get("role") != "Admin":
        return redirect("/login")
    conn = get_connection()
    cursor = conn.cursor()
    cursor.execute(
        "INSERT INTO Users (Username, PasswordHash, FullName, Role) VALUES (?, ?, ?, 'Admin')",
        (request.form["username"].strip(), hash_pw(request.form["password"]), request.form["full_name"].strip()),
    )
    conn.commit()
    conn.close()
    return render_template("account.html", msg="New Admin created!")

@app.route("/logout")
def logout():
    session.clear()
    return redirect("/login")

@app.route("/drivers", methods=["GET", "POST"])
def drivers():
    conn = get_connection()
    cursor = conn.cursor()

    if request.method == "POST":
        name = request.form["driver_name"].strip()
        phone = request.form["phone_num"].strip()
        if name and phone:
            cursor.execute("SELECT ISNULL(MAX(Driver_ID), 100) + 1 FROM DRIVER")
            new_id = cursor.fetchone()[0]
            cursor.execute("INSERT INTO DRIVER (Driver_ID, Driver_Name) VALUES (?, ?)", (new_id, name))
            cursor.execute("INSERT INTO DRIVER_PHONE (Driver_ID, Phone_Num) VALUES (?, ?)", (new_id, phone))
            conn.commit()
        conn.close()
        return redirect("/drivers")

    cursor.execute("""
        SELECT d.Driver_Name, STRING_AGG(dp.Phone_Num, ', ') AS PhoneNumbers
        FROM DRIVER d
        LEFT JOIN DRIVER_PHONE dp ON d.Driver_ID = dp.Driver_ID
        GROUP BY d.Driver_ID, d.Driver_Name
        ORDER BY d.Driver_Name
    """)
    rows = cursor.fetchall()
    conn.close()
    return render_template("drivers.html", drivers=rows)

@app.route("/vehicles", methods=["GET", "POST"])
def vehicles():
    conn = get_connection()
    cursor = conn.cursor()

    if request.method == "POST":
        cursor.execute(
            "INSERT INTO VEHICLE (NUM, Char, Type, color, modle, Driver_ID, Spot_Num) VALUES (?, ?, ?, ?, ?, ?, NULL)",
            (
                int(request.form["num"]),
                request.form["char"].strip().upper(),
                request.form["type"].strip(),
                request.form["color"].strip(),
                request.form["modle"].strip(),
                int(request.form["driver_id"]),
            ),
        )
        conn.commit()
        conn.close()
        return redirect("/vehicles")

    cursor.execute("SELECT Driver_ID, Driver_Name FROM DRIVER ORDER BY Driver_Name")
    drivers_list = cursor.fetchall()

    cursor.execute("""
        SELECT CONCAT(v.NUM, ' ', v.Char) AS PlateNumber,
               v.Type, v.color, v.modle, d.Driver_Name, v.Spot_Num
        FROM VEHICLE v
        INNER JOIN DRIVER d ON v.Driver_ID = d.Driver_ID
        ORDER BY d.Driver_Name
    """)
    vehicles_list = cursor.fetchall()
    conn.close()
    return render_template("vehicles.html", drivers=drivers_list, vehicles=vehicles_list)

@app.route("/sessions")
def sessions():
    conn = get_connection()
    cursor = conn.cursor()

    cursor.execute("""
        SELECT v.NUM, v.Char, d.Driver_Name
        FROM VEHICLE v
        INNER JOIN DRIVER d ON v.Driver_ID = d.Driver_ID
        WHERE v.Spot_Num IS NULL
        ORDER BY d.Driver_Name
    """)
    unparked = cursor.fetchall()

    cursor.execute("SELECT Spot_Num, Spot_Location FROM PARKING_SPOT WHERE Status = 'Available' ORDER BY Spot_Num")
    spots = cursor.fetchall()

    cursor.execute("""
        SELECT s.SessionID, CONCAT(v.NUM, ' ', v.Char) AS PlateNumber,
               d.Driver_Name, v.Spot_Num, ps.Spot_Location, s.Check_in, s.rate
        FROM PARKING_SESSION s
        INNER JOIN VEHICLE v ON s.NUM = v.NUM AND s.Char = v.Char
        INNER JOIN DRIVER d ON v.Driver_ID = d.Driver_ID
        LEFT JOIN PARKING_SPOT ps ON v.Spot_Num = ps.Spot_Num
        WHERE s.Check_out IS NULL
        ORDER BY s.Check_in DESC
    """)
    active = cursor.fetchall()

    cursor.execute("""
        SELECT CONCAT(v.NUM, ' ', v.Char) AS PlateNumber, d.Driver_Name,
               s.Check_in, s.Check_out, s.Duration,
               CAST(s.Duration * s.rate AS DECIMAL(10, 2)) AS TotalFee
        FROM PARKING_SESSION s
        INNER JOIN VEHICLE v ON s.NUM = v.NUM AND s.Char = v.Char
        INNER JOIN DRIVER d ON v.Driver_ID = d.Driver_ID
        WHERE s.Check_out IS NOT NULL
        ORDER BY s.Check_out DESC
    """)
    completed = cursor.fetchall()
    conn.close()
    return render_template("sessions.html", unparked=unparked, spots=spots, active=active, completed=completed)

@app.route("/checkin", methods=["POST"])
def checkin():
    num_str, char = request.form["plate"].split("|")
    num = int(num_str)
    spot_num = request.form["spot_num"]
    rate = float(request.form["rate"])

    conn = get_connection()
    cursor = conn.cursor()
    cursor.execute("SELECT ISNULL(MAX(SessionID), 1000) + 1 FROM PARKING_SESSION")
    new_id = cursor.fetchone()[0]
    cursor.execute(
        "INSERT INTO PARKING_SESSION (SessionID, Check_in, Check_out, Duration, rate, NUM, Char) VALUES (?, GETDATE(), NULL, NULL, ?, ?, ?)",
        (new_id, rate, num, char),
    )
    cursor.execute("UPDATE VEHICLE SET Spot_Num = ? WHERE NUM = ? AND Char = ?", (spot_num, num, char))
    cursor.execute("UPDATE PARKING_SPOT SET Status = 'Occupied' WHERE Spot_Num = ?", (spot_num,))
    conn.commit()
    conn.close()
    return redirect("/sessions")

@app.route("/checkout/<int:session_id>", methods=["POST"])
def checkout(session_id):
    conn = get_connection()
    cursor = conn.cursor()
    cursor.execute("""
        UPDATE PARKING_SESSION
        SET Check_out = GETDATE(),
            Duration = CAST(DATEDIFF(MINUTE, Check_in, GETDATE()) / 60.0 AS DECIMAL(10, 2))
        WHERE SessionID = ? AND Check_out IS NULL
    """, (session_id,))
    cursor.execute("""
        UPDATE PARKING_SPOT SET Status = 'Available'
        WHERE Spot_Num = (
            SELECT v.Spot_Num FROM PARKING_SESSION s
            INNER JOIN VEHICLE v ON s.NUM = v.NUM AND s.Char = v.Char
            WHERE s.SessionID = ?
        )
    """, (session_id,))
    cursor.execute("""
        UPDATE VEHICLE SET Spot_Num = NULL
        WHERE NUM = (SELECT NUM FROM PARKING_SESSION WHERE SessionID = ?)
          AND Char = (SELECT Char FROM PARKING_SESSION WHERE SessionID = ?)
    """, (session_id, session_id))
    conn.commit()
    conn.close()
    return redirect("/sessions")



@app.route("/manager", methods=["GET", "POST"])
def manager():

    if "user_id" not in session:
        return redirect("/login")

    if session.get("role") not in ["Admin", "Manager"]:
        return "Access denied", 403

    conn = get_connection()
    cursor = conn.cursor()

    if request.method == "POST":

        manager_id = request.form.get("manager_id", type=int)
        it_id = request.form.get("it_id", type=int)
        session_id = request.form.get("session_id", type=int)

        if None in (manager_id, it_id, session_id):
            conn.close()
            return "Invalid selection", 400

        try:
            cursor.execute("""
                INSERT INTO MANAGE (ManagerID, IT_ID, SessionID)
                VALUES (?, ?, ?)
            """, (manager_id, it_id, session_id))

            conn.commit()

        except pyodbc.IntegrityError:
            conn.rollback()
            conn.close()
            return "Assignment already exists or invalid selection", 400

        conn.close()

        return redirect("/manager")


    cursor.execute("""
        SELECT ManagerID, Manager_Name, MangZone
        FROM MANAGER
    """)
    managers = cursor.fetchall()

    cursor.execute("""
        SELECT IT_ID, IT_Name
        FROM IT_SUPPORT
    """)
    employees = cursor.fetchall()

    cursor.execute("""
        SELECT SessionID, NUM, Char, Check_in
        FROM PARKING_SESSION
    """)
    parking_sessions = cursor.fetchall()

    cursor.execute("""
        SELECT m.Manager_Name,
               it.IT_Name,
               ps.NUM,
               ps.Char,
               ps.Check_in
        FROM MANAGE mg
        INNER JOIN MANAGER m
            ON mg.ManagerID = m.ManagerID
        INNER JOIN IT_SUPPORT it
            ON mg.IT_ID = it.IT_ID
        INNER JOIN PARKING_SESSION ps
            ON mg.SessionID = ps.SessionID
    """)
    assignments = cursor.fetchall()

    conn.close()

    return render_template(
        "manager.html",
        managers=managers,
        employees=employees,
        parking_sessions=parking_sessions,
        assignments=assignments
    )

@app.route("/security", methods=["GET", "POST"])
def security():

    if "user_id" not in session:
        return redirect("/login")

    if session.get("role") not in ["Admin", "Manager", "Security"]:
        return "Access denied", 403

    if request.method == "POST":
        if session.get("role") not in ["Admin", "Manager"]:
            return "Access denied", 403

    conn = get_connection()
    cursor = conn.cursor()

    if request.method == "POST":

        cursor.execute("""
            UPDATE SECURITY
            SET Security_sec = ?, [Day] = ?, [Time] = ?
            WHERE Security_ID = ?
        """, (
            request.form["section"],
            request.form["day"],
            request.form["time"],
            request.form["security_id"]
        ))

        conn.commit()
        conn.close()
        return redirect("/security")

    cursor.execute("SELECT * FROM SECURITY")
    officers = cursor.fetchall()

    cursor.execute("""
        SELECT s.Security_Name, g.NUM, g.[Char],
               d.Device_Kind
        FROM GUARD g
        INNER JOIN SECURITY s ON g.Security_ID = s.Security_ID
        INNER JOIN DEVICE d ON g.DeviceID = d.DeviceID
    """)

    assignments = cursor.fetchall()

    conn.close()

    return render_template("security.html",
                           officers=officers,
                           assignments=assignments)

if __name__ == "__main__":
    app.run(debug=True)
