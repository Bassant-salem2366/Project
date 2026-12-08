import pyodbc

def get_connection():
    # Pick the newest SQL Server ODBC driver installed on your PC
    drivers = [d for d in pyodbc.drivers() if "SQL Server" in d]
    driver = drivers[-1] if drivers else "SQL Server"

    conn_str = (
        f"DRIVER={{{driver}}};"
        r"SERVER=(localdb)\MSSQLLocalDB;"
        "DATABASE=ParkingSystemDB;"
        "Trusted_Connection=yes;"
        "TrustServerCertificate=yes;"
    )
    return pyodbc.connect(conn_str)