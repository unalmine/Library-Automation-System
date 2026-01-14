USE KutuphaneSistemiiProje;
GO

--  ESKÝ TABLOLARI TEMÝZLE
IF OBJECT_ID('Ceza', 'U') IS NOT NULL DROP TABLE Ceza;
IF OBJECT_ID('Iade', 'U') IS NOT NULL DROP TABLE Iade;
IF OBJECT_ID('Odunc', 'U') IS NOT NULL DROP TABLE Odunc;
IF OBJECT_ID('KitapKopya', 'U') IS NOT NULL DROP TABLE KitapKopya;
IF OBJECT_ID('KitapYazar', 'U') IS NOT NULL DROP TABLE KitapYazar;
IF OBJECT_ID('Kitap', 'U') IS NOT NULL DROP TABLE Kitap;
IF OBJECT_ID('Yazar', 'U') IS NOT NULL DROP TABLE Yazar;
IF OBJECT_ID('YayinEvi', 'U') IS NOT NULL DROP TABLE YayinEvi;
IF OBJECT_ID('Kategori', 'U') IS NOT NULL DROP TABLE Kategori;
IF OBJECT_ID('Personel', 'U') IS NOT NULL DROP TABLE Personel;
IF OBJECT_ID('Uye', 'U') IS NOT NULL DROP TABLE Uye;
IF OBJECT_ID('Kullanici', 'U') IS NOT NULL DROP TABLE Kullanici;





CREATE TABLE Kullanici (
    KullaniciID INT IDENTITY(1,1) PRIMARY KEY,
    Email VARCHAR(100) UNIQUE NOT NULL,
    Sifre VARCHAR(100) NOT NULL,
    Rol VARCHAR(50) 
);


CREATE TABLE Uye (
    UyeID INT IDENTITY(1,1) PRIMARY KEY,
    KullaniciID INT NULL, 
    Ad VARCHAR(50) NOT NULL,
    Soyad VARCHAR(50) NOT NULL,
    Tel VARCHAR(20),
    Adres VARCHAR(200),
    CONSTRAINT FK_Uye_Kullanici FOREIGN KEY (KullaniciID) REFERENCES Kullanici(KullaniciID)
);


CREATE TABLE Personel (
    PersonelID INT IDENTITY(1,1) PRIMARY KEY,
    KullaniciID INT UNIQUE NULL,
    Ad VARCHAR(50) NOT NULL,
    Soyad VARCHAR(50) NOT NULL,
    Gorev VARCHAR(100),
    Tel VARCHAR(20),      -- EKLENDÝ
    Adres VARCHAR(250),   -- EKLENDÝ
    CONSTRAINT FK_Personel_Kullanici FOREIGN KEY (KullaniciID) REFERENCES Kullanici(KullaniciID)
);


CREATE TABLE Kategori (
    KategoriID INT IDENTITY(1,1) PRIMARY KEY,
    KategoriAd VARCHAR(100) NOT NULL
);

CREATE TABLE YayinEvi (
    YayinEviID INT IDENTITY(1,1) PRIMARY KEY,
    YayinEviAd VARCHAR(100) NOT NULL
);

CREATE TABLE Yazar (
    YazarID INT IDENTITY(1,1) PRIMARY KEY,
    Ad VARCHAR(50) NOT NULL,
    Soyad VARCHAR(50) NOT NULL
);

CREATE TABLE Kitap (
    KitapID INT IDENTITY(1,1) PRIMARY KEY, 
    KitapAdi VARCHAR(100) NOT NULL,
    ISBN VARCHAR(30) UNIQUE,
    YayinYili INT,
    KategoriID INT,
    YayinEviID INT,
    Stok INT DEFAULT 0, 
    CONSTRAINT FK_Kitap_Kategori FOREIGN KEY (KategoriID) REFERENCES Kategori(KategoriID),
    CONSTRAINT FK_Kitap_YayinEvi FOREIGN KEY (YayinEviID) REFERENCES YayinEvi(YayinEviID)
);

