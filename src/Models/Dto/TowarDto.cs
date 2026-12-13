using System;

namespace MagazynProjekt.Models.Dto;

public record UstawAtrybutyTowaruRequest(
    int ProducentId,
    int RodzajId,
    string Nazwa,
    DateOnly DataProdukcji,
    int OkresWaznosciDni,
    decimal CenaSprzedazyNetto,
    decimal StawkaVat,
    int MinimalnyStan,
    decimal? MarzaProcent,
    string? KodKreskowy);

public record TowarSzczegolyWidok(
    int Id,
    string Nazwa,
    int ProducentId,
    string Producent,
    int RodzajId,
    string Rodzaj,
    string? KodKreskowy,
    decimal CenaSprzedazyNetto,
    decimal StawkaVat,
    decimal? MarzaProcent,
    int OkresWaznosciDni,
    int MinimalnyStan,
    int IloscDostepna,
    DateOnly? NajblizszaDataWaznosci,
    string? MiejsceSkladowania);

public record TowarWyszukanyWidok(
    int Id,
    string Nazwa,
    string Producent,
    string Rodzaj,
    decimal CenaSprzedazyNetto,
    decimal? MarzaProcent,
    int IloscDostepna,
    DateOnly? NajblizszaDataWaznosci,
    string? MiejsceSkladowania);

public record KryteriaWyszukiwaniaTowaru(
    string? Fraza,
    string SortujPo = "nazwa", // cena|marza|data_produkcji|data_waznosci|producent_nazwa|producent_nip|rodzaj|id|nazwa
    bool Malejaco = false);

public record EwidencjaIlosciowaWidok(
    int TowarId,
    string Nazwa,
    int StanEwidencyjny,
    int StanZablokowany,
    int StanPrzeterminowany,
    int StanDostepny);

public record EwidencjaWartosciowaWidok(
    string Poziom,      // "Towar" | "Producent" | "Magazyn"
    string Nazwa,
    decimal WartoscZakupowa);
    
    
public record UtworzTowarRequest(
    int ProducentId,
    int RodzajId,
    string Nazwa,
    int OkresWaznosciDni,
    decimal CenaSprzedazyNetto,
    decimal StawkaVat,
    int MinimalnyStan,
    string? KodKreskowy);

public record ProducentWidok(int Id, string Nazwa, string Nip);
public record NowyProducentRequest(string Nazwa, string Nip, string? Siedziba);

public record RodzajWidok(int Id, string Nazwa);
public record NowyRodzajRequest(string Nazwa);