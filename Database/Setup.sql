CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE, -- Unique usernames
    PasswordHash NVARCHAR(MAX) NOT NULL    -- Encrypted storage
);

CREATE TABLE WeatherLogs (
    LogID INT PRIMARY KEY IDENTITY(1,1),
    CityName NVARCHAR(100) NOT NULL,
    Humidity INT NOT NULL,
    TempMin FLOAT NOT NULL,
    TempMax FLOAT NOT NULL,
    SavedDate DATETIME DEFAULT GETDATE(),
    CreatedByUserID INT NOT NULL,
    LastModifiedDate DATETIME NULL,
    ChangeLog NVARCHAR(MAX) NULL, 
    
    --Foreign Key Constraint
    CONSTRAINT FK_WeatherLogs_Users FOREIGN KEY (CreatedByUserID) 
    REFERENCES Users(UserID)
);

-- Stored Procedure for Saving 
CREATE PROCEDURE sp_SaveWeather
    @City NVARCHAR(100), 
    @Hum INT, 
    @Min FLOAT, 
    @Max FLOAT, 
    @UserID INT
AS 
BEGIN
    INSERT INTO WeatherLogs (CityName, Humidity, TempMin, TempMax, CreatedByUserID, SavedDate)
    VALUES (@City, @Hum, @Min, @Max, @UserID, GETDATE());
END;