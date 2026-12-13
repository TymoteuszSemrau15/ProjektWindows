using System;
using System.Collections.Generic;
using MagazynProjekt.Models.Enums;

namespace MagazynProjekt.Models.Entities;

public class Dostawa
{
    public int Id { get; set; }
    public string? NumerDokumentu { get; set; }
    public int DostawcaId { get; set; }
    public Dostawca Dostawca { get; set; } = null!;
    public int PracownikId { get; set; }
    public Pracownik Pracownik { get; set; } = null!;
    public DateTimeOffset DataDostawy { get; set; }
    public StatusDostawy Status { get; set; } = StatusDostawy.ROBOCZA;
    public DateTimeOffset? DataZatwierdzenia { get; set; }
    public string? NumerFakturyProforma { get; set; }
    public string? NumerRampy { get; set; }
    public string? Kierowca { get; set; }
    public string? NrPojazdu { get; set; }
    public string? Uwagi { get; set; }

    public ICollection<PozycjaDostawy> Pozycje { get; set; } = new List<PozycjaDostawy>();
}