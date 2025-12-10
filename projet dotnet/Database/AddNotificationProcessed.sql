-- Add Processed column to Notification table to mark handled requests
ALTER TABLE Notification
ADD Processed BIT DEFAULT 0 NULL;

-- Set existing notifications to not processed
UPDATE Notification SET Processed = 0 WHERE Processed IS NULL;