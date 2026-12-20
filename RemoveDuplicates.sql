-- Optional: cleans duplicate games out of every user's library in the database.
USE GameStoreDb;
GO
WITH d AS (
    SELECT ROW_NUMBER() OVER (PARTITION BY Username, Title ORDER BY (SELECT NULL)) AS rn
    FROM Ownership
)
DELETE FROM d WHERE rn > 1;
GO
SELECT * FROM Ownership;
