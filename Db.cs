using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Stylio_Salon
{
    public class Db
    {
        private static string _connectionString;
        private static bool _schemaInitialized = false;
        private static readonly object _schemaLock = new object();

        public static string connectionString
        {
            get
            {
                if (!string.IsNullOrEmpty(_connectionString))
                {
                    EnsureDatabaseSchema();
                    return _connectionString;
                }

                EnsureDataDirectory();

                // 1. Direct MSSQLLocalDB with |DataDirectory|\Database1.mdf (Primary App_Data database)
                string appDataConn = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True;Connect Timeout=30";
                if (TestConnection(appDataConn))
                {
                    _connectionString = appDataConn;
                    EnsureDatabaseSchema();
                    return _connectionString;
                }

                // 1b. If Database1.mdf is already attached in MSSQLLocalDB under another logical name (e.g. from VS Server Explorer),
                // connect directly by Initial Catalog instead of AttachDbFilename to avoid auto-named attach collisions.
                string attachedConn = ResolveAttachedLocalDbConnection();
                if (!string.IsNullOrEmpty(attachedConn) && TestConnection(attachedConn))
                {
                    _connectionString = attachedConn;
                    EnsureDatabaseSchema();
                    return _connectionString;
                }

                // 2. Try connection string from Web.config if present
                if (ConfigurationManager.ConnectionStrings["StylioConnectionString"] != null)
                {
                    string webConfigConn = ConfigurationManager.ConnectionStrings["StylioConnectionString"].ConnectionString;
                    if (!string.IsNullOrEmpty(webConfigConn) && TestConnection(webConfigConn))
                    {
                        _connectionString = webConfigConn;
                        EnsureDatabaseSchema();
                        return _connectionString;
                    }
                }

                // 3. Fallback to ProjectModels stylio_salon_user
                string projectModelsConn = @"Data Source=(localdb)\ProjectModels;Initial Catalog=stylio_salon_user;Integrated Security=True";
                if (TestConnection(projectModelsConn))
                {
                    _connectionString = projectModelsConn;
                    EnsureDatabaseSchema();
                    return _connectionString;
                }

                _connectionString = appDataConn;
                EnsureDatabaseSchema();
                return _connectionString;
            }
            set
            {
                _connectionString = value;
            }
        }

        public static void EnsureDatabaseSchema()
        {
            if (_schemaInitialized) return;
            lock (_schemaLock)
            {
                if (_schemaInitialized) return;
                try
                {
                    if (string.IsNullOrEmpty(_connectionString)) return;

                    using (SqlConnection con = new SqlConnection(_connectionString))
                    {
                        con.Open();
                        string sql = @"
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Services')
BEGIN
    CREATE TABLE [dbo].[Services] (
        [ServiceId]   INT             IDENTITY (1, 1) NOT NULL,
        [SalonId]     INT             NULL,
        [ServiceName] NVARCHAR (200)  NOT NULL,
        [Category]    NVARCHAR (100)  NOT NULL,
        [Price]       DECIMAL (18, 2) NOT NULL,
        [Duration]    NVARCHAR (50)   NULL,
        [Description] NVARCHAR (MAX)  NULL,
        [IconUrl]     NVARCHAR (500)  NULL,
        [Status]      NVARCHAR (50)   DEFAULT ('Active') NOT NULL,
        CONSTRAINT [PK_Services] PRIMARY KEY CLUSTERED ([ServiceId] ASC)
    );
END

IF NOT EXISTS (SELECT 1 FROM [dbo].[Services])
BEGIN
    INSERT INTO [dbo].[Services] ([SalonId], [ServiceName], [Category], [Price], [Duration], [Description], [IconUrl], [Status])
    VALUES
        (3, 'Hair Cut', 'Hair', 149.00, '30 Min', 'Professional haircut tailored to face profile and current trends.', '~/Images/DefaultScreen/icon-haircut.png', 'Active'),
        (3, 'Beard Trim', 'Beard', 99.00, '20 Min', 'Crisp razor beard shaping, hot towel, and nourishing beard oil.', '~/Images/DefaultScreen/icon-beard.png', 'Active'),
        (1, 'Hair Color', 'Color', 500.00, '60 Min', 'Ammonia-free vibrant hair color and grey coverage.', '~/Images/DefaultScreen/icon-haircolor.png', 'Active'),
        (1, 'Facial', 'Skin', 600.00, '45 Min', 'Deep pore cleansing, fruit steam, gentle scrub, and face pack.', '~/Images/DefaultScreen/icon-facial.png', 'Active'),
        (2, 'Hair Spa', 'Hair', 299.00, '60 Min', 'Intense moisture therapy, scalp massage, and anti-dandruff care.', '~/Images/DefaultScreen/icon-haircut.png', 'Active'),
        (2, 'D-Tan Therapy', 'Skin', 350.00, '30 Min', 'Sun tan removal treatment for glowing clear skin tone.', '~/Images/DefaultScreen/icon-facial.png', 'Active');
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Reviews')
BEGIN
    CREATE TABLE [dbo].[Reviews] (
        [ReviewId]     INT            IDENTITY (1, 1) NOT NULL,
        [UserId]       INT            NULL,
        [SalonId]      INT            NULL,
        [CustomerName] NVARCHAR (200) NOT NULL,
        [SalonName]    NVARCHAR (200) NULL,
        [Rating]       INT            NOT NULL,
        [Comment]      NVARCHAR (MAX) NOT NULL,
        [ReviewDate]   DATETIME       DEFAULT (GETDATE()) NOT NULL,
        [Status]       NVARCHAR (50)  DEFAULT ('Approved') NOT NULL,
        CONSTRAINT [PK_Reviews] PRIMARY KEY CLUSTERED ([ReviewId] ASC)
    );
END

IF NOT EXISTS (SELECT 1 FROM [dbo].[Reviews])
BEGIN
    INSERT INTO [dbo].[Reviews] ([UserId], [SalonId], [CustomerName], [SalonName], [Rating], [Comment], [ReviewDate], [Status])
    VALUES
        (1, 3, 'Khush Patel', 'The Hair Studio', 5, 'Great Experience! Very Professional Staff and Clean Environment.', DATEADD(day, -5, GETDATE()), 'Approved'),
        (4, 3, 'Viraj Vaja', 'The Hair Studio', 5, 'Loved The Haircut and Service, Highly Recommended!', DATEADD(day, -4, GETDATE()), 'Approved'),
        (7, 1, 'Meet Patel', 'Stylio Men''s Salon', 4, 'Very good ambiance and skilled stylists. Value for money.', DATEADD(day, -3, GETDATE()), 'Approved'),
        (1, 2, 'Rohan Mehta', 'The Mae Mane Salon', 5, 'Best Salon in Town! The staff was courteous and quick.', DATEADD(day, -2, GETDATE()), 'Approved'),
        (4, 1, 'Aman Shah', 'Stylio Men''s Salon', 4, 'Top-notch beard trim and hair spa. Will definitely visit again.', DATEADD(day, -1, GETDATE()), 'Approved');
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Payments')
BEGIN
    CREATE TABLE [dbo].[Payments] (
        [PaymentId]     INT             IDENTITY (1, 1) NOT NULL,
        [TransactionId] NVARCHAR (100)  NOT NULL,
        [BookingId]     INT             NULL,
        [UserId]        INT             NULL,
        [CustomerName]  NVARCHAR (200)  NOT NULL,
        [CustomerEmail] NVARCHAR (200)  NULL,
        [SalonName]     NVARCHAR (200)  NULL,
        [ServiceName]   NVARCHAR (200)  NULL,
        [Amount]        DECIMAL (18, 2) NOT NULL,
        [PaymentMethod] NVARCHAR (100)  NOT NULL,
        [PaymentDate]   DATETIME        DEFAULT (GETDATE()) NOT NULL,
        [Status]        NVARCHAR (50)   DEFAULT ('Completed') NOT NULL,
        CONSTRAINT [PK_Payments] PRIMARY KEY CLUSTERED ([PaymentId] ASC)
    );
END

IF NOT EXISTS (SELECT 1 FROM [dbo].[Payments])
BEGIN
    INSERT INTO [dbo].[Payments] ([TransactionId], [BookingId], [UserId], [CustomerName], [CustomerEmail], [SalonName], [ServiceName], [Amount], [PaymentMethod], [PaymentDate], [Status])
    VALUES
        ('#TXN-20260808-01', 1, 1, 'Khush Patel', 'khush@gmail.com', 'The Hair Studio', 'Hair Cut', 149.00, 'Cash', DATEADD(day, -5, GETDATE()), 'Completed'),
        ('#TXN-20260809-02', 2, 4, 'Viraj Vaja', 'virajvaja82@gmail.com', 'Stylio Men''s Salon', 'Hair Color', 500.00, 'Cash', DATEADD(day, -4, GETDATE()), 'Completed'),
        ('#TXN-20260809-03', 3, 7, 'Meet Patel', 'meet@gmail.com', 'Stylio Men''s Salon', 'Facial', 600.00, 'Cash', DATEADD(day, -3, GETDATE()), 'Completed'),
        ('#TXN-20260807-04', 4, 1, 'Rohan Mehta', 'rohan@gmail.com', 'The Mae Mane Salon', 'Hair Spa', 299.00, 'Cash', DATEADD(day, -2, GETDATE()), 'Completed'),
        ('#TXN-20260812-05', 1, 4, 'Aman Shah', 'aman@gmail.com', 'The Hair Studio', 'Beard Trim', 99.00, 'Cash', DATEADD(day, -1, GETDATE()), 'Completed');
END
ELSE
BEGIN
    UPDATE [dbo].[Payments] SET [PaymentMethod] = 'Cash' WHERE [PaymentMethod] <> 'Cash';
END
";
                        using (SqlCommand cmd = new SqlCommand(sql, con))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }
                    _schemaInitialized = true;
                    EnsureDefaultAdmin();
                }
                catch
                {
                    // Suppress if already created
                }
            }
        }

        private static void EnsureDataDirectory()
        {
            if (AppDomain.CurrentDomain.GetData("DataDirectory") == null)
            {
                string path = null;
                try
                {
                    path = HttpRuntime.AppDomainAppPath;
                }
                catch { }

                if (string.IsNullOrEmpty(path))
                {
                    path = AppDomain.CurrentDomain.BaseDirectory;
                }

                string appData = System.IO.Path.Combine(path, "App_Data");
                if (!System.IO.Directory.Exists(appData))
                {
                    string current = Environment.CurrentDirectory;
                    string candidate = System.IO.Path.Combine(current, "App_Data");
                    if (System.IO.Directory.Exists(candidate))
                    {
                        appData = candidate;
                    }
                    else
                    {
                        string parent = System.IO.Path.GetDirectoryName(path.TrimEnd('\\', '/'));
                        if (!string.IsNullOrEmpty(parent))
                        {
                            string parentCandidate = System.IO.Path.Combine(parent, "App_Data");
                            if (System.IO.Directory.Exists(parentCandidate))
                            {
                                appData = parentCandidate;
                            }
                        }
                    }
                }

                if (System.IO.Directory.Exists(appData))
                {
                    AppDomain.CurrentDomain.SetData("DataDirectory", appData);
                }
            }
        }

        private static bool TestConnection(string connStr)
        {
            try
            {
                using (SqlConnection testCon = new SqlConnection(connStr))
                {
                    testCon.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        private static string ResolveAttachedLocalDbConnection()
        {
            try
            {
                string dataDir = AppDomain.CurrentDomain.GetData("DataDirectory") as string;
                if (string.IsNullOrEmpty(dataDir)) return null;

                string mdfPath = System.IO.Path.GetFullPath(System.IO.Path.Combine(dataDir, "Database1.mdf"));
                using (SqlConnection masterCon = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Connect Timeout=15"))
                {
                    masterCon.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT TOP 1 DB_NAME(database_id) FROM sys.master_files WHERE LOWER(physical_name) = LOWER(@path)", masterCon))
                    {
                        cmd.Parameters.AddWithValue("@path", mdfPath);
                        object dbNameObj = cmd.ExecuteScalar();
                        if (dbNameObj != null && dbNameObj != DBNull.Value)
                        {
                            string dbName = dbNameObj.ToString();
                            var builder = new SqlConnectionStringBuilder
                            {
                                DataSource = @"(LocalDB)\MSSQLLocalDB",
                                InitialCatalog = dbName,
                                IntegratedSecurity = true,
                                ConnectTimeout = 30
                            };
                            return builder.ConnectionString;
                        }
                    }
                }
            }
            catch
            {
                // Ignore and allow remaining fallbacks
            }
            return null;
        }

        // ======================== USERS ========================

        public static bool RegisterUser(string name, string email, string mobile, string password)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Users (Name, Email, MobileNumber, Password) VALUES (@name, @email, @mobile, @password)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@mobile", mobile);
                    cmd.Parameters.AddWithValue("@password", password);
                    con.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool EmailExists(string email)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Email = @email", con))
            {
                cmd.Parameters.AddWithValue("@email", email);
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public static bool ValidateUser(string email, string password, out string name, out string mobile)
        {
            name = "";
            mobile = "";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT Name, MobileNumber FROM Users WHERE Email = @email AND Password = @password";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@password", password);
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            name = dr["Name"].ToString();
                            mobile = dr["MobileNumber"].ToString();
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public static int GetUserId(string email)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                if (!string.IsNullOrEmpty(email))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 UserId FROM Users WHERE Email = @email", con))
                    {
                        cmd.Parameters.AddWithValue("@email", email);
                        object result = cmd.ExecuteScalar();
                        if (result != null) return Convert.ToInt32(result);
                    }
                }
                using (SqlCommand fallbackCmd = new SqlCommand("SELECT TOP 1 UserId FROM Users WHERE ISNULL(Email, '') <> '' ORDER BY UserId", con))
                {
                    object fallback = fallbackCmd.ExecuteScalar();
                    return fallback == null ? 0 : Convert.ToInt32(fallback);
                }
            }
        }

        public static DataRow GetUserByEmail(string email)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT UserId, Name, Email, MobileNumber FROM Users WHERE Email = @email";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@email", email);
                    con.Open();
                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    return dt.Rows.Count > 0 ? dt.Rows[0] : null;
                }
            }
        }

        public static bool UpdateUser(int userId, string name, string mobile)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("UPDATE Users SET Name=@name, MobileNumber=@mobile WHERE UserId=@uid", con))
            {
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@mobile", mobile);
                cmd.Parameters.AddWithValue("@uid", userId);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool ChangePassword(int userId, string oldPassword, string newPassword)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // Verify old password first
                using (SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE UserId=@uid AND Password=@old", con))
                {
                    checkCmd.Parameters.AddWithValue("@uid", userId);
                    checkCmd.Parameters.AddWithValue("@old", oldPassword);
                    con.Open();
                    if (Convert.ToInt32(checkCmd.ExecuteScalar()) == 0) return false;
                }
                using (SqlCommand updateCmd = new SqlCommand("UPDATE Users SET Password=@new WHERE UserId=@uid", con))
                {
                    updateCmd.Parameters.AddWithValue("@new", newPassword);
                    updateCmd.Parameters.AddWithValue("@uid", userId);
                    return updateCmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool ResetPasswordByEmail(string email, string newPassword)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("UPDATE Users SET Password = @pwd WHERE Email = @email", con))
            {
                cmd.Parameters.AddWithValue("@pwd", newPassword);
                cmd.Parameters.AddWithValue("@email", email);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Admin: Get all users
        public static DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter("SELECT UserId, Name, Email, MobileNumber FROM Users WHERE Email <> 'admin@stylio.com' ORDER BY UserId", con))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public static int GetTotalUsers()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Email <> 'admin@stylio.com'", con))
            {
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static bool DeleteUser(int userId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                // Delete user's bookings first (FK constraint)
                using (SqlCommand delBookings = new SqlCommand("DELETE FROM Booking WHERE UserId=@uid", con))
                {
                    delBookings.Parameters.AddWithValue("@uid", userId);
                    delBookings.ExecuteNonQuery();
                }
                using (SqlCommand delUser = new SqlCommand("DELETE FROM Users WHERE UserId=@uid", con))
                {
                    delUser.Parameters.AddWithValue("@uid", userId);
                    return delUser.ExecuteNonQuery() > 0;
                }
            }
        }

        // ======================== SALON ========================

        public static bool AddSalon(string ownerName, string phone, string email,
                                    string description, string address,
                                    string openingHour, string salonName, string salonImage)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Salon (OwnerName, PhoneNumber, Email, SalonDescription, Address, OpeningHour, SalonImage, SalonName) " +
                               "VALUES (@owner, @phone, @email, @desc, @address, @hour, @image, @salonName)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@owner", ownerName);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@desc", string.IsNullOrEmpty(description) ? (object)DBNull.Value : description);
                    cmd.Parameters.AddWithValue("@address", address);
                    cmd.Parameters.AddWithValue("@hour", string.IsNullOrEmpty(openingHour) ? (object)DBNull.Value : openingHour);
                    cmd.Parameters.AddWithValue("@image", string.IsNullOrEmpty(salonImage) ? (object)DBNull.Value : salonImage);
                    cmd.Parameters.AddWithValue("@salonName", salonName);
                    con.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static DataTable GetAllSalons()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter("SELECT SalonId, SalonName, OwnerName, PhoneNumber, Email, Address, OpeningHour, SalonImage, SalonDescription FROM Salon ORDER BY SalonId", con))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public static DataRow GetSalonById(int salonId)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Salon WHERE SalonId = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", salonId);
                con.Open();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public static int GetSalonIdByName(string salonName)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                if (!string.IsNullOrEmpty(salonName))
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT TOP 1 SalonId FROM Salon WHERE SalonName = @name OR SalonName LIKE '%' + @name + '%' OR @name LIKE '%' + SalonName + '%'", con))
                    {
                        cmd.Parameters.AddWithValue("@name", salonName);
                        object result = cmd.ExecuteScalar();
                        if (result != null) return Convert.ToInt32(result);
                    }
                }
                using (SqlCommand fallbackCmd = new SqlCommand("SELECT TOP 1 SalonId FROM Salon ORDER BY SalonId", con))
                {
                    object fallback = fallbackCmd.ExecuteScalar();
                    return fallback == null ? 0 : Convert.ToInt32(fallback);
                }
            }
        }

        public static int GetTotalSalons()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Salon", con))
            {
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static bool DeleteSalon(int salonId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                // 1. Delete payments belonging to bookings of this salon
                using (SqlCommand delPay = new SqlCommand("DELETE FROM Payments WHERE BookingId IN (SELECT BookingId FROM Booking WHERE SalonId=@sid)", con))
                {
                    delPay.Parameters.AddWithValue("@sid", salonId);
                    delPay.ExecuteNonQuery();
                }
                // 2. Delete bookings
                using (SqlCommand delBookings = new SqlCommand("DELETE FROM Booking WHERE SalonId=@sid", con))
                {
                    delBookings.Parameters.AddWithValue("@sid", salonId);
                    delBookings.ExecuteNonQuery();
                }
                // 3. Detach services and reviews from this salon
                using (SqlCommand updServices = new SqlCommand("UPDATE Services SET SalonId=NULL WHERE SalonId=@sid", con))
                {
                    updServices.Parameters.AddWithValue("@sid", salonId);
                    updServices.ExecuteNonQuery();
                }
                using (SqlCommand updReviews = new SqlCommand("UPDATE Reviews SET SalonId=NULL WHERE SalonId=@sid", con))
                {
                    updReviews.Parameters.AddWithValue("@sid", salonId);
                    updReviews.ExecuteNonQuery();
                }
                // 4. Delete the salon
                using (SqlCommand delSalon = new SqlCommand("DELETE FROM Salon WHERE SalonId=@sid", con))
                {
                    delSalon.Parameters.AddWithValue("@sid", salonId);
                    return delSalon.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool UpdateSalon(int salonId, string ownerName, string phone, string email,
                                       string description, string address,
                                       string openingHour, string salonName, string salonImage = null)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = string.IsNullOrEmpty(salonImage)
                    ? "UPDATE Salon SET OwnerName=@owner, PhoneNumber=@phone, Email=@email, SalonDescription=@desc, Address=@address, OpeningHour=@hour, SalonName=@name WHERE SalonId=@sid"
                    : "UPDATE Salon SET OwnerName=@owner, PhoneNumber=@phone, Email=@email, SalonDescription=@desc, Address=@address, OpeningHour=@hour, SalonName=@name, SalonImage=@img WHERE SalonId=@sid";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@owner", ownerName ?? "");
                    cmd.Parameters.AddWithValue("@phone", phone ?? "");
                    cmd.Parameters.AddWithValue("@email", email ?? "");
                    cmd.Parameters.AddWithValue("@desc", string.IsNullOrEmpty(description) ? (object)DBNull.Value : description);
                    cmd.Parameters.AddWithValue("@address", address ?? "");
                    cmd.Parameters.AddWithValue("@hour", string.IsNullOrEmpty(openingHour) ? (object)DBNull.Value : openingHour);
                    cmd.Parameters.AddWithValue("@name", salonName ?? "");
                    cmd.Parameters.AddWithValue("@sid", salonId);
                    if (!string.IsNullOrEmpty(salonImage)) cmd.Parameters.AddWithValue("@img", salonImage);
                    con.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static DataTable SearchSalons(string keyword)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT SalonId, SalonName, OwnerName, PhoneNumber, Email, Address, OpeningHour, SalonImage, SalonDescription FROM Salon " +
                               "WHERE SalonName LIKE @kw OR Address LIKE @kw OR OwnerName LIKE @kw OR SalonDescription LIKE @kw ORDER BY SalonId";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                    con.Open();
                    new SqlDataAdapter(cmd).Fill(dt);
                }
            }
            return dt;
        }

        // ======================== BOOKING ========================

        public static void EnsureDefaultBookings(int userId)
        {
            if (userId <= 0) return;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                using (SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Booking WHERE UserId = @uid", con))
                {
                    checkCmd.Parameters.AddWithValue("@uid", userId);
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count > 0) return;
                }
                int salon1 = GetSalonIdByName("Stylio Men's Salon");
                int salon2 = GetSalonIdByName("The Mae Mane Salon");
                if (salon2 == 0) salon2 = salon1;
                if (salon1 > 0)
                {
                    AddBooking(userId, salon1, "Hair Cut", DateTime.Today.AddDays(5), new TimeSpan(16, 30, 0), 176m);
                    AddBooking(userId, salon2, "Beard Styling", DateTime.Today.AddDays(8), new TimeSpan(11, 30, 0), 117m);
                    AddBooking(userId, salon1, "Hair Cut", DateTime.Today.AddDays(-10), new TimeSpan(16, 30, 0), 176m);
                    AddBooking(userId, salon2, "Beard Styling", DateTime.Today.AddDays(-20), new TimeSpan(11, 30, 0), 117m);
                }
            }
        }

        public static DataTable GetBookingsByUser(int userId, bool upcoming)
        {
            EnsureDefaultBookings(userId);
            string condition = upcoming
                ? "(b.BookingDate > @today OR (b.BookingDate = @today AND b.BookingTime >= @now)) ORDER BY b.BookingDate, b.BookingTime"
                : "(b.BookingDate < @today OR (b.BookingDate = @today AND b.BookingTime < @now)) ORDER BY b.BookingDate DESC, b.BookingTime DESC";
            string query = "SELECT b.BookingId, b.Services, b.BookingDate, b.BookingTime, b.TotalAmount, " +
                           "s.SalonName, s.SalonImage " +
                           "FROM Booking b INNER JOIN Salon s ON b.SalonId = s.SalonId " +
                           "WHERE b.UserId = @uid AND " + condition;
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(query, con))
            {
                da.SelectCommand.Parameters.AddWithValue("@uid", userId);
                da.SelectCommand.Parameters.Add("@today", SqlDbType.Date).Value = DateTime.Today;
                da.SelectCommand.Parameters.Add("@now", SqlDbType.Time).Value = DateTime.Now.TimeOfDay;
                da.Fill(dt);
            }
            return dt;
        }

        // Admin: All bookings with user and salon info
        public static DataTable GetAllBookings()
        {
            DataTable dt = new DataTable();
            string query = "SELECT b.BookingId, u.Name AS CustomerName, u.Email AS CustomerEmail, " +
                           "b.Services, b.BookingDate, b.BookingTime, b.TotalAmount, s.SalonName, " +
                           "CASE WHEN b.BookingDate > CAST(GETDATE() AS DATE) THEN 'Upcoming' " +
                           "WHEN b.BookingDate < CAST(GETDATE() AS DATE) THEN 'Completed' " +
                           "ELSE CASE WHEN b.BookingTime > CAST(GETDATE() AS TIME) THEN 'Upcoming' ELSE 'Completed' END END AS Status " +
                           "FROM Booking b " +
                           "INNER JOIN Users u ON b.UserId = u.UserId " +
                           "INNER JOIN Salon s ON b.SalonId = s.SalonId " +
                           "ORDER BY b.BookingDate DESC, b.BookingTime DESC";
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(query, con))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public static DataTable GetAllBookingsFiltered(string statusFilter)
        {
            DataTable dt = new DataTable();
            string query = "SELECT b.BookingId, u.Name AS CustomerName, u.Email AS CustomerEmail, " +
                           "b.Services, b.BookingDate, b.BookingTime, b.TotalAmount, s.SalonName, " +
                           "CASE WHEN b.BookingDate > CAST(GETDATE() AS DATE) THEN 'Upcoming' " +
                           "WHEN b.BookingDate < CAST(GETDATE() AS DATE) THEN 'Completed' " +
                           "ELSE CASE WHEN b.BookingTime > CAST(GETDATE() AS TIME) THEN 'Upcoming' ELSE 'Completed' END END AS Status " +
                           "FROM Booking b " +
                           "INNER JOIN Users u ON b.UserId = u.UserId " +
                           "INNER JOIN Salon s ON b.SalonId = s.SalonId " +
                           "ORDER BY b.BookingDate DESC, b.BookingTime DESC";
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(query, con))
            {
                da.Fill(dt);
            }
            // Filter in memory since HAVING on computed columns is complex
            if (statusFilter == "Upcoming" || statusFilter == "Completed")
            {
                DataRow[] filtered = dt.Select("Status = '" + statusFilter + "'");
                DataTable filteredDt = dt.Clone();
                foreach (DataRow row in filtered) filteredDt.ImportRow(row);
                return filteredDt;
            }
            return dt;
        }

        public static int GetTotalBookings()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Booking", con))
            {
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static decimal GetTotalRevenue()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(TotalAmount), 0) FROM Booking", con))
            {
                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        public static bool CancelBooking(int bookingId, int userId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Booking WHERE BookingId = @id AND UserId = @uid", con))
            {
                cmd.Parameters.AddWithValue("@id", bookingId);
                cmd.Parameters.AddWithValue("@uid", userId);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool DeleteBooking(int bookingId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                using (SqlCommand delPay = new SqlCommand("DELETE FROM Payments WHERE BookingId = @id", con))
                {
                    delPay.Parameters.AddWithValue("@id", bookingId);
                    delPay.ExecuteNonQuery();
                }
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Booking WHERE BookingId = @id", con))
                {
                    cmd.Parameters.AddWithValue("@id", bookingId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static int AddBooking(int userId, int salonId, string services,
                                     DateTime date, TimeSpan time, decimal totalAmount)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO Booking (UserId, SalonId, Services, BookingDate, BookingTime, TotalAmount) " +
                "OUTPUT INSERTED.BookingId " +
                "VALUES (@uid, @sid, @services, @date, @time, @total)", con))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                cmd.Parameters.AddWithValue("@sid", salonId);
                cmd.Parameters.AddWithValue("@services", services);
                cmd.Parameters.Add("@date", SqlDbType.Date).Value = date.Date;
                cmd.Parameters.Add("@time", SqlDbType.Time).Value = time;
                cmd.Parameters.AddWithValue("@total", totalAmount);
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // ======================== ADMIN AUTH ========================

        public static void EnsureDefaultAdmin()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE LOWER(Email) = 'admin@stylio.com'", con))
                    {
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count == 0)
                        {
                            using (SqlCommand insCmd = new SqlCommand(
                                "INSERT INTO Users (Name, Email, MobileNumber, Password) VALUES ('Stylio Admin', 'admin@stylio.com', '9876543210', 'admin123')", con))
                            {
                                insCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch
            {
                // Suppress if already exists
            }
        }

        public static bool ValidateAdmin(string email, string password)
        {
            EnsureDefaultAdmin();
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Users WHERE LOWER(Email) = LOWER(@email) AND Password = @password AND LOWER(Email) = 'admin@stylio.com'", con))
            {
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@password", password);
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public static string GetAdminName(string email)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 Name FROM Users WHERE Email = @email", con))
            {
                cmd.Parameters.AddWithValue("@email", email);
                con.Open();
                object result = cmd.ExecuteScalar();
                return result != null ? result.ToString() : "Admin";
            }
        }

        // Admin: Search users by name/email
        public static DataTable SearchUsers(string keyword)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT UserId, Name, Email, MobileNumber FROM Users " +
                               "WHERE Email <> 'admin@stylio.com' AND " +
                               "(Name LIKE @kw OR Email LIKE @kw OR MobileNumber LIKE @kw) ORDER BY UserId";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                    con.Open();
                    new SqlDataAdapter(cmd).Fill(dt);
                }
            }
            return dt;
        }

        // ======================== IMAGE RESOLUTION HELPER ========================

        /// <summary>
        /// Resolves a database SalonImage string into an application-relative URL (e.g. ~/Images/salon_stylio.png)
        /// cleanly preventing double-prefixing (~/Images/~/Images/...) and providing a safe, verified fallback.
        /// </summary>
        public static string ResolveSalonImage(object dbValue, string fallback = "~/Images/salon_stylio.png")
        {
            if (dbValue == null || dbValue == DBNull.Value)
                return fallback;

            string val = dbValue.ToString().Trim();
            if (string.IsNullOrEmpty(val))
                return fallback;

            // Fix any repeated prefixes like ~/Images/~/Images/...
            while (val.IndexOf("~/Images/~/", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                val = val.Replace("~/Images/~/", "~/");
            }

            // Remap old service image seed values if used as salon image
            if (val.IndexOf("haircut_booking.jpg", StringComparison.OrdinalIgnoreCase) >= 0)
                return "~/Images/salon_stylio.png";
            if (val.IndexOf("beard_booking.jpg", StringComparison.OrdinalIgnoreCase) >= 0)
                return "~/Images/salon_maemane.png";

            if (val.StartsWith("~/"))
                return val;

            if (val.StartsWith("/"))
                return "~" + val;

            if (val.StartsWith("Images/", StringComparison.OrdinalIgnoreCase))
                return "~/" + val;

            return "~/Images/" + val;
        }

        // ======================== GENERIC COLLECTIONS HELPERS ========================

        /// <summary>
        /// Returns all salons as a strongly-typed generic List<Salon> collection.
        /// </summary>
        public static List<Salon> GetSalonsList()
        {
            var list = new List<Salon>();
            DataTable dt = GetAllSalons();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Salon
                {
                    Id = Convert.ToInt32(row["SalonId"]),
                    Name = row["SalonName"].ToString(),
                    Rating = "4.8",
                    Location = row["Address"].ToString(),
                    ImageUrl = ResolveSalonImage(row["SalonImage"])
                });
            }
            return list;
        }

        /// <summary>
        /// Returns all salons mapped into a Dictionary<int, Salon> collection for O(1) instant lookup by SalonId.
        /// </summary>
        public static Dictionary<int, Salon> GetSalonsDictionary()
        {
            var dict = new Dictionary<int, Salon>();
            List<Salon> salons = GetSalonsList();
            foreach (var salon in salons)
            {
                if (!dict.ContainsKey(salon.Id))
                {
                    dict.Add(salon.Id, salon);
                }
            }
            return dict;
        }

        /// <summary>
        /// Returns a user's bookings as a generic List<BookingRecord> collection.
        /// </summary>
        public static List<BookingRecord> GetUserBookingsList(int userId, bool upcoming)
        {
            var list = new List<BookingRecord>();
            DataTable dt = GetBookingsByUser(userId, upcoming);
            foreach (DataRow row in dt.Rows)
            {
                TimeSpan tSpan = TimeSpan.Zero;
                if (row["BookingTime"] is TimeSpan)
                {
                    tSpan = (TimeSpan)row["BookingTime"];
                }
                else if (row["BookingTime"] != DBNull.Value)
                {
                    TimeSpan.TryParse(row["BookingTime"].ToString(), out tSpan);
                }

                list.Add(new BookingRecord
                {
                    BookingId = Convert.ToInt32(row["BookingId"]),
                    UserId = userId,
                    SalonName = row["SalonName"].ToString(),
                    SalonImage = ResolveSalonImage(row["SalonImage"]),
                    Services = row["Services"].ToString(),
                    BookingDate = Convert.ToDateTime(row["BookingDate"]),
                    BookingTime = tSpan,
                    TotalAmount = Convert.ToDecimal(row["TotalAmount"])
                });
            }
            return list;
        }

        /// <summary>
        /// Returns all registered users as a generic List<UserRecord> collection.
        /// </summary>
        public static List<UserRecord> GetUsersList()
        {
            var list = new List<UserRecord>();
            DataTable dt = GetAllUsers();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new UserRecord
                {
                    UserId = Convert.ToInt32(row["UserId"]),
                    Name = row["Name"].ToString(),
                    Email = row["Email"].ToString(),
                    MobileNumber = row["MobileNumber"] != DBNull.Value ? row["MobileNumber"].ToString() : "",
                    Role = row["Email"].ToString().Equals("admin@stylio.com", StringComparison.OrdinalIgnoreCase) ? "Admin" : "Customer"
                });
            }
            return list;
        }

        /// <summary>
        /// Returns default service catalog items as a generic List<ServiceCatalogItem> collection.
        /// </summary>
        public static List<ServiceCatalogItem> GetServiceCatalogList()
        {
            return new List<ServiceCatalogItem>
            {
                new ServiceCatalogItem { Name = "Classic Haircut & Styling", Category = "Hair", Description = "Precision cut customized to your face structure.", Duration = "30-45 mins", PriceRange = "₹149", IconUrl = "~/Images/DefaultScreen/icon-haircut.png" },
                new ServiceCatalogItem { Name = "Beard Trim & Precision Shape", Category = "Beard", Description = "Expert beard shaping, razor lining and beard oil.", Duration = "20-30 mins", PriceRange = "₹99", IconUrl = "~/Images/DefaultScreen/icon-beard.png" },
                new ServiceCatalogItem { Name = "Global Hair Color & Streaks", Category = "Color", Description = "Ammonia-free vibrant hair coloring.", Duration = "60-90 mins", PriceRange = "₹299", IconUrl = "~/Images/DefaultScreen/icon-haircolor.png" },
                new ServiceCatalogItem { Name = "Deep Cleansing Facial", Category = "Skin", Description = "Exfoliating scrub, steam, and face pack.", Duration = "45-60 mins", PriceRange = "₹500", IconUrl = "~/Images/DefaultScreen/icon-facial.png" },
                new ServiceCatalogItem { Name = "Intense Hair Spa & Repair", Category = "Hair", Description = "Deep conditioning mask and scalp massage.", Duration = "45 mins", PriceRange = "₹399", IconUrl = "~/Images/DefaultScreen/icon-haircut.png" },
                new ServiceCatalogItem { Name = "D-Tan & Skin Brightening", Category = "Skin", Description = "Instant glow therapy to remove UV tan.", Duration = "30 mins", PriceRange = "₹300", IconUrl = "~/Images/DefaultScreen/icon-facial.png" }
            };
        }

        /// <summary>
        /// Returns all salons as a generic List<SalonRecord> for Admin Salons CRUD management.
        /// </summary>
        public static List<SalonRecord> GetAdminSalonsList()
        {
            var list = new List<SalonRecord>();
            DataTable dt = GetAllSalons();
            foreach (DataRow row in dt.Rows)
            {
                int sid = Convert.ToInt32(row["SalonId"]);
                list.Add(new SalonRecord
                {
                    SalonId = sid,
                    SalonName = row["SalonName"].ToString(),
                    OwnerName = row["OwnerName"] != DBNull.Value ? row["OwnerName"].ToString() : "",
                    PhoneNumber = row["PhoneNumber"] != DBNull.Value ? row["PhoneNumber"].ToString() : "",
                    Email = row["Email"] != DBNull.Value ? row["Email"].ToString() : "",
                    Address = row["Address"] != DBNull.Value ? row["Address"].ToString() : "",
                    OpeningHour = row["OpeningHour"] != DBNull.Value ? row["OpeningHour"].ToString() : "09:00 AM - 09:00 PM",
                    SalonImage = row["SalonImage"] != DBNull.Value ? row["SalonImage"].ToString() : "salon_stylio.png",
                    ImageUrl = ResolveSalonImage(row["SalonImage"]),
                    SalonDescription = row["SalonDescription"] != DBNull.Value ? row["SalonDescription"].ToString() : "Hair Cut, Beard, Facial",
                    Rating = "4.8",
                    Status = "Active",
                    StatusCssClass = "admin-status-active"
                });
            }
            return list;
        }

        // ======================== SERVICES CRUD ========================

        public static DataTable GetAllServices()
        {
            DataTable dt = new DataTable();
            string query = @"SELECT s.ServiceId, s.SalonId, s.ServiceName, s.Category, s.Price, s.Duration, 
                                    s.Description, s.IconUrl, s.Status,
                                    ISNULL(sal.SalonName, 'All Salons') AS SalonName
                             FROM Services s
                             LEFT JOIN Salon sal ON s.SalonId = sal.SalonId
                             ORDER BY s.ServiceId";
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(query, con))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public static List<ServiceRecord> GetServicesList()
        {
            var list = new List<ServiceRecord>();
            DataTable dt = GetAllServices();
            foreach (DataRow row in dt.Rows)
            {
                string status = row["Status"] != DBNull.Value ? row["Status"].ToString() : "Active";
                string iconUrl = row["IconUrl"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["IconUrl"].ToString())
                    ? row["IconUrl"].ToString()
                    : "~/Images/DefaultScreen/icon-haircut.png";
                list.Add(new ServiceRecord
                {
                    ServiceId = Convert.ToInt32(row["ServiceId"]),
                    SalonId = row["SalonId"] != DBNull.Value ? Convert.ToInt32(row["SalonId"]) : 0,
                    ServiceName = row["ServiceName"].ToString(),
                    SalonName = row["SalonName"].ToString(),
                    Category = row["Category"] != DBNull.Value ? row["Category"].ToString() : "General",
                    Price = Convert.ToDecimal(row["Price"]),
                    Duration = row["Duration"] != DBNull.Value ? row["Duration"].ToString() : "30 Min",
                    Description = row["Description"] != DBNull.Value ? row["Description"].ToString() : "",
                    IconUrl = iconUrl,
                    AvatarUrl = iconUrl,
                    Status = status,
                    StatusCssClass = string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase) ? "admin-user-badge-active" : "admin-status-inactive"
                });
            }
            return list;
        }

        public static List<SalonServiceItem> GetServicesBySalon(int salonId)
        {
            var list = new List<SalonServiceItem>();
            DataTable dt = new DataTable();
            string query = "SELECT ServiceName, Duration, Price FROM Services WHERE Status = 'Active' ORDER BY CASE WHEN SalonId = @sid THEN 0 ELSE 1 END, ServiceId";
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@sid", salonId);
                con.Open();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow row in dt.Rows)
            {
                string sName = row["ServiceName"].ToString();
                if (seen.Add(sName))
                {
                    list.Add(new SalonServiceItem
                    {
                        Name = sName,
                        Duration = row["Duration"] != DBNull.Value ? row["Duration"].ToString() : "30 Min",
                        Price = "\u20B9" + Convert.ToDecimal(row["Price"]).ToString("0")
                    });
                }
            }
            return list;
        }

        public static List<Service> GetCatalogServicesList()
        {
            var list = new List<Service>();
            DataTable dt = GetAllServices();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow row in dt.Rows)
            {
                string name = row["ServiceName"].ToString();
                if (!seen.Contains(name))
                {
                    seen.Add(name);
                    string icon = row["IconUrl"] != DBNull.Value && !string.IsNullOrEmpty(row["IconUrl"].ToString())
                        ? row["IconUrl"].ToString()
                        : "~/Images/DefaultScreen/icon-haircut.png";
                    list.Add(new Service { Name = name, IconUrl = icon });
                }
            }
            if (list.Count == 0)
            {
                list.Add(new Service { Name = "Hair Cut", IconUrl = "~/Images/DefaultScreen/icon-haircut.png" });
                list.Add(new Service { Name = "Beard", IconUrl = "~/Images/DefaultScreen/icon-beard.png" });
                list.Add(new Service { Name = "Hair Color", IconUrl = "~/Images/DefaultScreen/icon-haircolor.png" });
                list.Add(new Service { Name = "Facial", IconUrl = "~/Images/DefaultScreen/icon-facial.png" });
            }
            return list;
        }

        public static DataRow GetServiceById(int serviceId)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Services WHERE ServiceId = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", serviceId);
                con.Open();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public static bool AddService(int? salonId, string serviceName, string category, decimal price, string duration, string description, string iconUrl = null, string status = "Active")
        {
            if (string.IsNullOrEmpty(iconUrl))
            {
                string cat = (category ?? "").ToLower();
                string sNameLower = (serviceName ?? "").ToLower();
                if (sNameLower.Contains("spa")) iconUrl = "~/Images/service_icons/icon_hairspa.svg";
                else if (sNameLower.Contains("tan")) iconUrl = "~/Images/service_icons/icon_dtan.svg";
                else if (cat.Contains("beard")) iconUrl = "~/Images/DefaultScreen/icon-beard.png";
                else if (cat.Contains("color")) iconUrl = "~/Images/DefaultScreen/icon-haircolor.png";
                else if (cat.Contains("facial") || cat.Contains("skin")) iconUrl = "~/Images/DefaultScreen/icon-facial.png";
                else iconUrl = "~/Images/DefaultScreen/icon-haircut.png";
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Services (SalonId, ServiceName, Category, Price, Duration, Description, IconUrl, Status) " +
                               "VALUES (@sid, @name, @cat, @price, @dur, @desc, @icon, @status)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@sid", salonId.HasValue && salonId.Value > 0 ? (object)salonId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@name", serviceName);
                    cmd.Parameters.AddWithValue("@cat", category ?? "General");
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@dur", string.IsNullOrEmpty(duration) ? (object)DBNull.Value : duration);
                    cmd.Parameters.AddWithValue("@desc", string.IsNullOrEmpty(description) ? (object)DBNull.Value : description);
                    cmd.Parameters.AddWithValue("@icon", iconUrl);
                    cmd.Parameters.AddWithValue("@status", string.IsNullOrEmpty(status) ? "Active" : status);
                    con.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool UpdateService(int serviceId, int? salonId, string serviceName, string category, decimal price, string duration, string description, string status)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "UPDATE Services SET SalonId=@sid, ServiceName=@name, Category=@cat, Price=@price, Duration=@dur, Description=@desc, Status=@status WHERE ServiceId=@id";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@sid", salonId.HasValue && salonId.Value > 0 ? (object)salonId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@name", serviceName);
                    cmd.Parameters.AddWithValue("@cat", category ?? "General");
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@dur", string.IsNullOrEmpty(duration) ? (object)DBNull.Value : duration);
                    cmd.Parameters.AddWithValue("@desc", string.IsNullOrEmpty(description) ? (object)DBNull.Value : description);
                    cmd.Parameters.AddWithValue("@status", string.IsNullOrEmpty(status) ? "Active" : status);
                    cmd.Parameters.AddWithValue("@id", serviceId);
                    con.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool DeleteService(int serviceId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Services WHERE ServiceId = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", serviceId);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static DataTable SearchServices(string keyword)
        {
            DataTable dt = new DataTable();
            string query = @"SELECT s.ServiceId, s.SalonId, s.ServiceName, s.Category, s.Price, s.Duration, 
                                    s.Description, s.IconUrl, s.Status,
                                    ISNULL(sal.SalonName, 'All Salons') AS SalonName
                             FROM Services s
                             LEFT JOIN Salon sal ON s.SalonId = sal.SalonId
                             WHERE s.ServiceName LIKE @kw OR s.Category LIKE @kw OR sal.SalonName LIKE @kw
                             ORDER BY s.ServiceId";
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                con.Open();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        public static int GetTotalServices()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Services", con))
            {
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // ======================== REVIEWS CRUD ========================

        public static DataTable GetAllReviews()
        {
            DataTable dt = new DataTable();
            string query = "SELECT ReviewId, UserId, SalonId, CustomerName, SalonName, Rating, Comment, ReviewDate, Status FROM Reviews ORDER BY ReviewDate DESC";
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(query, con))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public static List<ReviewRecord> GetReviewsList()
        {
            var list = new List<ReviewRecord>();
            DataTable dt = GetAllReviews();
            string[] avatarCycle = new string[] {
                "~/Images/admin_icons/avatar_coral.svg",
                "~/Images/admin_icons/avatar_teal.svg",
                "~/Images/admin_icons/avatar_gold.svg",
                "~/Images/admin_icons/avatar_purple.svg",
                "~/Images/admin_icons/avatar_blue.svg",
                "~/Images/admin_icons/avatar_green.svg"
            };
            int idx = 0;
            foreach (DataRow row in dt.Rows)
            {
                DateTime dtReview = Convert.ToDateTime(row["ReviewDate"]);
                string status = row["Status"] != DBNull.Value ? row["Status"].ToString() : "Approved";
                list.Add(new ReviewRecord
                {
                    ReviewId = Convert.ToInt32(row["ReviewId"]),
                    UserId = row["UserId"] != DBNull.Value ? Convert.ToInt32(row["UserId"]) : 0,
                    SalonId = row["SalonId"] != DBNull.Value ? Convert.ToInt32(row["SalonId"]) : 0,
                    CustomerName = row["CustomerName"].ToString(),
                    SalonName = row["SalonName"] != DBNull.Value ? row["SalonName"].ToString() : "Stylio Salon",
                    Rating = Convert.ToInt32(row["Rating"]),
                    Comment = row["Comment"].ToString(),
                    ReviewDate = dtReview,
                    ReviewDateStr = dtReview.ToString("dd MMM-yyyy"),
                    AvatarUrl = avatarCycle[idx % avatarCycle.Length],
                    Status = status
                });
                idx++;
            }
            return list;
        }

        public static List<Review> GetApprovedReviewsList()
        {
            var list = new List<Review>();
            DataTable dt = new DataTable();
            string query = "SELECT CustomerName, Comment FROM Reviews WHERE Status = 'Approved' ORDER BY ReviewDate DESC";
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(query, con))
            {
                da.Fill(dt);
            }
            string[] reviewAvatars = new string[] {
                "~/Images/DefaultScreen/reviewer1.png",
                "~/Images/admin_icons/avatar_teal.svg",
                "~/Images/admin_icons/avatar_gold.svg",
                "~/Images/admin_icons/avatar_purple.svg",
                "~/Images/admin_icons/avatar_blue.svg",
                "~/Images/admin_icons/avatar_green.svg"
            };
            int rIdx = 0;
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Review
                {
                    Name = row["CustomerName"].ToString(),
                    Comment = row["Comment"].ToString(),
                    AvatarUrl = reviewAvatars[rIdx % reviewAvatars.Length]
                });
                rIdx++;
            }
            return list;
        }

        public static List<ReviewRecord> GetApprovedReviewsBySalon(int salonId)
        {
            var list = new List<ReviewRecord>();
            DataTable dt = new DataTable();
            string query = "SELECT ReviewId, UserId, SalonId, CustomerName, SalonName, Rating, Comment, ReviewDate, Status FROM Reviews WHERE Status = 'Approved' AND SalonId = @sid ORDER BY ReviewDate DESC";
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@sid", salonId);
                con.Open();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            foreach (DataRow row in dt.Rows)
            {
                DateTime dtReview = Convert.ToDateTime(row["ReviewDate"]);
                list.Add(new ReviewRecord
                {
                    ReviewId = Convert.ToInt32(row["ReviewId"]),
                    UserId = row["UserId"] != DBNull.Value ? Convert.ToInt32(row["UserId"]) : 0,
                    SalonId = row["SalonId"] != DBNull.Value ? Convert.ToInt32(row["SalonId"]) : 0,
                    CustomerName = row["CustomerName"].ToString(),
                    SalonName = row["SalonName"] != DBNull.Value ? row["SalonName"].ToString() : "",
                    Rating = Convert.ToInt32(row["Rating"]),
                    Comment = row["Comment"].ToString(),
                    ReviewDate = dtReview,
                    ReviewDateStr = dtReview.ToString("dd MMM-yyyy"),
                    Status = "Approved"
                });
            }
            return list;
        }

        public static bool AddReview(int? userId, int? salonId, string customerName, string salonName, int rating, string comment, string status = "Approved")
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Reviews (UserId, SalonId, CustomerName, SalonName, Rating, Comment, ReviewDate, Status) " +
                               "VALUES (@uid, @sid, @cname, @sname, @rating, @comment, GETDATE(), @status)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@uid", userId.HasValue && userId.Value > 0 ? (object)userId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@sid", salonId.HasValue && salonId.Value > 0 ? (object)salonId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@cname", customerName);
                    cmd.Parameters.AddWithValue("@sname", string.IsNullOrEmpty(salonName) ? (object)DBNull.Value : salonName);
                    cmd.Parameters.AddWithValue("@rating", rating);
                    cmd.Parameters.AddWithValue("@comment", comment);
                    cmd.Parameters.AddWithValue("@status", string.IsNullOrEmpty(status) ? "Approved" : status);
                    con.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool UpdateReviewStatus(int reviewId, string status)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("UPDATE Reviews SET Status=@status WHERE ReviewId=@id", con))
            {
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@id", reviewId);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool DeleteReview(int reviewId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Reviews WHERE ReviewId = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", reviewId);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static DataTable SearchReviews(string keyword)
        {
            DataTable dt = new DataTable();
            string query = "SELECT ReviewId, UserId, SalonId, CustomerName, SalonName, Rating, Comment, ReviewDate, Status FROM Reviews " +
                           "WHERE CustomerName LIKE @kw OR SalonName LIKE @kw OR Comment LIKE @kw ORDER BY ReviewDate DESC";
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                con.Open();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        public static int GetTotalReviews()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Reviews", con))
            {
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // ======================== PAYMENTS CRUD ========================

        public static DataTable GetAllPayments()
        {
            DataTable dt = new DataTable();
            string query = "SELECT PaymentId, TransactionId, BookingId, UserId, CustomerName, CustomerEmail, SalonName, ServiceName, Amount, PaymentMethod, PaymentDate, Status FROM Payments ORDER BY PaymentDate DESC";
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(query, con))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public static List<PaymentRecord> GetPaymentsList()
        {
            var list = new List<PaymentRecord>();
            DataTable dt = GetAllPayments();
            string[] avatarCycle = new string[] {
                "~/Images/admin_icons/avatar_coral.svg",
                "~/Images/admin_icons/avatar_teal.svg",
                "~/Images/admin_icons/avatar_gold.svg",
                "~/Images/admin_icons/avatar_purple.svg",
                "~/Images/admin_icons/avatar_blue.svg",
                "~/Images/admin_icons/avatar_green.svg"
            };
            int idx = 0;
            foreach (DataRow row in dt.Rows)
            {
                DateTime dtPay = Convert.ToDateTime(row["PaymentDate"]);
                string status = row["Status"] != DBNull.Value ? row["Status"].ToString() : "Completed";
                list.Add(new PaymentRecord
                {
                    PaymentId = Convert.ToInt32(row["PaymentId"]),
                    TransactionId = row["TransactionId"].ToString(),
                    BookingId = row["BookingId"] != DBNull.Value ? Convert.ToInt32(row["BookingId"]) : 0,
                    UserId = row["UserId"] != DBNull.Value ? Convert.ToInt32(row["UserId"]) : 0,
                    CustomerName = row["CustomerName"].ToString(),
                    CustomerEmail = row["CustomerEmail"] != DBNull.Value ? row["CustomerEmail"].ToString() : "",
                    CustomerAvatar = avatarCycle[idx % avatarCycle.Length],
                    SalonName = row["SalonName"] != DBNull.Value ? row["SalonName"].ToString() : "Stylio Men's Salon",
                    ServiceName = row["ServiceName"] != DBNull.Value ? row["ServiceName"].ToString() : "Hair Cut",
                    Amount = Convert.ToDecimal(row["Amount"]),
                    PaymentMethod = row["PaymentMethod"] != DBNull.Value ? row["PaymentMethod"].ToString() : "Cash",
                    PaymentDate = dtPay,
                    PaymentDateStr = dtPay.ToString("dd MMM-yyyy"),
                    Status = status
                });
                idx++;
            }
            return list;
        }

        public static DataRow GetPaymentById(int paymentId)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Payments WHERE PaymentId = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", paymentId);
                con.Open();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public static bool AddPayment(string transactionId, int? bookingId, int? userId, string customerName, string customerEmail, string salonName, string serviceName, decimal amount, string paymentMethod, string status = "Completed")
        {
            if (string.IsNullOrEmpty(transactionId))
            {
                transactionId = "#TXN-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Payments (TransactionId, BookingId, UserId, CustomerName, CustomerEmail, SalonName, ServiceName, Amount, PaymentMethod, PaymentDate, Status) " +
                               "VALUES (@tx, @bid, @uid, @cname, @cemail, @sname, @serv, @amt, @pmethod, GETDATE(), @status)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@tx", transactionId);
                    cmd.Parameters.AddWithValue("@bid", bookingId.HasValue && bookingId.Value > 0 ? (object)bookingId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@uid", userId.HasValue && userId.Value > 0 ? (object)userId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@cname", customerName);
                    cmd.Parameters.AddWithValue("@cemail", string.IsNullOrEmpty(customerEmail) ? (object)DBNull.Value : customerEmail);
                    cmd.Parameters.AddWithValue("@sname", string.IsNullOrEmpty(salonName) ? (object)DBNull.Value : salonName);
                    cmd.Parameters.AddWithValue("@serv", string.IsNullOrEmpty(serviceName) ? (object)DBNull.Value : serviceName);
                    cmd.Parameters.AddWithValue("@amt", amount);
                    cmd.Parameters.AddWithValue("@pmethod", string.IsNullOrEmpty(paymentMethod) ? "Cash" : paymentMethod);
                    cmd.Parameters.AddWithValue("@status", string.IsNullOrEmpty(status) ? "Completed" : status);
                    con.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool UpdatePaymentStatus(int paymentId, string status)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("UPDATE Payments SET Status=@status WHERE PaymentId=@id", con))
            {
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@id", paymentId);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool DeletePayment(int paymentId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Payments WHERE PaymentId = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", paymentId);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static DataTable SearchPayments(string keyword)
        {
            DataTable dt = new DataTable();
            string query = "SELECT PaymentId, TransactionId, BookingId, UserId, CustomerName, CustomerEmail, SalonName, ServiceName, Amount, PaymentMethod, PaymentDate, Status FROM Payments " +
                           "WHERE TransactionId LIKE @kw OR CustomerName LIKE @kw OR CustomerEmail LIKE @kw OR SalonName LIKE @kw OR ServiceName LIKE @kw OR PaymentMethod LIKE @kw " +
                           "ORDER BY PaymentDate DESC";
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                con.Open();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }
    }
}