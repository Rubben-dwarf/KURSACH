CREATE DATABASE CuratorDB;
USE CuratorDB;

CREATE TABLE Curators (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100)
);

CREATE TABLE Groups (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(50),
    CuratorId INT FOREIGN KEY REFERENCES Curators(Id)
);

CREATE TABLE Students (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100),
    GroupId INT FOREIGN KEY REFERENCES Groups(Id),
    Attendance INT,
    AvgGrade FLOAT
);

INSERT INTO Curators (FullName)
VALUES (N'Иванов И.И.'), (N'Петров П.П.');

INSERT INTO Groups (Name, CuratorId)
VALUES (N'ИС-21', 1), (N'ИС-22', 2);

INSERT INTO Students (FullName, GroupId, Attendance, AvgGrade)
VALUES 
(N'Студент 1', 1, 90, 4.2),
(N'Студент 2', 1, 80, 3.8),
(N'Студент 3', 2, 85, 4.0),
(N'Студент 4', 2, 75, 3.7);