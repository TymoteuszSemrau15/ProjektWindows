using System;

namespace MagazynProjekt.Models.Dto;

public record RaportSprzedazyRequest(DateOnly DataOd, DateOnly DataDo, string GrupujPo); // "produkty" | "klienci"
public record RaportDostawRequest(DateOnly DataOd, DateOnly DataDo, string GrupujPo);    // "produkty" | "dostawcy" | "pracownik"

public record WierszRaportuSprzedazy(string Klucz, int IloscLubLiczbaTransakcji, decimal Wartosc, decimal? Marza);
public record WierszRaportuDostaw(string Klucz, int IloscLubLiczbaDostaw, decimal Wartosc);