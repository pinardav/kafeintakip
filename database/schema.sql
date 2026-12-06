PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS kullanicilar (
  id INTEGER PRIMARY KEY,
  boy REAL NOT NULL CHECK (boy > 0),
  kilo REAL NOT NULL CHECK (kilo > 0),
  yas INTEGER NOT NULL CHECK (yas>0),
  cinsiyet INTEGER NOT NULL CHECK (cinsiyet IN (0,1)),
  uykusaati TEXT NOT NULL,
  sigara INTEGER NOT NULL CHECK (sigara IN (0,1)),
  hamilehormon INTEGER NOT NULL CHECK (hamilehormon IN (0,1)),
  hassasiyet INTEGER NOT NULL CHECK (hassasiyet IN (0, 1))
);

CREATE TABLE IF NOT EXISTS kategoriler (
 id INTEGER PRIMARY KEY,
 kategoriler TEXT NOT NULL UNIQUE,
 carpanlar REAL NOT NULL CHECK (carpanlar > 0)
);

CREATE TABLE IF NOT EXISTS urunler (
 id INTEGER PRIMARY KEY,
 urun TEXT NOT NULL UNIQUE,
 birim REAL NOT NULL CHECK (birim >=0)
);

CREATE TABLE IF NOT EXISTS tuketimler (
    id INTEGER PRIMARY KEY,
    kullanici_id INTEGER NOT NULL,
    tuketilenurun INTEGER NOT NULL,
    birim TEXT NOT  NULL CHECK (birim IN ('ml', 'gram', 'adet')),
    miktar REAL NOT NULL CHECK (miktar > 0),
    kafeinmg REAL NOT NULL CHECK (kafeinmg >0),
    saat_tarih TEXT NOT NULL,

    FOREIGN KEY (kullanici_id) REFERENCES kullanicilar(id),
    FOREIGN KEY (kullanici_id) REFERENCES kullanicilar(id)
);


