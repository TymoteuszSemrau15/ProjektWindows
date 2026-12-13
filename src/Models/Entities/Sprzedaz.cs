using System;
using System.Collections.Generic;
using MagazynProjekt.Models.Enums;

namespace MagazynProjekt.Models.Entities;

public class Sprzedaz
{
    public int Id { get; set; }
    public int KlientId { get; set; }
    public Klient Klient { get; set; } = null!;
    public int PracownikId { get; set; }
    public Pracownik Pracownik { get; set; } = null!;
    public DateTimeOffset DataSprzedazy { get; set; }
    public TypPlatnosci TypPlatnosci { get; set; }
    public decimal RabatProcent { get; set; }
    public decimal SumaNetto { get; set; }
    public decimal SumaVat { get; set; }
    public decimal SumaBrutto { get; set; }

    public ICollection<PozycjaSprzedazy> Pozycje { get; set; } = new List<PozycjaSprzedazy>();
    public Faktura? Faktura { get; set; }
}