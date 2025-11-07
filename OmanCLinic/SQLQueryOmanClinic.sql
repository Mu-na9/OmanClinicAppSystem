CREATE DATABASE  OmanClinicAppointmentSystemDB;
USE OmanClinicAppointmentSystemDB; 

CREATE TABLE Patients (
    pationtID NVARCHAR(20) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    PhoneNumber NVARCHAR(20) NOT NULL
    );

CREATE TABLE Doctors (
    Name NVARCHAR(100) PRIMARY KEY,
    Specialty NVARCHAR(50) NOT NULL, 
    PhoneNumber NVARCHAR(20) NOT NULL
    );

CREATE TABLE Appointments (
    AppID INT IDENTITY(1,1) PRIMARY KEY,
    PatientID NVARCHAR(20) NOT NULL,
    DoctorName NVARCHAR(100) NOT NULL,
    AppointmentDate DATE NOT NULL, 
  
    FOREIGN KEY (PatientID) REFERENCES Patients(pationtID) ON DELETE CASCADE, 
    FOREIGN KEY (DoctorName) REFERENCES Doctors(Name) ON DELETE CASCADE, 
   );

   ALTER TABLE Appointments
   ADD CONSTRAINT UniqueDoctorDate UNIQUE (DoctorName, AppointmentDate);



