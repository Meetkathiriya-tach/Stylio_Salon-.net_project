-- =============================================
-- Stylio Salon - Database Schema & Setup Script
-- Tables: Users, Salon, Booking
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE [dbo].[Users] (
        [UserId]       INT            IDENTITY (1, 1) NOT NULL,
        [Name]         NVARCHAR (200) NOT NULL,
        [Email]        NVARCHAR (200) NOT NULL,
        [MobileNumber] NVARCHAR (50)  NULL,
        [Password]     NVARCHAR (200) NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([UserId] ASC)
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Salon')
BEGIN
    CREATE TABLE [dbo].[Salon] (
        [SalonId]          INT            IDENTITY (1, 1) NOT NULL,
        [OwnerName]        NVARCHAR (200) NULL,
        [PhoneNumber]      NVARCHAR (50)  NULL,
        [Email]            NVARCHAR (200) NULL,
        [SalonDescription] NVARCHAR (MAX) NULL,
        [Address]          NVARCHAR (500) NULL,
        [OpeningHour]      NVARCHAR (200) NULL,
        [SalonImage]       NVARCHAR (500) NULL,
        [SalonName]        NVARCHAR (200) NOT NULL,
        CONSTRAINT [PK_Salon] PRIMARY KEY CLUSTERED ([SalonId] ASC)
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Booking')
BEGIN
    CREATE TABLE [dbo].[Booking] (
        [BookingId]   INT             IDENTITY (1, 1) NOT NULL,
        [UserId]      INT             NOT NULL,
        [SalonId]     INT             NOT NULL,
        [Services]    NVARCHAR (500)  NOT NULL,
        [BookingDate] DATE            NOT NULL,
        [BookingTime] TIME (7)        NOT NULL,
        [TotalAmount] DECIMAL (18, 2) NOT NULL,
        CONSTRAINT [PK_Booking] PRIMARY KEY CLUSTERED ([BookingId] ASC),
        CONSTRAINT [FK_Booking_Users] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([UserId]),
        CONSTRAINT [FK_Booking_Salon] FOREIGN KEY ([SalonId]) REFERENCES [dbo].[Salon] ([SalonId])
    );
END
GO

-- Seed Default Users
SET IDENTITY_INSERT [dbo].[Users] ON;
IF NOT EXISTS (SELECT 1 FROM [dbo].[Users] WHERE [Email] = 'admin@stylio.com')
    INSERT INTO [dbo].[Users] ([UserId], [Name], [Email], [MobileNumber], [Password]) VALUES (2, 'Stylio Admin', 'admin@stylio.com', '9876543210', 'admin123');
IF NOT EXISTS (SELECT 1 FROM [dbo].[Users] WHERE [Email] = 'viraj@gmail.com')
    INSERT INTO [dbo].[Users] ([UserId], [Name], [Email], [MobileNumber], [Password]) VALUES (1, 'Viraj Vaja', 'viraj@gmail.com', '9876543210', '123456');
IF NOT EXISTS (SELECT 1 FROM [dbo].[Users] WHERE [Email] = 'virajvaja82@gmail.com')
    INSERT INTO [dbo].[Users] ([UserId], [Name], [Email], [MobileNumber], [Password]) VALUES (4, 'Aarav Mehta', 'virajvaja82@gmail.com', '9876543210', '123456');
IF NOT EXISTS (SELECT 1 FROM [dbo].[Users] WHERE [Email] = 'virajvaja2@gmail.com')
    INSERT INTO [dbo].[Users] ([UserId], [Name], [Email], [MobileNumber], [Password]) VALUES (7, 'Karan Joshi', 'virajvaja2@gmail.com', '9724020200', 'viraj12');
IF NOT EXISTS (SELECT 1 FROM [dbo].[Users] WHERE [Email] = 'khush@gmail.com')
    INSERT INTO [dbo].[Users] ([UserId], [Name], [Email], [MobileNumber], [Password]) VALUES (8, 'Khush Patel', 'khush@gmail.com', '9825011111', '123456');
IF NOT EXISTS (SELECT 1 FROM [dbo].[Users] WHERE [Email] = 'meet@gmail.com')
    INSERT INTO [dbo].[Users] ([UserId], [Name], [Email], [MobileNumber], [Password]) VALUES (9, 'Meet Patel', 'meet@gmail.com', '9825022222', '123456');
IF NOT EXISTS (SELECT 1 FROM [dbo].[Users] WHERE [Email] = 'rohan@gmail.com')
    INSERT INTO [dbo].[Users] ([UserId], [Name], [Email], [MobileNumber], [Password]) VALUES (10, 'Rohan Mehta', 'rohan@gmail.com', '9825033333', '123456');
IF NOT EXISTS (SELECT 1 FROM [dbo].[Users] WHERE [Email] = 'aman@gmail.com')
    INSERT INTO [dbo].[Users] ([UserId], [Name], [Email], [MobileNumber], [Password]) VALUES (11, 'Aman Shah', 'aman@gmail.com', '9825044444', '123456');
IF NOT EXISTS (SELECT 1 FROM [dbo].[Users] WHERE [Email] = 'dev@gmail.com')
    INSERT INTO [dbo].[Users] ([UserId], [Name], [Email], [MobileNumber], [Password]) VALUES (12, 'Dev Patel', 'dev@gmail.com', '9825055555', '123456');
SET IDENTITY_INSERT [dbo].[Users] OFF;
GO

-- Seed Default Salons
SET IDENTITY_INSERT [dbo].[Salon] ON;
IF NOT EXISTS (SELECT 1 FROM [dbo].[Salon] WHERE [SalonId] = 1)
    INSERT INTO [dbo].[Salon] ([SalonId], [OwnerName], [PhoneNumber], [Email], [SalonDescription], [Address], [OpeningHour], [SalonImage], [SalonName])
    VALUES (1, 'Rajesh Sharma', '+91 98765 43210', 'stylio@gmail.com', 'Premium grooming and hair care salon.', 'Rajkot, Gujarat', '09:00 AM - 09:00 PM', 'salon_stylio.png', 'Stylio Men''s Salon');
IF NOT EXISTS (SELECT 1 FROM [dbo].[Salon] WHERE [SalonId] = 2)
    INSERT INTO [dbo].[Salon] ([SalonId], [OwnerName], [PhoneNumber], [Email], [SalonDescription], [Address], [OpeningHour], [SalonImage], [SalonName])
    VALUES (2, 'Priya Patel', '+91 98765 43211', 'maemane@gmail.com', 'Luxury unisex hair and beauty lounge.', 'Ahmedabad, Gujarat', '10:00 AM - 08:00 PM', 'salon_maemane.png', 'The Mae Mane Salon');
IF NOT EXISTS (SELECT 1 FROM [dbo].[Salon] WHERE [SalonId] = 3)
    INSERT INTO [dbo].[Salon] ([SalonId], [OwnerName], [PhoneNumber], [Email], [SalonDescription], [Address], [OpeningHour], [SalonImage], [SalonName])
    VALUES (3, 'Amit Verma', '+91 98765 43212', 'hairstudio@gmail.com', 'Modern styling and trend haircuts.', 'Surat, Gujarat', '09:30 AM - 09:00 PM', 'salon_hairstudio.png', 'The Hair Studio');
IF NOT EXISTS (SELECT 1 FROM [dbo].[Salon] WHERE [SalonId] = 4)
    INSERT INTO [dbo].[Salon] ([SalonId], [OwnerName], [PhoneNumber], [Email], [SalonDescription], [Address], [OpeningHour], [SalonImage], [SalonName])
    VALUES (4, 'Karan Joshi', '+91 98765 43213', 'royalcrown@gmail.com', 'Royal grooming, hair spa and beard styling.', 'Kalawad Road, Rajkot', '09:00 AM - 09:00 PM', 'salon_stylio_v2.png', 'Royal Crown Salon');
IF NOT EXISTS (SELECT 1 FROM [dbo].[Salon] WHERE [SalonId] = 5)
    INSERT INTO [dbo].[Salon] ([SalonId], [OwnerName], [PhoneNumber], [Email], [SalonDescription], [Address], [OpeningHour], [SalonImage], [SalonName])
    VALUES (5, 'Neha Desai', '+91 98765 43214', 'urbanlooks@gmail.com', 'Unisex hair coloring, facials and styling.', 'Navrangpura, Ahmedabad', '10:00 AM - 08:30 PM', 'salon_maemane_v2.png', 'Urban Looks Studio');
IF NOT EXISTS (SELECT 1 FROM [dbo].[Salon] WHERE [SalonId] = 6)
    INSERT INTO [dbo].[Salon] ([SalonId], [OwnerName], [PhoneNumber], [Email], [SalonDescription], [Address], [OpeningHour], [SalonImage], [SalonName])
    VALUES (6, 'Sahil Parmar', '+91 98765 43215', 'velvettouch@gmail.com', 'Luxury haircuts, D-Tan and facial care.', 'Adajan, Surat', '09:30 AM - 09:00 PM', 'SalonScreen/salon3.png', 'Velvet Touch Salon');
SET IDENTITY_INSERT [dbo].[Salon] OFF;
GO

-- Seed Sample Bookings (Upcoming and Past)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Booking])
BEGIN
    INSERT INTO [dbo].[Booking] ([UserId], [SalonId], [Services], [BookingDate], [BookingTime], [TotalAmount])
    VALUES 
        (1, 1, 'Hair Cut', DATEADD(day, 5, CAST(GETDATE() AS DATE)), '16:30:00', 176.00),
        (1, 2, 'Beard Styling', DATEADD(day, 8, CAST(GETDATE() AS DATE)), '11:30:00', 117.00),
        (1, 1, 'Hair Cut', DATEADD(day, -10, CAST(GETDATE() AS DATE)), '16:30:00', 176.00),
        (1, 2, 'Beard Styling', DATEADD(day, -20, CAST(GETDATE() AS DATE)), '11:30:00', 117.00);
END
GO

-- =============================================
-- Services Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Services')
BEGIN
    CREATE TABLE [dbo].[Services] (
        [ServiceId]   INT            IDENTITY (1, 1) NOT NULL,
        [SalonId]     INT            NULL,
        [ServiceName] NVARCHAR (200) NOT NULL,
        [Category]    NVARCHAR (100) NOT NULL,
        [Price]       DECIMAL (18, 2) NOT NULL,
        [Duration]    NVARCHAR (50)  NULL,
        [Description] NVARCHAR (MAX) NULL,
        [IconUrl]     NVARCHAR (500) NULL,
        [Status]      NVARCHAR (50)  DEFAULT ('Active') NOT NULL,
        CONSTRAINT [PK_Services] PRIMARY KEY CLUSTERED ([ServiceId] ASC),
        CONSTRAINT [FK_Services_Salon] FOREIGN KEY ([SalonId]) REFERENCES [dbo].[Salon] ([SalonId]) ON DELETE SET NULL
    );
END
GO

-- Seed Sample Services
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
GO

-- =============================================
-- Reviews Table
-- =============================================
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
GO

-- Seed Sample Reviews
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
GO

-- =============================================
-- Payments Table
-- =============================================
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
GO

-- Seed Sample Payments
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
GO
