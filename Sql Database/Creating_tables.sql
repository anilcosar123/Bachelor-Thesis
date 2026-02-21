DROP DATABASE IF EXISTS thesis_tables;
CREATE DATABASE thesis_tables;
USE thesis_tables;


CREATE TABLE Ofis_Kirtasiye(
	barcode DECIMAL(13) NOT NULL,
	item_code VARCHAR(50) NOT NULL,
	item_name VARCHAR(100) NOT NULL,
	brand VARCHAR(50),
	price DECIMAL(9,2) NOT NULL DEFAULT 0,
	stock_quantity INT,
	taxes INT(2) NOT NULL,
	description TEXT
);

CREATE TABLE Okul_Kirtasiye(
	barcode DECIMAL(13) NOT NULL,
	item_code VARCHAR(50) NOT NULL,
	item_name VARCHAR(100) NOT NULL,
	brand VARCHAR(50),
	price DECIMAL(9,2) NOT NULL DEFAULT 0,
	stock_quantity INT,
	taxes INT(2) NOT NULL,
	description TEXT
);

CREATE TABLE Kagit_Urunleri(
	barcode DECIMAL(13) NOT NULL,
	item_code VARCHAR(50) NOT NULL,
	item_name VARCHAR(100) NOT NULL,
	brand VARCHAR(50),
	price DECIMAL(9,2) NOT NULL DEFAULT 0,
	stock_quantity INT,
	taxes INT(2) NOT NULL,
	description TEXT
);

CREATE TABLE Dosyalama_ve_Arsivleme(
	barcode DECIMAL(13) NOT NULL,
	item_code VARCHAR(50) NOT NULL,
	item_name VARCHAR(100) NOT NULL,
	brand VARCHAR(50),
	price DECIMAL(9,2) NOT NULL DEFAULT 0,
	stock_quantity INT,
	taxes INT(2) NOT NULL,
	description TEXT
);

CREATE TABLE Kalem_ve_Yazi_Gerecleri(
	barcode DECIMAL(13) NOT NULL,
	item_code VARCHAR(50) NOT NULL,
	item_name VARCHAR(100) NOT NULL,
	brand VARCHAR(50),
	price DECIMAL(9,2) NOT NULL DEFAULT 0,
	stock_quantity INT,
	taxes INT(2) NOT NULL,
	description TEXT
);

CREATE TABLE Yazi_Tahtasi_ve_Aksesuarlari(
	barcode DECIMAL(13) NOT NULL,
	item_code VARCHAR(50) NOT NULL,
	item_name VARCHAR(100) NOT NULL,
	brand VARCHAR(50),
	price DECIMAL(9,2) NOT NULL DEFAULT 0,
	stock_quantity INT,
	taxes INT(2) NOT NULL,
	description TEXT
);

CREATE TABLE Sanatsal_Malzemeler(
	barcode DECIMAL(13) NOT NULL,
	item_code VARCHAR(50) NOT NULL,
	item_name VARCHAR(100) NOT NULL,
	brand VARCHAR(50),
	price DECIMAL(9,2) NOT NULL DEFAULT 0,
	stock_quantity INT,
	taxes INT(2) NOT NULL,
	description TEXT
);

CREATE TABLE Defter_ve_Ajanda(
	barcode DECIMAL(13) NOT NULL,
	item_code VARCHAR(50) NOT NULL,
	item_name VARCHAR(100) NOT NULL,
	brand VARCHAR(50),
	price DECIMAL(9,2) NOT NULL DEFAULT 0,
	stock_quantity INT,
	taxes INT(2) NOT NULL,
	description TEXT
);



























































































































