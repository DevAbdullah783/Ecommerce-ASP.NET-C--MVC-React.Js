IF COL_LENGTH(N'dbo.Customers', N'Password') IS NULL
BEGIN
    THROW 50001, 'The dbo.Customers.Password column was not found.', 1;
END;

ALTER TABLE dbo.Customers
ALTER COLUMN Password NVARCHAR(256) NOT NULL;
