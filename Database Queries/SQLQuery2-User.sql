use CareerPortal;
select * from [User];
USE CareerPortal;
GO
ALTER TABLE [User]
ADD UNIQUE (Username);

USE CareerPortal;
GO
SELECT Username, COUNT(*)
FROM [User]
GROUP BY Username
HAVING COUNT(*) > 1;

DELETE FROM [User]
WHERE UserId NOT IN (
    SELECT MIN(UserId)
    FROM [User]
    GROUP BY Username
);

USE CareerPortal;
GO
ALTER TABLE [User]
ADD CONSTRAINT UQ__User__Username UNIQUE (Username);

select * from [User];


