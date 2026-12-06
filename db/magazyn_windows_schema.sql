-- =====================================================================
-- System zarządzania magazynem (C#/.NET, Programowanie w środowisku Windows)
-- Schemat PostgreSQL – wyłącznie struktura, bez danych.
-- Wykonanie:  psql -U postgres -d magazyn -f magazyn_windows_schema.sql
-- =====================================================================

CREATE EXTENSION IF NOT EXISTS btree_gist;  -- potrzebne do zakazu nakładających się blokad

-- ---------------------------------------------------------------------
-- 1. Pracownicy i konta (Magazynier / Kierownik magazynu)
-- ---------------------------------------------------------------------
CREATE TABLE pracownik (
                           id                      INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                           imie                    VARCHAR(60)  NOT NULL,
                           nazwisko                VARCHAR(80)  NOT NULL,
                           stanowisko              VARCHAR(80),
                           rola                    VARCHAR(20)  NOT NULL
                               CHECK (rola IN ('MAGAZYNIER', 'KIEROWNIK')),
                           przelozony_id           INTEGER REFERENCES pracownik(id),  -- podwładni Kierownika
                           godziny_pracy           VARCHAR(40),
                           data_zatrudnienia       DATE,                              -- staż pracy liczony z tej daty
                           data_waznosci_badan_lek DATE,
                           pensja_miesieczna       NUMERIC(10,2) CHECK (pensja_miesieczna IS NULL OR pensja_miesieczna >= 0),
                           premia                  NUMERIC(10,2) CHECK (premia IS NULL OR premia >= 0),
    -- konto użytkownika
                           login                   VARCHAR(50)  NOT NULL UNIQUE,
                           haslo_hash              VARCHAR(255) NOT NULL,             -- wyłącznie hash, nigdy hasło jawne
                           wymagana_zmiana_hasla   BOOLEAN      NOT NULL DEFAULT TRUE,
                           nieudane_proby          SMALLINT     NOT NULL DEFAULT 0 CHECK (nieudane_proby >= 0),
                           zablokowane_do          TIMESTAMPTZ,                       -- blokada konta po 3 nieudanych próbach (15 min)
                           aktywne                 BOOLEAN      NOT NULL DEFAULT TRUE,
                           data_utworzenia         TIMESTAMPTZ  NOT NULL DEFAULT now()
);

-- ---------------------------------------------------------------------
-- 2. Kartoteki: producenci, rodzaje towaru, towary
-- ---------------------------------------------------------------------
CREATE TABLE producent (
                           id              INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                           nazwa           VARCHAR(150) NOT NULL,
                           nip             CHAR(10)     NOT NULL UNIQUE CHECK (nip ~ '^[0-9]{10}$'),
    siedziba        VARCHAR(255),
    ocena_jakosci   NUMERIC(3,2) CHECK (ocena_jakosci IS NULL OR ocena_jakosci BETWEEN 0 AND 5)
);

CREATE TABLE rodzaj_towaru (
                               id      INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                               nazwa   VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE towar (
                       id                  INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,  -- ID nadawane automatycznie
                       nazwa               VARCHAR(200) NOT NULL,
                       producent_id        INTEGER      NOT NULL REFERENCES producent(id),
                       rodzaj_id           INTEGER      NOT NULL REFERENCES rodzaj_towaru(id),
                       kod_kreskowy        VARCHAR(30)  UNIQUE,
                       cena_sprzedazy_netto NUMERIC(12,2) NOT NULL CHECK (cena_sprzedazy_netto > 0),
                       stawka_vat          NUMERIC(4,2) NOT NULL DEFAULT 23.00 CHECK (stawka_vat >= 0),
                       marza_procent       NUMERIC(6,2),
                       okres_waznosci_dni  INTEGER      NOT NULL CHECK (okres_waznosci_dni > 0),
                       minimalny_stan      INTEGER      NOT NULL DEFAULT 0 CHECK (minimalny_stan >= 0),
                       waga_kg             NUMERIC(10,3) CHECK (waga_kg IS NULL OR waga_kg > 0),
                       gabaryty            VARCHAR(50),
                       aktywny             BOOLEAN      NOT NULL DEFAULT TRUE
);
CREATE INDEX idx_towar_nazwa     ON towar (nazwa);
CREATE INDEX idx_towar_producent ON towar (producent_id);
CREATE INDEX idx_towar_rodzaj    ON towar (rodzaj_id);

-- ---------------------------------------------------------------------
-- 3. Kontrahenci: dostawcy, klienci
-- ---------------------------------------------------------------------
CREATE TABLE dostawca (
                          id          INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                          nazwa       VARCHAR(150) NOT NULL,
                          nip         CHAR(10)     NOT NULL UNIQUE CHECK (nip ~ '^[0-9]{10}$'),
    adres       VARCHAR(255),
    telefon     VARCHAR(30),
    email       VARCHAR(120)
);

CREATE TABLE klient (
                        id                      INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                        nazwa                   VARCHAR(150) NOT NULL,
                        nip                     CHAR(10)     NOT NULL UNIQUE CHECK (nip ~ '^[0-9]{10}$'),
    adres                   VARCHAR(255),
    -- „Stały klient sklepu” z diagramu
    staly_klient            BOOLEAN      NOT NULL DEFAULT FALSE,
    typ_klienta             VARCHAR(30),
    data_czlonkostwa        DATE,
    punkty_lojalnosciowe    INTEGER      NOT NULL DEFAULT 0 CHECK (punkty_lojalnosciowe >= 0),
    rabat_procent           NUMERIC(5,2) NOT NULL DEFAULT 0 CHECK (rabat_procent BETWEEN 0 AND 100)
);

-- ---------------------------------------------------------------------
-- 4. Magazyn i miejsca magazynowe
-- ---------------------------------------------------------------------
CREATE TABLE magazyn (
                         id      INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                         nazwa   VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE miejsce_magazynowe (
                                    id          INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                                    magazyn_id  INTEGER     NOT NULL REFERENCES magazyn(id),
                                    kod         VARCHAR(30) NOT NULL,                  -- np. A-03-02 (regał-półka)
                                    pojemnosc   INTEGER     NOT NULL CHECK (pojemnosc > 0),   -- w sztukach
                                    UNIQUE (magazyn_id, kod)
);

-- ---------------------------------------------------------------------
-- 5. Dostawy (przyjęcia)
-- ---------------------------------------------------------------------
CREATE TABLE dostawa (
                         id                      INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                         numer_dokumentu         VARCHAR(40) UNIQUE,                -- nadawany przy zatwierdzeniu
                         dostawca_id             INTEGER     NOT NULL REFERENCES dostawca(id),
                         pracownik_id            INTEGER     NOT NULL REFERENCES pracownik(id),  -- kto przyjął
                         data_dostawy            TIMESTAMPTZ NOT NULL DEFAULT now(),
                         status                  VARCHAR(20) NOT NULL DEFAULT 'ROBOCZA'
                             CHECK (status IN ('ROBOCZA', 'ZATWIERDZONA')),
                         data_zatwierdzenia      TIMESTAMPTZ,
                         numer_faktury_proforma  VARCHAR(40),
                         numer_rampy             VARCHAR(10),
                         kierowca                VARCHAR(120),
                         nr_pojazdu              VARCHAR(20),
                         uwagi                   TEXT,
                         CHECK ((status = 'ZATWIERDZONA') = (data_zatwierdzenia IS NOT NULL))
    -- Zatwierdzonej dostawy nie wolno edytować ani usuwać – egzekwowane w warstwie logiki.
);
CREATE INDEX idx_dostawa_data      ON dostawa (data_dostawy);
CREATE INDEX idx_dostawa_dostawca  ON dostawa (dostawca_id);

CREATE TABLE pozycja_dostawy (
                                 id                  INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                                 dostawa_id          INTEGER      NOT NULL REFERENCES dostawa(id),
                                 towar_id            INTEGER      NOT NULL REFERENCES towar(id),
                                 ilosc               INTEGER      NOT NULL CHECK (ilosc > 0),
                                 data_produkcji      DATE         NOT NULL,
                                 cena_zakupu         NUMERIC(12,2) NOT NULL CHECK (cena_zakupu > 0),
                                 status_weryfikacji  VARCHAR(10)  NOT NULL DEFAULT 'OCZEKUJE'
                                     CHECK (status_weryfikacji IN ('OCZEKUJE', 'OK', 'BLAD')),
                                 uwagi_weryfikacji   VARCHAR(255)
);
CREATE INDEX idx_pozycja_dostawy_dostawa ON pozycja_dostawy (dostawa_id);

-- ---------------------------------------------------------------------
-- 6. Partie i stany w miejscach magazynowych
-- ---------------------------------------------------------------------
CREATE TABLE partia (
                        id                  INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                        towar_id            INTEGER      NOT NULL REFERENCES towar(id),
                        pozycja_dostawy_id  INTEGER      NOT NULL UNIQUE REFERENCES pozycja_dostawy(id),
                        data_produkcji      DATE         NOT NULL,
                        okres_waznosci_dni  INTEGER      NOT NULL CHECK (okres_waznosci_dni > 0),  -- kopia z towaru w chwili przyjęcia
                        data_waznosci       DATE GENERATED ALWAYS AS (data_produkcji + okres_waznosci_dni) STORED,  -- zawsze wyliczana
                        cena_zakupu         NUMERIC(12,2) NOT NULL CHECK (cena_zakupu > 0),
                        ilosc_przyjeta      INTEGER      NOT NULL CHECK (ilosc_przyjeta > 0),
                        data_przyjecia      TIMESTAMPTZ  NOT NULL DEFAULT now()
);
CREATE INDEX idx_partia_towar_waznosc ON partia (towar_id, data_waznosci);  -- pod FEFO

CREATE TABLE stan_partii_miejsce (
                                     partia_id   INTEGER NOT NULL REFERENCES partia(id),
                                     miejsce_id  INTEGER NOT NULL REFERENCES miejsce_magazynowe(id),
                                     ilosc       INTEGER NOT NULL CHECK (ilosc >= 0),
                                     PRIMARY KEY (partia_id, miejsce_id)       -- jedna partia może leżeć w kilku miejscach
    -- Wiersze z ilosc = 0 nie są widoczne w bieżącym stanie (filtrowane w zapytaniach).
    -- Kontrola wolnej pojemności miejsca – w warstwie logiki.
);
CREATE INDEX idx_stan_miejsce ON stan_partii_miejsce (miejsce_id);

-- ---------------------------------------------------------------------
-- 7. Sprzedaż i faktury
-- ---------------------------------------------------------------------
CREATE TABLE sprzedaz (
                          id              INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                          klient_id       INTEGER     NOT NULL REFERENCES klient(id),
                          pracownik_id    INTEGER     NOT NULL REFERENCES pracownik(id),    -- kto wydał
                          data_sprzedazy  TIMESTAMPTZ NOT NULL DEFAULT now(),
                          typ_platnosci   VARCHAR(20) NOT NULL
                              CHECK (typ_platnosci IN ('GOTOWKA', 'KARTA', 'PRZELEW')),
                          rabat_procent   NUMERIC(5,2) NOT NULL DEFAULT 0 CHECK (rabat_procent BETWEEN 0 AND 100),
                          suma_netto      NUMERIC(14,2) NOT NULL CHECK (suma_netto >= 0),
                          suma_vat        NUMERIC(14,2) NOT NULL CHECK (suma_vat >= 0),
                          suma_brutto     NUMERIC(14,2) NOT NULL CHECK (suma_brutto >= 0)
);
CREATE INDEX idx_sprzedaz_data   ON sprzedaz (data_sprzedazy);
CREATE INDEX idx_sprzedaz_klient ON sprzedaz (klient_id);

CREATE TABLE pozycja_sprzedazy (
                                   id                  INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                                   sprzedaz_id         INTEGER      NOT NULL REFERENCES sprzedaz(id),
                                   towar_id            INTEGER      NOT NULL REFERENCES towar(id),
                                   partia_id           INTEGER      NOT NULL REFERENCES partia(id),   -- FEFO może rozbić pozycję na kilka partii
                                   miejsce_id          INTEGER      NOT NULL REFERENCES miejsce_magazynowe(id),
                                   ilosc               INTEGER      NOT NULL CHECK (ilosc > 0),
                                   cena_netto          NUMERIC(12,2) NOT NULL CHECK (cena_netto > 0),
                                   stawka_vat          NUMERIC(4,2) NOT NULL CHECK (stawka_vat >= 0),
                                   cena_zakupu         NUMERIC(12,2) NOT NULL CHECK (cena_zakupu > 0)  -- do liczenia marży w raportach
);
CREATE INDEX idx_pozycja_sprzedazy_sprzedaz ON pozycja_sprzedazy (sprzedaz_id);
CREATE INDEX idx_pozycja_sprzedazy_towar    ON pozycja_sprzedazy (towar_id);

CREATE TABLE faktura (
                         id                  INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                         numer_kolejny       BIGINT GENERATED ALWAYS AS IDENTITY UNIQUE,    -- ciągła numeracja
                         numer_faktury       VARCHAR(30) NOT NULL UNIQUE,                   -- np. FV/2026/000123
                         sprzedaz_id         INTEGER     NOT NULL UNIQUE REFERENCES sprzedaz(id),
                         data_wystawienia    TIMESTAMPTZ NOT NULL DEFAULT now(),
                         suma_netto          NUMERIC(14,2) NOT NULL,
                         suma_vat            NUMERIC(14,2) NOT NULL,
                         suma_brutto         NUMERIC(14,2) NOT NULL
);

-- ---------------------------------------------------------------------
-- 8. Blokady towaru
-- ---------------------------------------------------------------------
CREATE TABLE blokada (
                         id                  INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                         towar_id            INTEGER     NOT NULL REFERENCES towar(id),
                         data_od             DATE        NOT NULL,
                         data_do             DATE        NOT NULL,
                         notatka             TEXT        NOT NULL CHECK (length(btrim(notatka)) > 0),
                         zalozyl_id          INTEGER     NOT NULL REFERENCES pracownik(id),
                         data_zalozenia      TIMESTAMPTZ NOT NULL DEFAULT now(),
                         data_zdjecia        TIMESTAMPTZ,
                         powod_zdjecia       TEXT,
                         zdjal_id            INTEGER     REFERENCES pracownik(id),
                         CHECK (data_do >= data_od),
                         CHECK ((data_zdjecia IS NULL AND powod_zdjecia IS NULL AND zdjal_id IS NULL)
                             OR (data_zdjecia IS NOT NULL AND zdjal_id IS NOT NULL
                                 AND powod_zdjecia IS NOT NULL AND length(btrim(powod_zdjecia)) > 0)),
    -- brak nakładających się aktywnych blokad na ten sam towar
                         EXCLUDE USING gist (towar_id WITH =, daterange(data_od, data_do, '[]') WITH &&)
            WHERE (data_zdjecia IS NULL)
);
CREATE INDEX idx_blokada_towar ON blokada (towar_id);

-- ---------------------------------------------------------------------
-- 9. Dziennik operacji (kto, co, kiedy) – tylko dopisywanie
-- ---------------------------------------------------------------------
CREATE TABLE dziennik_operacji (
                                   id              BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                                   czas            TIMESTAMPTZ  NOT NULL DEFAULT now(),
                                   pracownik_id    INTEGER      REFERENCES pracownik(id),   -- NULL np. dla nieudanego logowania
                                   operacja        VARCHAR(50)  NOT NULL,                   -- np. LOGOWANIE, DOSTAWA, SPRZEDAZ, BLOKADA
                                   encja           VARCHAR(50),
                                   encja_id        BIGINT,
                                   opis            TEXT
);
CREATE INDEX idx_dziennik_czas      ON dziennik_operacji (czas);
CREATE INDEX idx_dziennik_pracownik ON dziennik_operacji (pracownik_id);

-- Wpisów dziennika i faktur nie można zmieniać ani usuwać
CREATE FUNCTION blokuj_zmiany() RETURNS trigger AS $$
BEGIN
    RAISE EXCEPTION 'Tabela % jest tylko do dopisywania (operacja % zabroniona)', TG_TABLE_NAME, TG_OP;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_dziennik_niezmienny
    BEFORE UPDATE OR DELETE ON dziennik_operacji
    FOR EACH ROW EXECUTE FUNCTION blokuj_zmiany();

CREATE TRIGGER trg_faktura_niezmienna
    BEFORE UPDATE OR DELETE ON faktura
    FOR EACH ROW EXECUTE FUNCTION blokuj_zmiany();
