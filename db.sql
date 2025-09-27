-- Create Profession table
CREATE TABLE Profession (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    LimitPerWeek DECIMAL(10,2) NOT NULL
);
GO

CREATE TABLE "User" (
	Id INT PRIMARY KEY IDENTITY(1,1),
	FullName NVARCHAR(100) NOT NULL,
	Username NVARCHAR(50) NOT NULL,
	Password NVARCHAR(100) NOT NULL 
);
GO

-- Create Customer table
CREATE TABLE Customer (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    ProfessionId INT NOT NULL,
    FOREIGN KEY (ProfessionId) REFERENCES Profession(Id) on delete cascade
);
GO

-- Create Car table
CREATE TABLE Car (
    CustomerId INT NOT NULL,
    VinNumber NVARCHAR(50) PRIMARY KEY,
    FOREIGN KEY (CustomerId) REFERENCES Customer(Id) on delete cascade
);
GO

-- Create Gasoline_History table
CREATE TABLE Gasoline_History (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Quantity DECIMAL(10,2) NOT NULL,
    CustomerId INT NOT NULL,
    FillDate DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (CustomerId) REFERENCES Customer(Id) on delete cascade
);
GO

-- Insert sample professions
INSERT INTO Profession (Name, LimitPerWeek) VALUES
('Emergency Medical Responder', 100.00),
('Teacher', 40.00),
('Other', 20.00)
GO

-- Insert sample customers
INSERT INTO Customer (Name, ProfessionId) VALUES
('John Smith', 1),
('Sarah Johnson', 2),
('Mike Brown', 3),
('Emily Davis', 3);
GO

-- Insert sample cars
INSERT INTO Car (CustomerId, VinNumber) VALUES
(1, 'JM1BL1SF0A1234567'),
(2, '2HNYD2H30CH567890'),
(3, '1G1JC6SH6C4123456'),
(4, 'WAUZZZ8T9BA012345');
GO

-- Insert some gasoline history
INSERT INTO Gasoline_History (Quantity, CustomerId, FillDate) VALUES
(20.00, 1, DATEADD(DAY, -2, GETDATE())),
(8.00, 1, DATEADD(DAY, -1, GETDATE())),
(15.00, 2, DATEADD(DAY, -1, GETDATE())),
(30.00, 3, DATEADD(DAY, -3, GETDATE())),
(10.00, 4, GETDATE());
GO

INSERT INTO "User" (FullName, Username, Password) VALUES
('Admin', 'admin', '123456');


select Customer.name, Profession.Name, Car.VinNumber from Customer join Profession on Customer.ProfessionId = Profession.Id join Car on Car.CustomerId = Customer.Id;

select Customer.Name, Quantity, FillDate from Gasoline_History join Customer on Customer.id = Gasoline_History.CustomerId;

select sum(quantity) from Gasoline_History where CustomerId = 1;

select sum(quantity), CustomerId from Gasoline_History where FillDate >= '2025-05-08' group by CustomerId;

