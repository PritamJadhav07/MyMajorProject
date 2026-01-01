Use CareerPortal;
SELECT * FROM AppliedJobs;
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES;

CREATE TABLE Company (
    CompanyId INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(255) NOT NULL,
    Location NVARCHAR(255),
    Industry NVARCHAR(100)
);
INSERT INTO Company (Name, Location, Industry)
VALUES ('Tech Corp', 'Mumbai', 'IT');
select * from Company;
SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Company';
SELECT DISTINCT Status FROM AppliedJobs;
SELECT AppliedJobId, Status FROM AppliedJobs WHERE AppliedJobId = 0;
SELECT DISTINCT Status FROM AppliedJobs;
UPDATE AppliedJobs SET Status = 'Accepted' WHERE AppliedJobId = 1;

SELECT AppliedJobId, Status FROM AppliedJobs;
