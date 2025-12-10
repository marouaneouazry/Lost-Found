-- SQL script to add Status column to FoundItem table
ALTER TABLE FoundItem
ADD Status NVARCHAR(50) DEFAULT 'Disponible' NULL;

-- Optionally update existing rows to have default
UPDATE FoundItem SET Status = 'Disponible' WHERE Status IS NULL;