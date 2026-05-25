-- Adatbázis létrehozása
CREATE DATABASE IF NOT EXISTS guestcontrol
CHARACTER SET utf8mb4
COLLATE utf8mb4_hungarian_ci;

USE guestcontrol;

-- Tábla törlése ha létezik
DROP TABLE IF EXISTS guests;

-- Vendégek tábla
CREATE TABLE guests (
    id INT PRIMARY KEY AUTO_INCREMENT,
    name VARCHAR(100) NOT NULL,
    card_num VARCHAR(8) NOT NULL,
    enter_date DATETIME NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

-- Adatok feltöltése
INSERT INTO guests (name, card_num, enter_date) VALUES
('Szabó Erik', '791371XC', '2025-05-29 07:00:00'),
('Nagy Márk', '399515TJ', '2025-05-29 07:00:00'),
('Nagy Gábor', '815100WO', '2025-05-29 07:00:00'),
('Tóth Márton', '315645GP', '2025-05-29 07:00:00'),
('Farkas Károly', '646006LV', '2025-05-29 07:00:00'),
('Juhász László', '821407PK', '2025-05-29 07:00:00'),
('Horváth Károly', '164244LW', '2025-05-29 07:00:00'),
('Szabó Zoltán', '873980KM', '2025-05-29 07:00:00'),
('Lukács Márk', '592590JF', '2025-05-29 07:00:00'),
('Horváth József', '621959JL', '2025-05-29 07:00:00'),

('Szilágyi Attila', '819021KQ', '2025-05-29 07:00:00'),
('Nagy József', '325175UR', '2025-05-29 07:00:00'),
('Németh Károly', '716702XS', '2025-05-29 07:05:00'),
('Fekete Sándor', '427590OA', '2025-05-29 07:05:00'),
('Molnár Károly', '858785YA', '2025-05-29 07:05:00'),
('Németh Erik', '709079JJ', '2025-05-29 07:05:00'),
('Tóth István', '772286UZ', '2025-05-29 07:05:00'),
('Tóth Károly', '796247NB', '2025-05-29 07:05:00'),
('Varga Károly', '362072FN', '2025-05-29 07:05:00'),
('Tóth Dóra', '139163OM', '2025-05-29 07:05:00');