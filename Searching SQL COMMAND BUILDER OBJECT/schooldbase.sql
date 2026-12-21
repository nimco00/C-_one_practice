CREATE DATABASE SCHOOLDB;
USE SCHOOLDB;

CREATE TABLE students
(
    std INT PRIMARY KEY IDENTITY(1,1),
    fullname VARCHAR(100),
    dada VARCHAR(20),
    telephone VARCHAR(20)
);
GO

INSERT INTO students (fullname, dada, telephone)
VALUES
('Naima Ahmed', 'FeMale', '0616749087'),
('Amina Hassan', 'Female', '0612345679');
SELECT * FROM students;