CREATE TABLE KitapYazar (
    KitapID INT,
    YazarID INT,
    PRIMARY KEY (KitapID, YazarID),
    CONSTRAINT FK_KitapYazar_Kitap FOREIGN KEY (KitapID) REFERENCES Kitap(KitapID),
    CONSTRAINT FK_KitapYazar_Yazar FOREIGN KEY (YazarID) REFERENCES Yazar(YazarID)
);


CREATE TABLE KitapKopya (
    KopyaID INT IDENTITY(1,1) PRIMARY KEY,
    KitapID INT,
    Durum VARCHAR(50), 
    Raf VARCHAR(50),
    TeminTarihi DATE,
    CONSTRAINT FK_KitapKopya_Kitap FOREIGN KEY (KitapID) REFERENCES Kitap(KitapID)
);

CREATE TABLE Odunc (
    OduncID INT IDENTITY(1,1) PRIMARY KEY,
    UyeID INT,
    KitapID INT, 
    KopyaID INT NULL, 
    OduncTarihi DATE NOT NULL,
    TahminiIadeTarihi DATE,
    Durum VARCHAR(50), 
    UzatildiMi BIT DEFAULT 0,
    CONSTRAINT FK_Odunc_Uye FOREIGN KEY (UyeID) REFERENCES Uye(UyeID),
    CONSTRAINT FK_Odunc_Kitap FOREIGN KEY (KitapID) REFERENCES Kitap(KitapID)
);


CREATE TABLE Iade (
    IadeID INT IDENTITY(1,1) PRIMARY KEY,
    OduncID INT,
    IadeTarihi DATE,
    CONSTRAINT FK_Iade_Odunc FOREIGN KEY (OduncID) REFERENCES Odunc(OduncID)
);

CREATE TABLE Ceza (
    CezaID INT IDENTITY(1,1) PRIMARY KEY,
    IadeID INT,
    CezaTutari DECIMAL(10,2),
    CONSTRAINT FK_Ceza_Iade FOREIGN KEY (IadeID) REFERENCES Iade(IadeID)
);




INSERT INTO Kullanici (Email, Sifre, Rol) VALUES 

('admin@kutup.com', '111', 'Admin'),      -- ID: 1

('personel@kutup.com', '222', 'Personel'), -- ID: 2

('ayse@gmail.com', '100', 'Uye'),          -- ID: 3

('mehmet@gmail.com', '222', 'Uye'),        -- ID: 4

('zeynep@gmail.com', '333', 'Uye'),        -- ID: 5

('ali@gmail.com', '444', 'Uye'),           -- ID: 6

('elif@gmail.com', '12345', 'Uye'),          -- ID: 7

('mert@gmail.com', '123455', 'Uye');   


INSERT INTO Personel (KullaniciID, Ad, Soyad, Gorev, Tel, Adres) VALUES 
(1, 'Melike', 'Oguz', 'Genel Müdür', '05551112233', 'Merkez Ofis'), 
(2, 'Ahmet', 'Yýlmaz', 'Kütüphane Memuru', '05324445566', 'Þube 1');



INSERT INTO Uye (KullaniciID, Ad, Soyad, Tel, Adres) VALUES 

(3, 'Ayþe', 'Kara', '05001234567', 'Ýstanbul'),

(4, 'Mehmet', 'Demir', '05002345678', 'Ankara'),

(5, 'Zeynep', 'Yýlmaz', '05003456789', 'Ýzmir'),

(6, 'Ali', 'Çetin', '05004567890', 'Bursa'), 

(7, 'Elif', 'Taþ', '05005678901', 'Antalya'),

(8, 'Mert', 'Kaya', '05006789012', 'Konya');




INSERT INTO Kategori (KategoriAd) VALUES ('Roman'), ('Bilim'), ('Tarih'), ('Psikoloji'), ('Sanat'), ('Teknoloji'), ('Felsefe'), ('Çocuk');

INSERT INTO YayinEvi (YayinEviAd) VALUES ('Can Yayýnlarý'), ('Ýþ Bankasý'), ('Yapý Kredi'), ('Pegasus'), ('Remzi'), ('Timaþ'), ('Alfa'), ('Ýthaki');

