using System;
using System.Collections.Generic;

namespace MagazynProjekt.Models.Dto;

public record UtworzDostaweRequest(int DostawcaId, string? NumerRampy, string? Kierowca, string? NrPojazdu);

public record EdytujDostaweRequest(int DostawcaId, string? NumerRampy, string? Kierowca, string? NrPojazdu, string? Uwagi);

public record DodajPozycjeDostawyRequest(int TowarId, int Ilosc, DateOnly DataProdukcji, decimal CenaZakupu);

public record PrzydzielMiejsceRequest(int PozycjaDostawyId, List<PrzydzialMiejscaDto> Przydzialy);

public record PrzydzialMiejscaDto(int MiejsceId, int Ilosc);

public record ZatwierdzDostaweRequest(string? NumerFakturyProforma);

public record DostawaWidok(
    int Id,
    string? NumerDokumentu,
    int DostawcaId,
    string Dostawca,
    string Status,
    DateTimeOffset DataDostawy,
    string? NumerRampy,
    string? Kierowca,
    string? NrPojazdu,
    List<PozycjaDostawyWidok> Pozycje);

public record PozycjaDostawyWidok(
    int Id,
    int TowarId,
    string Towar,
    int Ilosc,
    DateOnly DataProdukcji,
    decimal CenaZakupu,
    string StatusWeryfikacji,
    string? UwagiWeryfikacji,
    int PrzydzielonaIlosc,
    List<PrzydzieloneMiejsceWidok> Miejsca);

public record PrzydzieloneMiejsceWidok(
    int MiejsceId,
    string Kod,
    string Magazyn,
    int Ilosc);

public record DostawaListaWidok(
    int Id,
    string? NumerDokumentu,
    string Dostawca,
    string Status,
    DateTimeOffset DataDostawy,
    int LiczbaPozycji);

public record DostawcaWidok(int Id, string Nazwa, string Nip);

public record NowyDostawcaRequest(string Nazwa, string Nip, string? Adres, string? Telefon, string? Email);