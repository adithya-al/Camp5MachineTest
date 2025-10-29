-- Create Database
CREATE DATABASE StudentRecordDB25;
GO

USE StudentRecordDB25;
GO

-- Create Tables
CREATE TABLE Roles (
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    RoleName VARCHAR(30) NOT NULL UNIQUE
);
GO

CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username VARCHAR(30) NOT NULL UNIQUE,
    Password VARCHAR(100) NOT NULL,
    RoleId INT NOT NULL,
    IsActive BIT DEFAULT 1
);
GO

CREATE TABLE Students (
    StudentId INT IDENTITY(1,1) PRIMARY KEY,
    RollNumber INT UNIQUE,
    UserId INT NULL,
    Name VARCHAR(30) NOT NULL,
    Maths INT CHECK (Maths BETWEEN 1 AND 100),
    Physics INT CHECK (Physics BETWEEN 1 AND 100),
    Chemistry INT CHECK (Chemistry BETWEEN 1 AND 100),
    English INT CHECK (English BETWEEN 1 AND 100),
    Programming INT CHECK (Programming BETWEEN 1 AND 100),
    IsActive BIT DEFAULT 1
);
GO

-- Add Foreign Keys
ALTER TABLE Users
ADD CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES Roles(RoleId);
GO

ALTER TABLE Students
ADD CONSTRAINT FK_Students_Users FOREIGN KEY (UserId) REFERENCES Users(UserId);
GO

-- Create Stored Procedures
CREATE PROCEDURE sp_AddRole
    @RoleName VARCHAR(30)
AS
BEGIN
    INSERT INTO Roles (RoleName) VALUES (@RoleName);
END;
GO

CREATE PROCEDURE sp_AddUser
    @Username VARCHAR(30),
    @Password VARCHAR(50),
    @RoleId INT
AS
BEGIN
    INSERT INTO Users (Username, Password, RoleId) VALUES (@Username, @Password, @RoleId);
END;
GO

CREATE PROCEDURE sp_AddStudent
    @UserId INT,
    @RollNumber INT,
    @Name VARCHAR(30),
    @Maths INT,
    @Physics INT,
    @Chemistry INT,
    @English INT,
    @Programming INT
AS
BEGIN
    INSERT INTO Students (UserId, RollNumber, Name, Maths, Physics, Chemistry, English, Programming)
    VALUES (@UserId, @RollNumber, @Name, @Maths, @Physics, @Chemistry, @English, @Programming);
END;
GO

CREATE PROCEDURE sp_GetAllStudents
AS
BEGIN
    SELECT S.StudentId, S.RollNumber, S.Name, S.Maths, S.Physics, S.Chemistry, S.English, S.Programming
    FROM Students S
    WHERE S.IsActive = 1
    ORDER BY S.RollNumber;
END;
GO

CREATE PROCEDURE sp_UpdateStudentMarks
    @StudentId INT,
    @Maths INT,
    @Physics INT,
    @Chemistry INT,
    @English INT,
    @Programming INT
AS
BEGIN
    UPDATE Students
    SET Maths = @Maths, Physics = @Physics, Chemistry = @Chemistry, English = @English, Programming = @Programming
    WHERE StudentId = @StudentId AND IsActive = 1;
END;
GO

CREATE PROCEDURE sp_DeleteStudent
    @StudentId INT
AS
BEGIN
    UPDATE Students SET IsActive = 0 WHERE StudentId = @StudentId;
END;
GO

CREATE PROCEDURE sp_AuthenticateUser
    @Username VARCHAR(30),
    @Password VARCHAR(100)
AS
BEGIN
    SELECT U.UserId, U.Username, R.RoleName
    FROM Users U
    INNER JOIN Roles R ON U.RoleId = R.RoleId
    WHERE U.Username = @Username AND U.Password = @Password AND U.IsActive = 1;
END;
GO

CREATE PROCEDURE sp_GetStudentByRollNumber
    @RollNumber INT
AS
BEGIN
    SELECT S.StudentId, S.RollNumber, S.Name, S.Maths, S.Physics, S.Chemistry, S.English, S.Programming
    FROM Students S
    WHERE S.RollNumber = @RollNumber AND S.IsActive = 1;
END;
GO

CREATE PROCEDURE sp_GetStudentByUserId
    @UserId INT
AS
BEGIN
    SELECT S.StudentId, S.RollNumber, S.Name, S.Maths, S.Physics, S.Chemistry, S.English, S.Programming
    FROM Students S
    WHERE S.UserId = @UserId AND S.IsActive = 1;
END;
GO

-- Insert Default Data
INSERT INTO Roles (RoleName) VALUES ('Invigilator');
INSERT INTO Roles (RoleName) VALUES ('Student');
INSERT INTO Roles (RoleName) VALUES ('Admin');
GO

INSERT INTO Users (Username, Password, RoleId, IsActive) VALUES ('admin', 'admin123', 3, 1);
INSERT INTO Users (Username, Password, RoleId, IsActive) VALUES ('invigilator', 'password123', 1, 1);
INSERT INTO Users (Username, Password, RoleId, IsActive) VALUES ('student1', 'student123', 2, 1);
INSERT INTO Users (Username, Password, RoleId, IsActive) VALUES ('student2', 'student123', 2, 1);
GO


-- Verify Data
SELECT 'Roles' AS TableName, RoleId, RoleName FROM Roles;
SELECT 'Users' AS TableName, UserId, Username, RoleId, IsActive FROM Users;
SELECT 'Students' AS TableName, StudentId, RollNumber, Name, Maths, Physics, Chemistry, English, Programming FROM Students;
GO

select *from Users;