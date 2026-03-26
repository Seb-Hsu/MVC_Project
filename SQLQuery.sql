CREATE TABLE Person( 
PersonID INT PRIMARY KEY IDENTITY (1,1), 
FirstName VARCHAR(50) NOT NULL, 
LastName VARCHAR(50) NOT NULL, 
PhoneNumber VARCHAR(20) 
);

CREATE TABLE Address( 
AddressID INT PRIMARY KEY IDENTITY (1,1), 
PersonID INT NOT NULL, 
StreetNumber VARCHAR(10) NOT NULL, 
StreetName VARCHAR(100) NOT NULL, 
Suburb VARCHAR(100) NOT NULL,
Postcode VARCHAR(10) NOT NULL,
State VARCHAR(50) NOT NULL, 
FOREIGN KEY (PersonID) REFERENCES Person(PersonID) 
);

CREATE TABLE Student( 
StudentID INT PRIMARY KEY IDENTITY (1,1), 
PersonID INT NOT NULL, 
Program VARCHAR(100),
DateRegistered DATE NOT NULL,
FOREIGN KEY (PersonID) REFERENCES Person(PersonID) 
);

CREATE TABLE Subject( 
SubjectID INT PRIMARY KEY IDENTITY (1,1), 
SubjectCode VARCHAR(20) NOT NULL, 
SubjectName VARCHAR(100) NOT NULL, 
Cost DECIMAL(10, 2) NOT NULL 
);

CREATE TABLE Enrolment( 
EnrolmentID INT PRIMARY KEY IDENTITY (1,1), 
StudentID INT NOT NULL, 
SubjectID INT NOT NULL, 
DateEnrolled DATE NOT NULL, 
Grade VARCHAR(5), 
Semester VARCHAR(20) NOT NULL, 
FOREIGN KEY (StudentID) REFERENCES Student(StudentID), 
FOREIGN KEY (SubjectID) REFERENCES Subject(SubjectID) 
);


INSERT INTO Person (FirstName, LastName, PhoneNumber) VALUES
('Sebastian', 'Hsu', '0400000001'),
('Emily', 'Clark', '0400000002'),
('James', 'Turner', '0400000003'),
('Olivia', 'Wong', '0400000004'),
('Michael', 'Brown', '0400000005'),
('Sarah', 'Johnson', '0400000006'),
('Daniel', 'Lee', '0400000007'),
('Ava', 'Martin', '0400000008'),
('William', 'Davis', '0400000009'),
('Chloe', 'Taylor', '0400000010');

INSERT INTO Address (PersonID, StreetNumber, StreetName, Suburb, Postcode, State) VALUES
(1, '1', 'Main St', 'Adelaide', '5000', 'SA'),
(2, '22', 'King St', 'Adelaide', '5000', 'SA'),
(3, '15', 'Queen St', 'Adelaide', '5000', 'SA'),
(4, '8', 'Park Rd', 'Adelaide', '5000', 'SA'),
(5, '19', 'River Rd', 'Adelaide', '5000', 'SA'),
(6, '6', 'Hill St', 'Adelaide', '5000', 'SA'),
(7, '7', 'Lake Rd', 'Adelaide', '5000', 'SA'),
(8, '12', 'Forest Dr', 'Adelaide', '5000', 'SA'),
(9, '9', 'Beach Rd', 'Adelaide', '5000', 'SA'),
(10, '10', 'Sunset Blvd', 'Adelaide', '5000', 'SA');

INSERT INTO Student (PersonID, Program, DateRegistered) VALUES
(1, 'Diploma of Software Development', '2025-01-10'),
(2, 'Diploma of Software Development', '2025-01-11'),
(3, 'Certificate IV in Programming', '2025-01-12'),
(4, 'Certificate IV in Programming', '2025-01-13'),
(5, 'Diploma of Networking', '2025-01-14'),
(6, 'Diploma of Software Development', '2025-01-15'),
(7, 'Certificate IV in Programming', '2025-01-16'),
(8, 'Diploma of Networking', '2025-01-17'),
(9, 'Diploma of Software Development', '2025-01-18'),
(10, 'Diploma of Networking', '2025-01-19');

INSERT INTO Subject (SubjectCode, SubjectName, Cost) VALUES
('ICT101', 'Intro to Programming', 450.00),
('ICT102', 'Database Fundamentals', 500.00),
('ICT103', 'Web Development', 550.00),
('ICT104', 'Networking Essentials', 600.00),
('ICT105', 'Systems Analysis', 520.00);

INSERT INTO Enrolment (StudentID, SubjectID, DateEnrolled, Grade, Semester) VALUES
(1, 1, '2025-02-01', 'HD', 'S1'),
(1, 2, '2025-02-01', 'C', 'S1'),

(2, 1, '2025-02-03', 'P', 'S1'),
(2, 3, '2025-02-03', 'C', 'S1'),

(3, 2, '2025-02-05', 'D', 'S1'),
(3, 4, '2025-02-05', 'P', 'S1'),

(4, 1, '2025-02-02', 'C', 'S1'),
(4, 5, '2025-02-02', 'P', 'S1'),

(5, 3, '2025-02-04', 'HD', 'S1'),
(5, 4, '2025-02-04', 'C', 'S1');


