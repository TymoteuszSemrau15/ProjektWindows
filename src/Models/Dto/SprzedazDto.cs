using System;
using System.Collections.Generic;

namespace MagazynProjekt.Models.Dto;

public record UtworzSprzedazRequest(
    int KlientId,
    int PracownikId,
    string TypPlatnosci, // GOTOWKA|KARTA|PRZELEW
    List<PozycjaSprzedazyRequest> Pozycje);

public record PozycjaSprzedazyRequest(int TowarId, int Ilosc);

public record SprzedazWidok(
    int Id,
    string NumerFaktury,
    DateTimeOffset DataSprzedazy,
    decimal SumaNetto,
    decimal SumaVat,
    decimal SumaBrutto,
    List<PozycjaSprzedazyWidok> Pozycje);

public record PozycjaSprzedazyWidok(string Towar, int Ilosc, decimal CenaNetto, decimal StawkaVat);