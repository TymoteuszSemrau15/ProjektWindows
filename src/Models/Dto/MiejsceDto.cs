using System.Collections.Generic;

namespace MagazynProjekt.Models.Dto;

public record UtworzMiejsceRequest(
    int MagazynId,
    string Kod,
    decimal DlugoscCm,
    decimal SzerokoscCm,
    decimal WysokoscCm);

public record MiejsceWidok(
    int Id,
    string Kod,
    string Magazyn,
    decimal PojemnoscCm3,
    decimal ZajeteCm3,
    decimal WolneCm3,
    List<TowarWMiejscuWidok> Towary);

public record TowarWMiejscuWidok(
    int TowarId,
    string Towar,
    int Ilosc);

public record MagazynWidok(int Id, string Nazwa);

public record NowyMagazynRequest(string Nazwa);