INSERT INTO Media (Title, Genre, ReleaseYear, Synopsis, PosterPath, MediaType) VALUES
(N'White Chicks', N'Comedy', 2004, N'In order to foil a kidnapping, two Black FBI agents disguise themselves as white women to impersonate the heiresses they have been assigned to protect.', N'Posters/white_chicks.jpg', N'Movie'),
(N'Brooklyn Nine-Nine', N'Comedy', 2013, N'A group of detectives navigates crime and everyday life in Brooklyn.', N'Posters/brooklyn_nine_nine.jpg', N'Series'),
(N'Business Proposal', N'Comedy', 2022, N'Shin Ha-ri, a food researcher, goes on a blind date disguised as her wealthy friend to scare off the guy, only to discover her date is her company''s CEO, Kang Tae-moo.', N'Posters/business_proposal.jpg', N'Series'),
(N'Bullet Train', N'Action', 2022, N'It follows an unlucky assassin named Ladybug who tries to pull off a simple briefcase grab on a Japanese high-speed train, only to clash with other lethal operatives whose missions collide.', N'Posters/bullet_train.jpg', N'Movie'),
(N'The Drama', N'Comedy', 2026, N'A happily-engaged couple is put to the test when an unexpected turn sends their wedding week off the rails.', N'Posters/the_drama.jpg', N'Movie'),
(N'Stranger Things', N'Science-Fiction', 2016, N'A group of teenagers in a small town discover a mysterious girl with supernatural abilities.', N'Posters/stranger_things.jpg', N'Series'),
(N'Mean Girls', N'Comedy', 2004, N'A new student navigates the complicated social hierarchy of high school.', N'Posters/mean_girls.jpg', N'Movie'),
(N'Johnny English', N'Comedy', 2003, N'An inexperienced British spy attempts to stop a criminal mastermind.', N'Posters/johnny_english.jpg', N'Movie'),
(N'Dumb and Dumber', N'Comedy', 1994, N'Two clueless friends embark on a chaotic road trip.', N'Posters/dumb_and_dumber.jpg', N'Movie'),
(N'The Silence of the Lambs', N'Thriller', 1991, N'A young FBI trainee seeks help from an imprisoned criminal to solve a case.', N'Posters/silence_of_the_lambs.jpg', N'Movie'),
(N'Scream', N'Thriller', 1996, N'A masked killer terrorizes a group of high school students.', N'Posters/scream.jpg', N'Movie'),
(N'The Black Phone', N'Thriller', 2021, N'A kidnapped boy discovers a mysterious telephone that may help him escape.', N'Posters/the_black_phone.jpg', N'Movie'),
(N'Get Out', N'Thriller', 2017, N'A young man uncovers disturbing secrets while visiting his girlfriend''s family.', N'Posters/get_out.jpg', N'Movie'),
(N'The Hunger Games', N'Science-Fiction', 2012, N'A teenager volunteers to compete in a deadly televised competition.', N'Posters/the_hunger_games.jpg', N'Movie'),
(N'The Maze Runner', N'Science-Fiction', 2014, N'A group of teenagers must escape a mysterious and dangerous maze.', N'Posters/the_maze_runner.jpg', N'Movie'),
(N'Back to the Future', N'Science-Fiction', 1985, N'A teenager accidentally travels into the past using a time machine.', N'Posters/back_to_the_future.jpg', N'Movie'),
(N'La La Land', N'Romance', 2016, N'An aspiring actress and a jazz musician pursue their dreams in Los Angeles.', N'Posters/la_la_land.jpg', N'Movie'),
(N'The Notebook', N'Romance', 2004, N'A young couple faces social differences and separation while falling in love.', N'Posters/the_notebook.jpg', N'Movie'),
(N'To All the Boys I''ve Loved Before', N'Romance', 2018, N'A teenager''s secret love letters are unexpectedly sent to her former crushes.', N'Posters/to_all_the_boys.jpg', N'Movie'),
(N'10 Things I Hate About You', N'Romance', 1999, N'A complicated dating arrangement leads to an unexpected romance.', N'Posters/10_things_i_hate_about_you.jpg', N'Movie'),
(N'The Batman', N'Action', 2022, N'Batman investigates a series of crimes connected to corruption in Gotham City.', N'Posters/the_batman.jpg', N'Movie'),
(N'Aquamarine', N'Romance', 2006, N'Two best friends discover a mermaid who wants to experience true love.', N'Posters/aquamarine.jpg', N'Movie'),
(N'Spider-Man: Brand New Day', N'Action', 2026, N'Peter Parker faces new challenges in his life as Spider-Man.', N'Posters/spiderman_brand_new_day.jpg', N'Movie'),
(N'Fight Club', N'Thriller', 1999, N'A dissatisfied office worker forms an underground fighting club with a mysterious stranger.', N'Posters/fight_club.jpg', N'Movie'),
(N'Abbott Elementary', N'Comedy', 2021, N'A group of dedicated teachers navigates life at an underfunded public school.', N'Posters/abbott_elementary.jpg', N'Series'),
(N'Boys Over Flowers', N'Romance', 2009, N'A student from an ordinary family enters an elite high school.', N'Posters/boys_over_flowers.jpg', N'Series'),
(N'Vincenzo', N'Action', 2021, N'A Korean-Italian lawyer confronts a powerful and corrupt corporation.', N'Posters/vincenzo.jpg', N'Series'),
(N'The Rookie', N'Action', 2018, N'A middle-aged man pursues his dream of becoming a police officer.', N'Posters/the_rookie.jpg', N'Series'),
(N'The Glory', N'Thriller', 2022, N'A woman carefully plans revenge against her former school bullies.', N'Posters/the_glory.jpg', N'Series'),
(N'Pretty Little Liars', N'Thriller', 2010, N'Four friends receive threatening messages from an anonymous individual.', N'Posters/pretty_little_liars.jpg', N'Series'),
(N'The Vampire Diaries', N'Romance', 2009, N'A teenager becomes involved with two vampire brothers in a mysterious town.', N'Posters/the_vampire_diaries.jpg', N'Series');

