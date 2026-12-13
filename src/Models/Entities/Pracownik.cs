using System;
using MagazynProjekt.Models.Enums;

namespace MagazynProjekt.Models.Entities;

public class Pracownik
{
    public int Id { get; set; }
    public string Imie { get; set; } = null!;
    public string Nazwisko { get; set; } = null!;
    public string? Stanowisko { get; set; }
    public RolaPracownika Rola { get; set; }
    public int? PrzelozonyId { get; set; }
    public Pracownik? Przelozony { get; set; }
    public string? GodzinyPracy { get; set; }
    public DateOnly? DataZatrudnienia { get; set; }
    public DateOnly? DataWaznosciBadanLek { get; set; }
    public decimal? PensjaMiesieczna { get; set; }
    public decimal? Premia { get; set; }

    // Konto
    public string Login { get; set; } = null!;
    public string HasloHash { get; set; } = null!;
    public bool WymaganaZmianaHasla { get; set; } = true;
    public short NieudaneProby { get; set; }
    public DateTimeOffset? ZablokowaneDo { get; set; }
    public bool Aktywne { get; set; } = true;
    public DateTimeOffset DataUtworzenia { get; set; }
}