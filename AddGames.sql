-- Adds Rocket League and FC 27 to the store.
-- Run in SSMS (F5). Safe to run more than once - it skips games that already exist.
USE GameStoreDb;
GO

-- Re-use the same ImagePath format as the games already in your database
DECLARE @prefix NVARCHAR(300) =
    (SELECT TOP 1 LEFT(ImagePath, LEN(ImagePath) - CHARINDEX('/', REVERSE(ImagePath)) + 1)
     FROM Games WHERE ImagePath LIKE '%/%');
SET @prefix = ISNULL(@prefix, '/Images/');

IF NOT EXISTS (SELECT 1 FROM Games WHERE Title = 'Rocket League')
    INSERT INTO Games (Title, Descript, Price, ImagePath)
    VALUES ('Rocket League', 'Soccer meets rocket-powered cars', 19.99, @prefix + 'RL.jpg');

IF NOT EXISTS (SELECT 1 FROM Games WHERE Title = 'FC 27')
    INSERT INTO Games (Title, Descript, Price, ImagePath)
    VALUES ('FC 27', 'Competitive football simulation', 69.99, @prefix + 'FC27.jpg');

-- Optional: remove the old "FIFA eSport 2027" entry if you added it before.
-- (Remove the two dashes at the start of the next two lines to run them.)
-- DELETE FROM Ownership WHERE Title = 'FIFA eSport 2027';
-- DELETE FROM Games WHERE Title = 'FIFA eSport 2027';
GO

SELECT * FROM Games;
