CREATE DATABASE ShoesShop;
GO

USE ShoesShop;
GO

CREATE TABLE Users (
    Id INT PRIMARY KEY,
    Login NVARCHAR(50),
    Password NVARCHAR(50),
    RoleId INT,
    FullName NVARCHAR(100)
);

CREATE TABLE Products (
    Art NVARCHAR(20) PRIMARY KEY,
    Name NVARCHAR(100),
    Price DECIMAL(10,2) CHECK (Price >= 0),
    Quantity INT CHECK (Quantity >= 0)
);

CREATE TABLE Orders (
    Id INT PRIMARY KEY,
    ProductArt NVARCHAR(20) FOREIGN KEY REFERENCES Products(Art),
    Quantity INT
);

INSERT INTO Users VALUES (1, 'admin', 'admin', 1, 'Администратор');
INSERT INTO Users VALUES (2, 'user', 'user', 2, 'Иван Петров');

INSERT INTO Products VALUES ('ART001', 'Ботинки женские', 4990, 10);
INSERT INTO Products VALUES ('ART002', 'Туфли мужские', 3244, 15);
INSERT INTO Products VALUES ('ART003', 'Кроссовки', 2700, 8);

INSERT INTO Orders VALUES (1, 'ART001', 2);
INSERT INTO Orders VALUES (2, 'ART002', 1);
INSERT INTO Orders VALUES (3, 'ART003', 3);