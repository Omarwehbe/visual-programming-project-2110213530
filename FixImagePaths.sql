USE GameStoreDb;
GO
UPDATE Games SET ImagePath = '/Images/RL.jpg'   WHERE Title = 'Rocket League';
UPDATE Games SET ImagePath = '/Images/FC27.jpg' WHERE Title = 'FC 27';
GO
SELECT Title, ImagePath FROM Games;