INSERT INTO Yazar (Ad, Soyad) VALUES ('Orhan', 'Pamuk'), ('Yuval Noah', 'Harari'), ('Stefan', 'Zweig'), ('Sabahattin', 'Ali'), ('Fyodor', 'Dostoyevski'), ('Albert', 'Camus'), ('J.K.', 'Rowling'), ('George', 'Orwell');




INSERT INTO Kitap (KitapAdi, ISBN, YayinYili, KategoriID, YayinEviID, Stok) VALUES

('Kýrmýzý Saçlý Kadýn', '9789750738600', 2016, 1, 1, 5),

('Sapiens', '9786053609435', 2015, 2, 2, 3),

('Satranç', '9786053321306', 1943, 1, 3, 10),

('Kürk Mantolu Madonna', '9789753638020', 1943, 1, 1, 2),

('Suç ve Ceza', '9786053609436', 1866, 1, 2, 1),

('Yabancý', '9786052955527', 1942, 1, 4, 4),

('Harry Potter', '9780747532699', 1997, 8, 8, 6),

('1984', '9780451524935', 1949, 1, 3, 8);



INSERT INTO KitapYazar (KitapID, YazarID) VALUES (1,1), (2,2), (3,3), (4,4), (5,5), (6,6), (7,7), (8,8);





INSERT INTO KitapKopya (KitapID, Durum, Raf, TeminTarihi) VALUES

(1, 'Mevcut', 'A-1', '2023-10-01'), 

(2, 'Ödünçte', 'B-1', '2023-11-03'), 

(3, 'Ödünçte', 'C-1', '2023-12-10'),

(4, 'Mevcut', 'A-2', '2023-11-01'),

(5, 'Mevcut', 'B-2', '2023-09-29'),

(6, 'Ödünçte', 'C-2', '2023-11-15'), 

(7, 'Ýade Edildi', 'D-1', '2023-11-10'),

(8, 'Mevcut', 'D-2', '2023-12-05');





INSERT INTO Odunc (UyeID, KopyaID, OduncTarihi, TahminiIadeTarihi, Durum, UzatildiMi) 

VALUES (1, 7, '2023-11-01', '2023-11-15', 'Ýade Edildi', 0);



INSERT INTO Iade (OduncID, IadeTarihi) VALUES (1, '2023-11-14'); 



INSERT INTO Odunc (UyeID, KopyaID, OduncTarihi, TahminiIadeTarihi, Durum, UzatildiMi) 

VALUES (2, 2, GETDATE(), DATEADD(day, 10, GETDATE()), 'Devam Ediyor', 0);



INSERT INTO Odunc (UyeID, KopyaID, OduncTarihi, TahminiIadeTarihi, Durum, UzatildiMi) 

VALUES (3, 3, DATEADD(day, -20, GETDATE()), DATEADD(day, -5, GETDATE()), 'Devam Ediyor', 0);



INSERT INTO Odunc (UyeID, KopyaID, OduncTarihi, TahminiIadeTarihi, Durum, UzatildiMi) 

VALUES (4, 4, '2023-10-01', '2023-10-15', 'Ýade Edildi', 0);



INSERT INTO Iade (OduncID, IadeTarihi) VALUES (4, '2023-10-20');

INSERT INTO Ceza (IadeID, CezaTutari) VALUES (2, 25.00); 



DELETE FROM Odunc WHERE UyeID = 1;


INSERT INTO Odunc (UyeID, KitapID, OduncTarihi, TahminiIadeTarihi, Durum, UzatildiMi) 
VALUES (1, 2, GETDATE(), DATEADD(day, 15, GETDATE()), 'Devam Ediyor', 0);


INSERT INTO Odunc (UyeID, KitapID, OduncTarihi, TahminiIadeTarihi, Durum, UzatildiMi) 
VALUES (1, 4, GETDATE(), DATEADD(day, 15, GETDATE()), 'Devam Ediyor', 0);


INSERT INTO Odunc (UyeID, KitapID, OduncTarihi, TahminiIadeTarihi, Durum, UzatildiMi) 
VALUES (1, 7, DATEADD(day, -20, GETDATE()), DATEADD(day, -5, GETDATE()), 'Devam Ediyor', 0);

UPDATE Kitap SET Stok = Stok - 1 WHERE KitapID IN (2, 4, 7);