INSERT INTO Users (Username, Email, PasswordHash) VALUES
(N'CinemaFan', N'cinemafan@example.com', N'Cinema123'),
(N'MovieLover', N'movielover@example.com', N'Cinema123'),
(N'FilmCritic', N'filmcritic@example.com', N'Cinema123'),
(N'SeriesFan', N'seriesfan@example.com', N'Cinema123'),
(N'MovieGeek', N'moviegeek@example.com', N'Cinema123');

INSERT INTO Friends (UserId, FriendId)
SELECT
    CASE WHEN u1.UserId < u2.UserId
         THEN u1.UserId ELSE u2.UserId END,
    CASE WHEN u1.UserId < u2.UserId
         THEN u2.UserId ELSE u1.UserId END
FROM Users u1
CROSS JOIN Users u2
WHERE u1.Username = 'CinemaFan'
AND u2.Username IN ('MovieLover', 'FilmCritic', 'SeriesFan', 'MovieGeek');

INSERT INTO Favorites (UserId, MediaId)
SELECT u.UserId, m.MediaId
FROM Users u
CROSS JOIN Media m
WHERE u.Username = 'CinemaFan'
AND m.Title IN ('Get Out', 'The Batman', 'Fight Club', 'White Chicks', 'Business Proposal');
INSERT INTO Watchlist (UserId, MediaId)
SELECT u.UserId, m.MediaId
FROM Users u
CROSS JOIN Media m
WHERE u.Username = 'CinemaFan'
AND m.Title IN ('Aquamarine', 'Spider-Man: Brand New Day', 'The Rookie', 'The Glory', 'La La Land');

