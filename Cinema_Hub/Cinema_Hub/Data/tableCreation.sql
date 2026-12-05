CREATE TABLE Users
(
    UserId INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL
);
CREATE TABLE Media
(
    MediaId INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(200) NOT NULL,
    Genre NVARCHAR(100) NOT NULL,
    ReleaseYear INT NOT NULL,
    Synopsis NVARCHAR(MAX) NOT NULL,
    PosterPath NVARCHAR(500),
    MediaType NVARCHAR(20) NOT NULL,
    CHECK (MediaType IN ('Movie', 'Series'))
);

CREATE TABLE Favorites
(
    UserId INT NOT NULL,
    MediaId INT NOT NULL,
    PRIMARY KEY (UserId, MediaId),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (MediaId) REFERENCES Media(MediaId)
);

CREATE TABLE Watchlist
(
    UserId INT NOT NULL,
    MediaId INT NOT NULL,
    PRIMARY KEY (UserId, MediaId),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (MediaId) REFERENCES Media(MediaId)
);

CREATE TABLE Ratings
(
    UserId INT NOT NULL,
    MediaId INT NOT NULL,
    Rating INT NOT NULL,
    PRIMARY KEY (UserId, MediaId),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (MediaId) REFERENCES Media(MediaId),
    CHECK (Rating BETWEEN 1 AND 10)
);

CREATE TABLE Reviews
(
    ReviewId INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    MediaId INT NOT NULL,
    ReviewText NVARCHAR(MAX) NOT NULL,
    ReviewDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (MediaId) REFERENCES Media(MediaId),
    UNIQUE (UserId, MediaId)
);

CREATE TABLE Friends
(
    UserId INT NOT NULL,
    FriendId INT NOT NULL,
    PRIMARY KEY (UserId, FriendId),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (FriendId) REFERENCES Users(UserId),
    CHECK (UserId < FriendId)
);

CREATE TABLE RecommendationLists
(
    ListId INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    ListName NVARCHAR(100) NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

CREATE TABLE RecommendationListItems
(
    ListId INT NOT NULL,
    MediaId INT NOT NULL,
    PRIMARY KEY (ListId, MediaId),
    FOREIGN KEY (ListId) REFERENCES RecommendationLists(ListId),
    FOREIGN KEY (MediaId) REFERENCES Media(MediaId)
);

CREATE TABLE Recommendations
(
    RecommendationId INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    ListId INT NOT NULL,
    ReceiverId INT NOT NULL,
    SentDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (ListId) REFERENCES RecommendationLists(ListId),
    FOREIGN KEY (ReceiverId) REFERENCES Users(UserId)
);