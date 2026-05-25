CREATE DATABASE IF NOT EXISTS hiking_routes
	CHARACTER SET utf8mb4
	COLLATE utf8mb4_general_ci;

use hiking_routes;

DROP TABLE IF EXISTS Routes;
DROP TABLE IF EXISTS Montains;

CREATE TABLE Montains (
    id INT auto_increment PRIMARY KEY,
    name VARCHAR(100) NOT NULL
);

CREATE TABLE Routes (
    id INT auto_increment PRIMARY KEY,
    montainId INT NOT NULL,
    startLocation VARCHAR(100) NOT NULL,
    endLocation VARCHAR(100) NOT NULL,
    distance DECIMAL(4,1) NOT NULL,
    difficulty INT CHECK (difficulty BETWEEN 0 AND 5),
    elevationGain INT NOT NULL,
    constraint FK_Routes_montainId  FOREIGN KEY (montainId) REFERENCES Montains(id)
);

INSERT INTO Montains VALUES
(1,'Mátra'),
(2,'Bükk'),
(3,'Zempléni-hegység'),
(4,'Pilis'),
(5,'Vértes'),
(6,'Bakony'),
(7,'Mecsek'),
(8,'Gerecse');

INSERT INTO Routes VALUES
-- Mátra
(1,1,'Mátraháza','Kékestető',6.5,3,420),
(2,1,'Parád','Ilona-völgyi vízesés',5.4,2,180),
(3,1,'Galyatető','Piszkéstető',8.2,3,310),
(4,1,'Mátrafüred','Sástó',4.2,1,90),
(5,1,'Recsk','Bányahegy',10.5,4,610),
(6,1,'Fallóskút','Ágasvár',11.3,5,720),
(7,1,'Sirok','Kőkútpuszta',8.7,3,340),
(8,1,'Parádsasvár','Óhuta',7.8,3,260),
(9,1,'Kékestető','Mátraszentistván',9.6,4,480),
(10,1,'Galyatető','Mátraháza',7.1,2,210),

-- Bükk
(11,2,'Lillafüred','Szentlélek',7.6,3,360),
(12,2,'Szilvásvárad','Istállós-kő',8.1,4,520),
(13,2,'Miskolc','Bükkszentkereszt',12.4,4,640),
(14,2,'Répáshuta','Őserdő',5.9,2,210),
(15,2,'Bánkút','Három-kő',6.3,3,280),
(16,2,'Felsőtárkány','Vöröskő-forrás',9.7,3,410),
(17,2,'Hollóstető','Tar-kő',10.8,5,760),
(18,2,'Lillafüred','Anna-barlang',3.5,1,80),
(19,2,'Garadna','Sebesvíz',6.0,2,190),
(20,2,'Bükkszentkereszt','Hór-völgy',11.2,4,540),

-- Zempléni-hegység
(21,3,'Sátoraljaújhely','Magas-hegy',6.8,3,420),
(22,3,'Füzér','Füzéri vár',4.5,2,190),
(23,3,'Regéc','Regéci vár',7.9,3,360),
(24,3,'Telkibánya','Kőkapu',9.2,4,480),
(25,3,'Hollóháza','Milic',12.6,5,720),
(26,3,'Pálháza','Rostalló',8.3,3,310),
(27,3,'Kemence','Nagy-Milic',11.9,5,680),
(28,3,'Vágáshuta','Bózsva',6.1,2,220),
(29,3,'Füzérkomlós','Kishuta',10.4,4,530),
(30,3,'Mogyoróska','Zemplén-forrás',5.7,2,170),

-- Pilis
(31,4,'Dobogókő','Rám-szakadék',7.2,4,450),
(32,4,'Pilisszentkereszt','Pilisszántó',6.9,3,310),
(33,4,'Esztergom','Vaskapu',8.8,4,520),
(34,4,'Dömös','Prédikálószék',9.4,5,640),
(35,4,'Pilisszentlélek','Két-bükkfa-nyereg',5.6,2,210),
(36,4,'Dobogókő','Thirring-sziklák',4.3,2,160),
(37,4,'Pilisszentkereszt','Pilistető',7.5,3,390),
(38,4,'Pilisszántó','Hosszú-hegy',6.1,3,270),
(39,4,'Kesztölc','Klastrompuszta',8.0,3,340),
(40,4,'Dömös','Vadálló-kövek',6.7,4,420),

-- Vértes
(41,5,'Csákvár','Várgesztes',9.1,3,280),
(42,5,'Gánt','Bauxitföldtani Park',4.8,1,120),
(43,5,'Vérteskozma','Vitányvár',6.5,3,310),
(44,5,'Oroszlány','Majk',7.4,2,190),
(45,5,'Tatabánya','Turul-emlékmű',3.9,2,160),
(46,5,'Csákberény','Mária-szakadék',8.2,3,340),
(47,5,'Várgesztes','Körtvélyes',6.0,2,210),
(48,5,'Gánt','Csákányospuszta',10.3,4,450),
(49,5,'Pusztavám','Hajszabarna-sziklák',7.7,3,300),
(50,5,'Szár','Szép Ilonka-forrás',5.2,2,180),

-- Bakony
(51,6,'Zirc','Cuha-völgy',9.8,3,320),
(52,6,'Bakonybél','Gerence-völgy',7.5,2,240),
(53,6,'Porva','Hódos-ér',6.4,2,190),
(54,6,'Csesznek','Cseszneki vár',5.3,3,260),
(55,6,'Eplény','Ámos-hegy',8.6,3,410),
(56,6,'Tihany','Apátság',4.1,1,120),
(57,6,'Veszprém','Gulya-domb',6.9,2,230),
(58,6,'Nagyvázsony','Kinizsi-vár',7.2,3,300),
(59,6,'Bakonybél','Kőris-hegy',12.1,5,760),
(60,6,'Zirc','Római-fürdő',10.4,4,520),

-- Mecsek
(61,7,'Pécs','Misina',6.2,3,390),
(62,7,'Orfű','Abaligeti-barlang',5.7,2,180),
(63,7,'Mecseknádasd','Réka-völgy',8.4,3,320),
(64,7,'Komló','Zobákpuszta',7.9,3,360),
(65,7,'Pécsvárad','Zengő',11.5,5,680),
(66,7,'Hetvehely','Babás-szerkövek',6.8,2,210),
(67,7,'Magyaregregy','Máré-vár',5.1,2,190),
(68,7,'Kővágószőlős','Jakab-hegy',9.3,4,540),
(69,7,'Orfű','Vízfő-forrás',4.6,1,120),
(70,7,'Abaliget','Szuadó-völgy',7.4,3,330),

-- Gerecse
(71,8,'Tatabánya','Gerecse-tető',10.2,4,510),
(72,8,'Tardos','Bánya-hegy',6.7,3,280),
(73,8,'Pusztamarót','Pusztamaróti fennsík',5.8,2,190),
(74,8,'Baj','Agostyáni Arborétum',7.1,2,220),
(75,8,'Süttő','Hegyes-kő',8.9,4,430),
(76,8,'Tata','Fényes-források',4.4,1,110),
(77,8,'Vértesszőlős','Őskori lelőhely',3.6,1,90),
(78,8,'Dunaszentmiklós','Öreg-kő',9.5,4,460),
(79,8,'Környe','Somlyó-hegy',6.3,2,240),
(80,8,'Tatabánya','Turul-emlékmű',7.8,3,350);
