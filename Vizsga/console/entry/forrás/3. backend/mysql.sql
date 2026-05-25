DROP DATABASE IF EXISTS countiesDB;

set sql_mode = 'TRADITIONAL';

-- Adatbázis létrehozása
CREATE DATABASE countiesDB
    CHARACTER SET utf8
	COLLATE utf8_hungarian_ci;

-- Set default database
USE countiesDB;

DROP TABLE IF EXISTS counties;
-- 'counties' tábla létrehozása
CREATE TABLE counties (
    _id INT PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    seat_id INT NOT NULL,
    country_part CHAR(2),
    region CHAR(3),
    population INT,
    area INT
)
ENGINE = INNODB;

DROP TABLE IF EXISTS cities;
-- 'cities' tábla létrehozása
CREATE TABLE cities (
    _id INT PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    population INT,
    county_id INT,
    area FLOAT,
    FOREIGN KEY (county_id) REFERENCES counties(_id)
)
ENGINE = INNODB;

-- Adatok beszúrása a 'counties' táblába
INSERT INTO counties (_id, name, seat_id, country_part, region, population, area) VALUES
    (1, 'Bács-Kiskun vármegye', 8, 'AF', 'DA', 503825, 8443),
    (2, 'Baranya vármegye', 5, 'DT', 'DD', 360704, 4430),
    (3, 'Békés vármegye', 17, 'AF', 'DA', 334264, 5630),
    (4, 'Borsod-Abaúj-Zemplén vármegye', 4, 'AF', 'ÉM', 642447, 7247),
    (5, 'Csongrád-Csanád vármegye', 3, 'AF', 'DA', 399012, 4262),
    (6, 'Fejér vármegye', 9, 'DT', 'KD', 417651, 4358),
    (7, 'Győr-Moson-Sopron vármegye', 6, 'DT', 'NyD', 467144, 4208),
    (8, 'Hajdú-Bihar vármegye', 2, 'AF', 'ÉA', 527989, 6209),
    (9, 'Heves vármegye', 19, 'AF', 'ÉM', 294609, 3637),
    (10, 'Jász-Nagykun-Szolnok vármegye', 12, 'AF', 'ÉA', 370007, 5581),
    (11, 'Komárom-Esztergom vármegye', 13, 'DT', 'KD', 299207, 2264),
    (12, 'Nógrád vármegye', 2, 'AF', 'ÉM', 192573, 2544),
    (13, 'Pest vármegye', 1, 'KM', 'PE', 1278874, 6390),
    (14, 'Somogy vármegye', 15, 'DT', 'DD', 301429, 6065),
    (15, 'Szabolcs-Szatmár-Bereg vármegye', 7, 'AF', 'ÉA', 552964, 5933),
    (16, 'Tolna vármegye', 32, 'DT', 'DD', 217463, 3703),
    (17, 'Vas vármegye', 10, 'DT', 'NyD', 253551, 3336),
    (18, 'Veszprém vármegye', 16, 'DT', 'KD', 341317, 4463),
    (19, 'Zala vármegye', 18, 'DT', 'NyD', 268648, 3784);



-- Adatok beszúrása a 'cities' táblába
INSERT INTO cities (_id, name, population, county_id, area) VALUES
    (1, 'Budapest', 1685342, 13, 525.6),
    (2, 'Debrecen', 199858, 8, 461.666),
    (3, 'Szeged', 158797, 5, 280.8),
    (4, 'Miskolc', 147533, 4, 236.0),
    (5, 'Pécs', 139099, 2, 113.3),
    (6, 'Győr', 127599, 7, 113.3),
    (7, 'Nyíregyháza', 116282, 15, 274.0),
    (8, 'Kecskemét', 108120, 1, 322.0),
    (9, 'Székesfehérvár', 95045, 6, 170.89),
    (10, 'Szombathely', 77757, 17, 97.5),
    (11, 'Érd', 71253, 13, 63.3),
    (12, 'Szolnok', 66061, 10, 187.0),
    (13, 'Tatabánya', 65830, 11, 91.42),
    (14, 'Sopron', 60334, 7, 168.3),
    (15, 'Kaposvár', 59397, 14, 113.3),
    (16, 'Veszprém', 55910, 18, 126.9),
    (17, 'Békéscsaba', 54460, 3, 193.93),
    (18, 'Zalaegerszeg', 54428, 19, 99.98),
    (19, 'Eger', 49499, 9, 92.24),
    (20, 'Dunakeszi', 43858, 13, 31.1),
    (21, 'Nagykanizsa', 43228, 19, 148.4),
    (22, 'Dunaújváros', 44200, 6, 52.67),
    (23, 'Hódmezővásárhely', 41634, 5, 488.0),
    (24, 'Szigetszentmiklós', 41634, 13, 41.634),
    (27, 'Mosonmagyaróvár', 33935, 7, 74.8),
    (28, 'Baja', 33140, 1, 177.9),
    (30, 'Salgótarján', 34747, 12, 100.84),
    (31, 'Ózd', 31022, 4, 91.0),
    (32, 'Szekszárd', 29889, 16, 96.28),
    (33, 'Hajdúböszörmény', 29374, 8, 290.0),
    (35, 'Pápa', 29019, 18, 91.62),
    (36, 'Kiskunfélegyháza', 28974, 1, 256.3),
    (37, 'Esztergom', 28693, 11, 100.4),
    (39, 'Gyula', 27834, 3, 255.8),
    (40, 'Gyöngyös', 27645, 9, 55.31),
    (41, 'Ajka', 26671, 18, 95.05),
    (43, 'Jászberény', 26118, 10, 221.0),
    (44, 'Orosháza', 25206, 3, 353.2),
    (45, 'Szentes', 25162, 5, 25.162),
    (46, 'Kazincbarcika', 24285, 4, 36.0),
    (48, 'Siófok', 23601, 14, 58.66),
    (50, 'Tata', 23456, 11, 78.13);

-- Idegen kulcs hozzáadása a 'seat_id' mezőhöz
ALTER TABLE counties
ADD CONSTRAINT fk_seat FOREIGN KEY (seat_id) REFERENCES cities(_id);
