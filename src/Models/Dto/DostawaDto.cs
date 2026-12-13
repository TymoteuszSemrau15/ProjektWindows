using System;
using System.Collections.Generic;

namespace MagazynProjekt.Models.Dto;

public record UtworzDostaweRequest(int DostawcaId, int PracownikId, string? NumerRampy, string? Kierowca, string? NrPojazdu);

public record DodajPozycjeDostawyRequest(int TowarId, int Ilosc, DateOnly DataProdukcji, decimal CenaZakupu);

public record PrzydzielMiejsceRequest(int PozycjaDostawyId, List<PrzydzialMiejscaDto> Przydzialy);

public record PrzydzialMiejscaDto(int MiejsceId, int Ilosc);

public record ZatwierdzDostaweRequest(string? NumerFakturyProforma);

public record DostawaWidok(
    int Id,
    string? NumerDokumentu,
    string Dostawca,
    string Status,
    DateTimeOffset DataDostawy,
    List<PozycjaDostawyWidok> Pozycje);

public record PozycjaDostawyWidok(
    int Id,
    string Towar,
    int Ilosc,
    DateOnly DataProdukcji,
    decimal CenaZakupu,
    string StatusWeryfikacji,
    string? UwagiWeryfikacji);