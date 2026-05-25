CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) NOT NULL,
    `ProductVersion` varchar(32) NOT NULL,
    PRIMARY KEY (`MigrationId`)
);

START TRANSACTION;

CREATE TABLE `genre` (
    `id` int NOT NULL AUTO_INCREMENT,
    `name` varchar(40) NOT NULL,
    PRIMARY KEY (`id`)
);

CREATE TABLE `movie` (
    `id` int NOT NULL AUTO_INCREMENT,
    `title` varchar(100) NOT NULL,
    `releaseYear` int NOT NULL,
    `duration` int NOT NULL,
    `rating` double NOT NULL,
    `genreId` int NOT NULL,
    `poster` longtext NOT NULL,
    `description` varchar(500) NOT NULL,
    PRIMARY KEY (`id`)
);

INSERT INTO `genre` (`id`, `name`)
VALUES (1, 'action');
SELECT ROW_COUNT();

INSERT INTO `genre` (`id`, `name`)
VALUES (2, 'horror');
SELECT ROW_COUNT();


INSERT INTO `movie` (`id`, `description`, `duration`, `genreId`, `poster`, `rating`, `releaseYear`, `title`)
VALUES (1, 'hsdhsadjhsajdkskasksd ksdakasdKASDK', 150, 1, 'XY.JPG', 7.7999999999999998, 2022, 'Spiderman');
SELECT ROW_COUNT();

INSERT INTO `movie` (`id`, `description`, `duration`, `genreId`, `poster`, `rating`, `releaseYear`, `title`)
VALUES (2, 'hsdhsadjhsajdkskasksd ksdakasdKASDK', 110, 2, 'pz.JPG', 8.8000000000000007, 2023, 'Scream 5');
SELECT ROW_COUNT();


INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260523093824_init', '8.0.26');

COMMIT;

