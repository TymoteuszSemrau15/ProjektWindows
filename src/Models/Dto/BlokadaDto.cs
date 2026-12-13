using System;

namespace MagazynProjekt.Models.Dto;

public record ZalozBlokadeRequest(int TowarId, DateOnly DataOd, DateOnly DataDo, string Notatka, int ZalozylId);

public record ZdejmijBlokadeRequest(string PowodZdjecia, int ZdjalId);

public record BlokadaWidok(
    int Id,
    string Towar,
    DateOnly DataOd,
    DateOnly DataDo,
    string Notatka,
    bool Aktywna,
    DateTimeOffset? DataZdjecia,
    string? PowodZdjecia);