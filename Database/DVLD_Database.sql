IF DB_ID('DVLD') IS NULL
    CREATE DATABASE DVLD;
GO

USE DVLD;
GO

CREATE TABLE Countries (
    CountryID   INT IDENTITY(1,1) PRIMARY KEY,
    CountryName NVARCHAR(50) NOT NULL
);

CREATE TABLE People (
    PersonID             INT IDENTITY(1,1) PRIMARY KEY,
    NationalNo           NVARCHAR(20)  NOT NULL UNIQUE,
    FirstName            NVARCHAR(20)  NOT NULL,
    SecondName           NVARCHAR(20)  NOT NULL,
    ThirdName            NVARCHAR(20)  NULL,
    LastName             NVARCHAR(20)  NOT NULL,
    DateOfBirth          DATETIME      NOT NULL,
    Gendor               TINYINT       NOT NULL,
    Address              NVARCHAR(500) NOT NULL,
    Phone                NVARCHAR(20)  NOT NULL,
    Email                NVARCHAR(50)  NULL,
    NationalityCountryID INT           NOT NULL REFERENCES Countries(CountryID),
    ImagePath            NVARCHAR(250) NULL
);

CREATE TABLE Users (
    UserID   INT IDENTITY(1,1) PRIMARY KEY,
    PersonID INT           NOT NULL UNIQUE REFERENCES People(PersonID),
    UserName NVARCHAR(20)  NOT NULL UNIQUE,
    Password NVARCHAR(20)  NOT NULL,
    IsActive BIT           NOT NULL
);

CREATE TABLE ApplicationTypes (
    ApplicationTypeID    INT IDENTITY(1,1) PRIMARY KEY,
    ApplicationTypeTitle NVARCHAR(150) NOT NULL,
    ApplicationFees      SMALLMONEY    NOT NULL
);

CREATE TABLE Applications (
    ApplicationID     INT IDENTITY(1,1) PRIMARY KEY,
    ApplicantPersonID INT        NOT NULL REFERENCES People(PersonID),
    ApplicationDate   DATETIME   NOT NULL,
    ApplicationTypeID INT        NOT NULL REFERENCES ApplicationTypes(ApplicationTypeID),
    ApplicationStatus TINYINT    NOT NULL,
    LastStatusDate    DATETIME   NOT NULL,
    PaidFees          SMALLMONEY NOT NULL,
    CreatedByUserID   INT        NOT NULL REFERENCES Users(UserID)
);

CREATE TABLE LicenseClasses (
    LicenseClassID        INT IDENTITY(1,1) PRIMARY KEY,
    ClassName             NVARCHAR(50)  NOT NULL,
    ClassDescription      NVARCHAR(500) NOT NULL,
    MinimumAllowedAge     TINYINT       NOT NULL,
    DefaultValidityLength TINYINT       NOT NULL,
    ClassFees             SMALLMONEY    NOT NULL
);

CREATE TABLE LocalDrivingLicenseApplications (
    LocalDrivingLicenseApplicationID INT IDENTITY(1,1) PRIMARY KEY,
    ApplicationID                    INT NOT NULL REFERENCES Applications(ApplicationID),
    LicenseClassID                   INT NOT NULL REFERENCES LicenseClasses(LicenseClassID)
);

CREATE TABLE TestTypes (
    TestTypeID          INT IDENTITY(1,1) PRIMARY KEY,
    TestTypeTitle       NVARCHAR(100) NOT NULL,
    TestTypeDescription NVARCHAR(500) NOT NULL,
    TestTypeFees        SMALLMONEY    NOT NULL
);

CREATE TABLE TestAppointments (
    TestAppointmentID                INT IDENTITY(1,1) PRIMARY KEY,
    TestTypeID                       INT        NOT NULL REFERENCES TestTypes(TestTypeID),
    LocalDrivingLicenseApplicationID INT        NOT NULL REFERENCES LocalDrivingLicenseApplications(LocalDrivingLicenseApplicationID),
    AppointmentDate                  DATETIME   NOT NULL,
    PaidFees                         SMALLMONEY NOT NULL,
    CreatedByUserID                  INT        NOT NULL REFERENCES Users(UserID),
    IsLocked                         BIT        NOT NULL,
    RetakeTestApplicationID          INT        NULL REFERENCES Applications(ApplicationID)
);

CREATE TABLE Tests (
    TestID            INT IDENTITY(1,1) PRIMARY KEY,
    TestAppointmentID INT           NOT NULL REFERENCES TestAppointments(TestAppointmentID),
    TestResult        BIT           NOT NULL,
    Notes             NVARCHAR(500) NULL,
    CreatedByUserID   INT           NOT NULL REFERENCES Users(UserID)
);

CREATE TABLE Drivers (
    DriverID        INT IDENTITY(1,1) PRIMARY KEY,
    PersonID        INT      NOT NULL REFERENCES People(PersonID),
    CreatedByUserID INT      NOT NULL REFERENCES Users(UserID),
    CreatedDate     DATETIME NOT NULL
);

