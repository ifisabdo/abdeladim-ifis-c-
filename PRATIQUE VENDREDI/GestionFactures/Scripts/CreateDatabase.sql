-- Script SQL pour la base de données GestionFacturesDB
-- Serveur : SQL Server LocalDB

-- Création de la base de données
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'GestionFacturesDB')
BEGIN
    CREATE DATABASE GestionFacturesDB;
END
GO

USE GestionFacturesDB;
GO

-- Création de la table Factures
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = N'Factures')
BEGIN
    CREATE TABLE Factures (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Numero NVARCHAR(50) NOT NULL,
        DateFacture DATE NOT NULL,
        Montant DECIMAL(10,2) NOT NULL,
        Devise NVARCHAR(20) NOT NULL,
        DelaiPaiement NVARCHAR(50) NOT NULL,
        MoyenPaiement NVARCHAR(50) NOT NULL,
        Observation NVARCHAR(255) NULL
    );
END
GO
