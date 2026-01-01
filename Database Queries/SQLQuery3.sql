use CareerPortal;
Select * from Jobs;
SELECT JobId, Title, Salary, JobType, CompanyName, Country, State, CreateDate 
FROM Jobs 
WHERE JobType IS NULL OR JobType = '';
UPDATE Jobs 
SET JobType = 'Unknown' 
WHERE JobType IS NULL OR JobType = '';

SELECT JobId, JobType FROM Jobs;
SELECT JobId, Title, Salary, JobType AS Job_Type, CompanyName FROM Jobs;
SELECT j.JobId, j.Title, j.CompanyName, j.State, j.Country, j.Salary, 
       CASE 
           WHEN j.JobType = 1 THEN 'Full Time'
           WHEN j.JobType = 2 THEN 'Part Time'
           WHEN j.JobType = 3 THEN 'Remote'
           WHEN j.JobType = 4 THEN 'Freelance'
           ELSE 'Unknown'
       END AS JobType,
       j.CreateDate
FROM Jobs j;
SELECT DISTINCT JobType FROM Jobs;

