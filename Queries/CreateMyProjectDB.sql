

CREATE TABLE Users (
    UserId INTEGER PRIMARY KEY,
    Username TEXT NOT NULL UNIQUE,
    Password TEXT NOT NULL,
    Role TEXT NOT NULL DEFAULT 'Registered',
    FirstName TEXT,
    LastName TEXT,
    IsBlocked INTEGER DEFAULT 0
); 

CREATE TABLE MediaItems (
    MediaItemId INTEGER PRIMARY KEY ,
    TmdbId INTEGER,
    Title TEXT NOT NULL,
    Overview TEXT,
    PosterPath TEXT,
    MediaType TEXT NOT NULL,
    ReleaseDate TEXT,
    Genre TEXT  
);

CREATE TABLE Ratings (
    RatingId INTEGER PRIMARY KEY,
    UserId INTEGER NOT NULL,
    MediaItemId INTEGER NOT NULL,
    Score INTEGER NOT NULL,
    Review TEXT,
    DateRated TEXT,
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (MediaItemId) REFERENCES MediaItems(MediaItemId)
);

CREATE TABLE WatchlistItems (
    WatchlistItemId INTEGER PRIMARY KEY,
    UserId INTEGER NOT NULL,
    MediaItemId INTEGER NOT NULL,
    DateAdded TEXT,
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (MediaItemId) REFERENCES MediaItems(MediaItemId)
);

CREATE TABLE ViewingHistory (
    ViewingHistoryItemId INTEGER PRIMARY KEY,
    UserId INTEGER NOT NULL,
    MediaItemId INTEGER NOT NULL,
    DateWatched TEXT,
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (MediaItemId) REFERENCES MediaItems(MediaItemId)
);

