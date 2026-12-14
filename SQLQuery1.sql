CREATE TABLE Organizations
(
    OrganizationId INT IDENTITY(1,1) PRIMARY KEY,

    OrganizationName NVARCHAR(200) NOT NULL,

    IsActive BIT NOT NULL DEFAULT 1
);
INSERT INTO Organizations (OrganizationName, IsActive)
VALUES
('Datastack', 1),
('ABC Technologies', 1),
('XYZ Technologies', 0);

SELECT * FROM Organizations;
