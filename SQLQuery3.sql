CREATE DATABASE AracKiralamaDB;
GO
USE AracKiralamaDB;
GO

CREATE TABLE Personeller (
    PersonelID INT IDENTITY(1,1) PRIMARY KEY,
    AdSoyad NVARCHAR(100) NOT NULL,
    KullaniciAdi NVARCHAR(50) NOT NULL UNIQUE,
    Sifre NVARCHAR(100) NOT NULL,
    Rol NVARCHAR(30) NOT NULL DEFAULT 'Personel'
);

CREATE TABLE Musteriler (
    MusteriID INT IDENTITY(1,1) PRIMARY KEY,
    TCKimlikNo CHAR(11) NOT NULL UNIQUE,
    AdSoyad NVARCHAR(100) NOT NULL,
    Telefon NVARCHAR(20) NOT NULL,
    EhliyetNo NVARCHAR(30) NOT NULL,
    Email NVARCHAR(100) NULL
);

CREATE TABLE Araclar (
    AracID INT IDENTITY(1,1) PRIMARY KEY,
    Plaka NVARCHAR(15) NOT NULL UNIQUE,
    Marka NVARCHAR(50) NOT NULL,
    Model NVARCHAR(50) NOT NULL,
    Yil INT NOT NULL,
    GunlukUcret DECIMAL(10,2) NOT NULL CHECK (GunlukUcret > 0),
    Durum NVARCHAR(20) NOT NULL DEFAULT 'Müsait'
        CHECK (Durum IN ('Müsait', 'Kirada', 'Bakımda'))
);

CREATE TABLE Kiralamalar (
    KiralamaID INT IDENTITY(1,1) PRIMARY KEY,
    MusteriID INT NOT NULL,
    AracID INT NOT NULL,
    PersonelID INT NOT NULL,
    AlisTarihi DATE NOT NULL,
    TeslimTarihi DATE NOT NULL,
    ToplamTutar DECIMAL(10,2) NOT NULL,
    TeslimEdildiMi BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Kiralamalar_Musteriler FOREIGN KEY (MusteriID) REFERENCES Musteriler(MusteriID),
    CONSTRAINT FK_Kiralamalar_Araclar FOREIGN KEY (AracID) REFERENCES Araclar(AracID),
    CONSTRAINT FK_Kiralamalar_Personeller FOREIGN KEY (PersonelID) REFERENCES Personeller(PersonelID),
    CONSTRAINT CHK_TarihSiralama CHECK (TeslimTarihi >= AlisTarihi)
);