CREATE TABLE Licenses (
    LicenseID       INT IDENTITY(1,1) PRIMARY KEY,
    ApplicationID   INT           NOT NULL REFERENCES Applications(ApplicationID),
    DriverID        INT           NOT NULL REFERENCES Drivers(DriverID),
    LicenseClass    INT           NOT NULL REFERENCES LicenseClasses(LicenseClassID),
    IssueDate       DATETIME      NOT NULL,
    ExpirationDate  DATETIME      NOT NULL,
    Notes           NVARCHAR(500) NULL,
    PaidFees        SMALLMONEY    NOT NULL,
    IsActive        BIT           NOT NULL,
    IssueReason     TINYINT       NOT NULL,
    CreatedByUserID INT           NOT NULL REFERENCES Users(UserID)
);

CREATE TABLE DetainedLicenses (
    DetainID             INT IDENTITY(1,1) PRIMARY KEY,
    LicenseID            INT        NOT NULL REFERENCES Licenses(LicenseID),
    DetainDate           DATETIME   NOT NULL,
    FineFees             SMALLMONEY NOT NULL,
    CreatedByUserID      INT        NOT NULL REFERENCES Users(UserID),
    IsReleased           BIT        NOT NULL,
    ReleaseDate          DATETIME   NULL,
    ReleasedByUserID     INT        NULL REFERENCES Users(UserID),
    ReleaseApplicationID INT        NULL REFERENCES Applications(ApplicationID)
);

CREATE TABLE InternationalLicenses (
    InternationalLicenseID    INT IDENTITY(1,1) PRIMARY KEY,
    ApplicationID             INT      NOT NULL REFERENCES Applications(ApplicationID),
    DriverID                  INT      NOT NULL REFERENCES Drivers(DriverID),
    IssuedUsingLocalLicenseID INT      NOT NULL REFERENCES Licenses(LicenseID),
    IssueDate                 DATETIME NOT NULL,
    ExpirationDate            DATETIME NOT NULL,
    IsActive                  BIT      NOT NULL,
    CreatedByUserID           INT      NOT NULL REFERENCES Users(UserID)
);
GO

INSERT INTO Countries (CountryName) VALUES
(N'Palestine'), (N'Jordan'), (N'Egypt'), (N'Saudi Arabia'), (N'United Arab Emirates'),
(N'Lebanon'), (N'Syria'), (N'Iraq'), (N'Qatar'), (N'Kuwait'), (N'Oman'), (N'Bahrain'),
(N'Morocco'), (N'Algeria'), (N'Tunisia'), (N'Libya'), (N'Sudan'), (N'Yemen'),
(N'Turkey'), (N'United States'), (N'United Kingdom'), (N'Germany'), (N'France'), (N'Canada');

INSERT INTO ApplicationTypes (ApplicationTypeTitle, ApplicationFees) VALUES
(N'New Local Driving License Service', 15),
(N'Renew Driving License Service', 7),
(N'Replacement for a Lost Driving License', 10),
(N'Replacement for a Damaged Driving License', 5),
(N'Release Detained Driving License', 15),
(N'New International License', 51),
(N'Retake Test', 5);

INSERT INTO LicenseClasses (ClassName, ClassDescription, MinimumAllowedAge, DefaultValidityLength, ClassFees) VALUES
(N'Class 1 - Small Motorcycle', N'It allows the driver to drive small motorcycles.', 18, 5, 15),
(N'Class 2 - Heavy Motorcycle License', N'Heavy Motorcycle License (Large Motorcycle License)', 21, 5, 30),
(N'Class 3 - Ordinary driving license', N'Ordinary driving license (car licence)', 18, 10, 20),
(N'Class 4 - Commercial', N'Commercial driving license (taxi/limousine)', 21, 10, 200),
(N'Class 5 - Agricultural', N'Agricultural and work vehicles used in farming or construction (tractors / tillage machinery)', 21, 10, 50),
(N'Class 6 - Small and medium bus', N'Small and medium bus license', 21, 10, 250),
(N'Class 7 - Truck and heavy vehicle', N'Truck and heavy vehicle license', 21, 10, 300);

INSERT INTO TestTypes (TestTypeTitle, TestTypeDescription, TestTypeFees) VALUES
(N'Vision Test', N'This assesses the applicant''s visual acuity to ensure they have sufficient vision to drive safely.', 10),
(N'Written (Theory) Test', N'This test assesses the applicant''s knowledge of traffic rules, road signs, and driving regulations.', 20),
(N'Practical (Street) Test', N'This test evaluates the applicant''s driving skills and ability to operate a motor vehicle safely on public roads.', 35);

INSERT INTO People (NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath) VALUES
(N'N1', N'System', N'Admin', N'', N'User', '1990-01-01', 0, N'Ramallah', N'0590000000', N'admin@example.com', 1, NULL);

INSERT INTO Users (PersonID, UserName, Password, IsActive) VALUES
(1, N'admin', N'1234', 1);
GO
