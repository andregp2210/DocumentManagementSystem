IF NOT EXISTS (SELECT *
FROM sys.databases
WHERE name = 'Document_Management_System')
BEGIN
    CREATE DATABASE Document_Management_System;
END
GO