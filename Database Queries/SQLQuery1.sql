SELECT ROW_NUMBER() OVER(ORDER BY (SELECT 1)) AS [Sr.No],aj.AppliedjobId,j.CompanyName,aj.JobId,j.Title,u.Mobile,
u.Name,u.Email,u.Resume FROM AppliedJobs aj
inner join [User] u on aj.UserId = u.UserId
inner join Jobs j on aj.JobId = j.JobId