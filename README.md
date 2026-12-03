# Stylio Salon -- Database Setup

This README documents only the database schema and sample data defined
in the Stylio Salon SQL setup script.

## Database Tables

The script creates the following six tables in the `dbo` schema if they
do not already exist.

### 1. Users

Stores user account details.

  Column           Data type             Null allowed
  ---------------- --------------------- --------------
  `UserId`         `INT IDENTITY(1,1)`   No
  `Name`           `NVARCHAR(200)`       No
  `Email`          `NVARCHAR(200)`       No
  `MobileNumber`   `NVARCHAR(50)`        Yes
  `Password`       `NVARCHAR(200)`       No

Primary key: `UserId`.

### 2. Salon

Stores salon information.

  Column               Data type             Null allowed
  -------------------- --------------------- --------------
  `SalonId`            `INT IDENTITY(1,1)`   No
  `OwnerName`          `NVARCHAR(200)`       Yes
  `PhoneNumber`        `NVARCHAR(50)`        Yes
  `Email`              `NVARCHAR(200)`       Yes
  `SalonDescription`   `NVARCHAR(MAX)`       Yes
  `Address`            `NVARCHAR(500)`       Yes
  `OpeningHour`        `NVARCHAR(200)`       Yes
  `SalonImage`         `NVARCHAR(500)`       Yes
  `SalonName`          `NVARCHAR(200)`       No

Primary key: `SalonId`.

### 3. Booking

Stores salon appointment details.

  Column          Data type             Null allowed
  --------------- --------------------- --------------
  `BookingId`     `INT IDENTITY(1,1)`   No
  `UserId`        `INT`                 No
  `SalonId`       `INT`                 No
  `Services`      `NVARCHAR(500)`       No
  `BookingDate`   `DATE`                No
  `BookingTime`   `TIME(7)`             No
  `TotalAmount`   `DECIMAL(18,2)`       No

Primary key: `BookingId`.

Foreign keys: - `UserId` references `Users(UserId)`. - `SalonId`
references `Salon(SalonId)`.

### 4. Services

Stores services offered by salons.

  Column          Data type             Null allowed
  --------------- --------------------- -------------------------
  `ServiceId`     `INT IDENTITY(1,1)`   No
  `SalonId`       `INT`                 Yes
  `ServiceName`   `NVARCHAR(200)`       No
  `Category`      `NVARCHAR(100)`       No
  `Price`         `DECIMAL(18,2)`       No
  `Duration`      `NVARCHAR(50)`        Yes
  `Description`   `NVARCHAR(MAX)`       Yes
  `IconUrl`       `NVARCHAR(500)`       Yes
  `Status`        `NVARCHAR(50)`        No; default is `Active`

Primary key: `ServiceId`.

Foreign key: `SalonId` references `Salon(SalonId)` with
`ON DELETE SET NULL`.

### 5. Reviews

Stores customer reviews.

  Column           Data type             Null allowed
  ---------------- --------------------- ----------------------------
  `ReviewId`       `INT IDENTITY(1,1)`   No
  `UserId`         `INT`                 Yes
  `SalonId`        `INT`                 Yes
  `CustomerName`   `NVARCHAR(200)`       No
  `SalonName`      `NVARCHAR(200)`       Yes
  `Rating`         `INT`                 No
  `Comment`        `NVARCHAR(MAX)`       No
  `ReviewDate`     `DATETIME`            No; default is `GETDATE()`
  `Status`         `NVARCHAR(50)`        No; default is `Approved`

Primary key: `ReviewId`.

### 6. Payments

Stores payment transaction details.

  Column            Data type             Null allowed
  ----------------- --------------------- ----------------------------
  `PaymentId`       `INT IDENTITY(1,1)`   No
  `TransactionId`   `NVARCHAR(100)`       No
  `BookingId`       `INT`                 Yes
  `UserId`          `INT`                 Yes
  `CustomerName`    `NVARCHAR(200)`       No
  `CustomerEmail`   `NVARCHAR(200)`       Yes
  `SalonName`       `NVARCHAR(200)`       Yes
  `ServiceName`     `NVARCHAR(200)`       Yes
  `Amount`          `DECIMAL(18,2)`       No
  `PaymentMethod`   `NVARCHAR(100)`       No
  `PaymentDate`     `DATETIME`            No; default is `GETDATE()`
  `Status`          `NVARCHAR(50)`        No; default is `Completed`

Primary key: `PaymentId`.

## Relationships Defined in the Script

-   `Booking.UserId` → `Users.UserId`
-   `Booking.SalonId` → `Salon.SalonId`
-   `Services.SalonId` → `Salon.SalonId` (`ON DELETE SET NULL`)

The script does not define foreign-key constraints for the `UserId`,
`SalonId`, or `BookingId` columns in the `Reviews` and `Payments`
tables.

## Sample Data Inserted

The script inserts sample records using existence checks.

### Users

  Name           Email
  -------------- -------------------------
  Stylio Admin   `admin@stylio.com`
  Viraj Vaja     `viraj@gmail.com`
  Viraj Vaja     `virajvaja82@gmail.com`
  Viraj Vaja     `virajvaja2@gmail.com`

### Salons

  Salon name           Owner           Address
  -------------------- --------------- --------------------
  Stylio Men's Salon   Rajesh Sharma   Rajkot, Gujarat
  The Mae Mane Salon   Priya Patel     Ahmedabad, Gujarat
  The Hair Studio      Amit Verma      Surat, Gujarat

### Services

  Service         Category      Price Duration
  --------------- ---------- -------- ----------
  Hair Cut        Hair         149.00 30 Min
  Beard Trim      Beard         99.00 20 Min
  Hair Color      Color        500.00 60 Min
  Facial          Skin         600.00 45 Min
  Hair Spa        Hair         299.00 60 Min
  D-Tan Therapy   Skin         350.00 30 Min

### Bookings

The script inserts four sample bookings when the `Booking` table is
empty: two future bookings and two past bookings. Their dates are
calculated relative to the date the script runs.

### Reviews

The script inserts five sample customer reviews when the `Reviews` table
is empty.

### Payments

The script inserts five sample payment records when the `Payments` table
is empty.



## Note

The sample user records in the supplied SQL script contain plain-text
password values. These are sample values from the script and should not
be used as a secure password-storage method in a real application.
