CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) NOT NULL,
    `ProductVersion` varchar(32) NOT NULL,
    PRIMARY KEY (`MigrationId`)
);

START TRANSACTION;

CREATE TABLE `locations` (
    `id` int NOT NULL AUTO_INCREMENT,
    `locationName` varchar(30) NOT NULL,
    PRIMARY KEY (`id`)
);

CREATE TABLE `viewpoints` (
    `id` int NOT NULL AUTO_INCREMENT,
    `viewpointName` varchar(50) NOT NULL,
    `mountain` varchar(30) NOT NULL,
    `height` double NOT NULL,
    `description` longtext NOT NULL,
    `built` datetime(6) NOT NULL,
    `imageUrl` varchar(50) NOT NULL,
    `location` int NOT NULL,
    PRIMARY KEY (`id`)
);

INSERT INTO `locations` (`id`, `locationName`)
VALUES (1, 'Börzsöny');
SELECT ROW_COUNT();

INSERT INTO `locations` (`id`, `locationName`)
VALUES (2, 'Bükk');
SELECT ROW_COUNT();

INSERT INTO `locations` (`id`, `locationName`)
VALUES (3, 'Mátra');
SELECT ROW_COUNT();


INSERT INTO `viewpoints` (`id`, `built`, `description`, `height`, `imageUrl`, `location`, `mountain`, `viewpointName`)
VALUES (1, '1939-05-14 00:00:00.000000', 'Kőtorony panorámával', 15.199999999999999, 'http://elit.jedlik.eu/viewpoints/julianus.jpg', 1, 'Hegyestető', 'Julianus-kilátó');
SELECT ROW_COUNT();

INSERT INTO `viewpoints` (`id`, `built`, `description`, `height`, `imageUrl`, `location`, `mountain`, `viewpointName`)
VALUES (2, '2016-06-22 00:00:00.000000', 'Panorámás kilátó a Bükkben', 18.5, 'http://elit.jedlik.eu/viewpoints/petofi.jpg', 2, 'Bálvány', 'Petőfi-kilátó');
SELECT ROW_COUNT();

INSERT INTO `viewpoints` (`id`, `built`, `description`, `height`, `imageUrl`, `location`, `mountain`, `viewpointName`)
VALUES (3, '2015-05-04 00:00:00.000000', 'Magashegyi kilátótorony', 30.0, 'http://elit.jedlik.eu/viewpoints/galya.jpg', 3, 'Galyatető', 'Galya-kilátó');
SELECT ROW_COUNT();


CREATE UNIQUE INDEX `IX_locations_locationName` ON `locations` (`locationName`);

CREATE UNIQUE INDEX `IX_viewpoints_viewpointName` ON `viewpoints` (`viewpointName`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260428174947_init', '8.0.22');

COMMIT;