INSERT INTO Ratings (UserId, MediaId, Rating)
SELECT u.UserId, m.MediaId, v.Score
FROM (VALUES
('CinemaFan', 'Get Out', 10),
('CinemaFan', 'The Batman', 9),
('CinemaFan', 'Fight Club', 10),
('CinemaFan', 'White Chicks', 8),
('CinemaFan', 'Business Proposal', 9),
('MovieLover', 'Get Out', 9),
('MovieLover', 'The Batman', 8),
('MovieLover', 'La La Land', 10),
('FilmCritic', 'Fight Club', 9),
('FilmCritic', 'Get Out', 8),
('FilmCritic', 'The Batman', 10),
('SeriesFan', 'The Glory', 10),
('SeriesFan', 'Business Proposal', 9),
('MovieGeek', 'Bullet Train', 8),
('MovieGeek', 'Aquamarine', 7)
) AS v (Username, Title, Score)
JOIN Users u ON u.Username = v.Username
JOIN Media m ON m.Title = v.Title;


INSERT INTO Reviews (UserId, MediaId, ReviewText, ReviewDate)
SELECT u.UserId, m.MediaId, v.ReviewText, GETDATE()
FROM (VALUES
('CinemaFan', 'Get Out', N'An incredible thriller with an unexpected ending.'),
('MovieLover', 'Get Out', N'Great acting and a very original storyline.'),
('FilmCritic', 'Get Out', N'A clever movie with excellent suspense.'),
('CinemaFan', 'The Batman', N'I loved the dark atmosphere and cinematography.'),
('FilmCritic', 'Fight Club', N'A fascinating story that makes you think.'),
('SeriesFan', 'Business Proposal', N'Funny, romantic and entertaining from beginning to end.'),
('MovieGeek', 'Bullet Train', N'Great action scenes and hilarious characters.')
) AS v (Username, Title, ReviewText)
JOIN Users u ON u.Username = v.Username
JOIN Media m ON m.Title = v.Title;

INSERT INTO RecommendationLists (UserId, ListName)
SELECT UserId, 'Must Watch Movies'
FROM Users WHERE Username = 'CinemaFan';

INSERT INTO RecommendationLists (UserId, ListName)
SELECT UserId, 'Best Thrillers'
FROM Users WHERE Username = 'CinemaFan';

INSERT INTO RecommendationLists (UserId, ListName)
SELECT UserId, 'Weekend Watchlist'
FROM Users WHERE Username = 'MovieLover';

INSERT INTO RecommendationListItems (ListId, MediaId)
SELECT l.ListId, m.MediaId
FROM RecommendationLists l
JOIN Users u ON l.UserId = u.UserId
CROSS JOIN Media m
WHERE u.Username = 'CinemaFan'
AND l.ListName = 'Must Watch Movies'
AND m.Title IN ('The Batman', 'Aquamarine', 'Fight Club', 'Bullet Train');

INSERT INTO RecommendationListItems (ListId, MediaId)
SELECT l.ListId, m.MediaId
FROM RecommendationLists l
JOIN Users u ON l.UserId = u.UserId
CROSS JOIN Media m
WHERE u.Username = 'CinemaFan'
AND l.ListName = 'Best Thrillers'
AND m.Title IN ('Get Out', 'Scream', 'The Black Phone');

INSERT INTO RecommendationListItems (ListId, MediaId)
SELECT l.ListId, m.MediaId
FROM RecommendationLists l
JOIN Users u ON l.UserId = u.UserId
CROSS JOIN Media m
WHERE u.Username = 'MovieLover'
AND l.ListName = 'Weekend Watchlist'
AND m.Title IN ('La La Land', 'The Notebook', 'Mean Girls');

INSERT INTO Recommendations (ListId, ReceiverId, SentDate)
SELECT l.ListId, receiver.UserId, GETDATE()
FROM RecommendationLists l
JOIN Users sender ON l.UserId = sender.UserId
CROSS JOIN Users receiver
WHERE sender.Username = 'MovieLover'
AND l.ListName = 'Weekend Watchlist'
AND receiver.Username = 'CinemaFan';

INSERT INTO Recommendations (ListId, ReceiverId, SentDate)
SELECT l.ListId, receiver.UserId, GETDATE()
FROM RecommendationLists l
JOIN Users sender ON l.UserId = sender.UserId
CROSS JOIN Users receiver
WHERE sender.Username = 'CinemaFan'
AND l.ListName = 'Best Thrillers'
AND receiver.Username = 'FilmCritic';

select * from Reviews;