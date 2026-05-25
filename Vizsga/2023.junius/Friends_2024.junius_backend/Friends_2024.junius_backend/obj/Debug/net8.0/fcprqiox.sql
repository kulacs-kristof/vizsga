CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) NOT NULL,
    `ProductVersion` varchar(32) NOT NULL,
    PRIMARY KEY (`MigrationId`)
);

START TRANSACTION;

CREATE TABLE `Episodes` (
    `id` int NOT NULL AUTO_INCREMENT,
    `url` varchar(150) NOT NULL,
    `name` varchar(100) NOT NULL,
    `seasonId` int NOT NULL,
    `number` int NOT NULL,
    `airstamp` datetime(6) NOT NULL,
    `runtime` int NOT NULL,
    `image_medium` longtext NOT NULL,
    `image_original` longtext NOT NULL,
    `summary` varchar(500) NOT NULL,
    PRIMARY KEY (`id`)
);

CREATE TABLE `Seasons` (
    `id` int NOT NULL AUTO_INCREMENT,
    `season` varchar(10) NOT NULL,
    `years` varchar(9) NOT NULL,
    PRIMARY KEY (`id`)
);

INSERT INTO `Episodes` (`id`, `airstamp`, `image_medium`, `image_original`, `name`, `number`, `runtime`, `seasonId`, `summary`, `url`)
VALUES (701, '0001-01-01 00:00:00.000000', 'https://bgs.jedlik.eu/no_image.png', 'https://bgs.jedlik.eu/no_image.png', 'The One Where Monica Gets a Roommate', 1, 30, 1, '', '');
SELECT ROW_COUNT();

INSERT INTO `Episodes` (`id`, `airstamp`, `image_medium`, `image_original`, `name`, `number`, `runtime`, `seasonId`, `summary`, `url`)
VALUES (702, '0001-01-01 00:00:00.000000', 'https://bgs.jedlik.eu/no_image.png', 'https://bgs.jedlik.eu/no_image.png', 'The One with the Sonogram at the End', 2, 30, 1, '', '');
SELECT ROW_COUNT();

INSERT INTO `Episodes` (`id`, `airstamp`, `image_medium`, `image_original`, `name`, `number`, `runtime`, `seasonId`, `summary`, `url`)
VALUES (703, '0001-01-01 00:00:00.000000', 'https://bgs.jedlik.eu/no_image.png', 'https://bgs.jedlik.eu/no_image.png', 'The One with the Thumb', 3, 30, 1, '', '');
SELECT ROW_COUNT();


INSERT INTO `Seasons` (`id`, `season`, `years`)
VALUES (1, 'first', '1994 - 1995');
SELECT ROW_COUNT();

INSERT INTO `Seasons` (`id`, `season`, `years`)
VALUES (2, 'second', '1995 - 1996');
SELECT ROW_COUNT();

INSERT INTO `Seasons` (`id`, `season`, `years`)
VALUES (3, 'third', '1996 - 1997');
SELECT ROW_COUNT();


CREATE INDEX `IX_Episodes_seasonId` ON `Episodes` (`seasonId`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260429175925_new', '8.0.22');

COMMIT;

