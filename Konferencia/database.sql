CREATE DATABASE confcenter
	CHARACTER SET utf8mb4
	COLLATE utf8mb4_hungarian_ci;

USE confcenter;

CREATE TABLE confcenter.room (
  id INT(11) NOT NULL AUTO_INCREMENT,
  name VARCHAR(100) NOT NULL,
  capacity INT(11) NOT NULL,
  PRIMARY KEY (id)
)
ENGINE = INNODB,
CHARACTER SET utf8mb4,
COLLATE utf8mb4_hungarian_ci;

CREATE TABLE confcenter.session (
  id INT(11) NOT NULL AUTO_INCREMENT,
  title VARCHAR(100) NOT NULL,
  startTime DATETIME NOT NULL,
  performer VARCHAR(255) NOT NULL,
  lenght INT(11) NOT NULL,
  price INT(11) NOT NULL default(0),
  roomId INT(11) NOT NULL,
  PRIMARY KEY (id)
)
ENGINE = INNODB,
CHARACTER SET utf8mb4,
COLLATE utf8mb4_hungarian_ci;

ALTER TABLE confcenter.session 
  ADD CONSTRAINT FK_session_roomId FOREIGN KEY (roomId)
    REFERENCES confcenter.room(id) ON DELETE NO ACTION;

CREATE TABLE confcenter.ticket (
  id INT(11) NOT NULL AUTO_INCREMENT,
  name VARCHAR(100) NOT NULL,
  phone VARCHAR(50) DEFAULT NULL,
  email VARCHAR(50) DEFAULT NULL,
  sessionId INT(11) DEFAULT NULL,
  PRIMARY KEY (id)
)
ENGINE = INNODB,
CHARACTER SET utf8mb4,
COLLATE utf8mb4_hungarian_ci;

ALTER TABLE confcenter.ticket 
  ADD CONSTRAINT FK_ticket_sessionId FOREIGN KEY (sessionId)
    REFERENCES confcenter.session(id) ON DELETE NO ACTION;

INSERT INTO confcenter.room (name, capacity) VALUES
('Alfa terem', 20),
('Béta tárgyaló', 12),
('Gamma konferenciaterem', 50),
('Delta meeting room', 8),
('Epszilon előadó', 120),
('Zéta tárgyaló', 16),
('Észak konferenciaterem', 80),
('Dél tárgyaló', 25),
('Kelet prezentációs terem', 40),
('Nyugat VIP terem', 10);

INSERT INTO confcenter.session (title, startTime, performer, lenght, price, roomId) VALUES
-- TEREM 1 (Alfa terem)
('Bevezetés a konferenciába',       '2026-02-10 09:00:00', 'Kovács Ádám',   60,  0, 1),
('C# alapok röviden',               '2026-02-10 10:00:00', 'Nagy Eszter',   45, 2500, 1),
('WPF UI buktatók',                 '2026-02-10 10:45:00', 'Tóth Gergő',    45, 3000, 1),

-- TEREM 3 (Gamma konferenciaterem)
('Adatbázistervezés',               '2026-02-10 09:00:00', 'Szabó Kata',    60, 2800, 3),
('SQL JOIN gyakorlat',              '2026-02-10 10:00:00', 'Fekete Zoltán', 90, 3500, 3),
('EF Core teljesítmény',            '2026-02-10 11:30:00', 'Molnár Dani',   60, 4200, 3),

-- TEREM 5 (Epszilon előadó)
('Nyitó keynote',                   '2026-02-10 09:00:00', 'Szervezők',     90,  0, 5),
('MAUI cross-platform tippek',      '2026-02-10 10:30:00', 'Balogh Bence',  60, 3200, 5),
('Mobil UX esettanulmány',          '2026-02-10 11:30:00', 'Horváth Júlia', 60, 3000, 5),

-- TEREM 9 (Kelet prezentációs terem)
('REST API tervezés',               '2026-02-10 09:30:00', 'Varga Péter',   60, 3000, 9),
('OAuth2 és OIDC',                  '2026-02-10 10:30:00', 'Kiss Bálint',   45, 2800, 9),
('Biztonsági best practice-ek',     '2026-02-10 11:15:00', 'Papp Lilla',    60, 3100, 9);

