// Models/Entities/Towar.cs

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MagazynProjekt.Models.Entities;

public class Towar
{
    public int Id { get; set; }
    public string Nazwa { get; set; } = null!;
    public int ProducentId { get; set; }
    public Producent Producent { get; set; } = null!;
    public int RodzajId { get; set; }
    public RodzajTowaru Rodzaj { get; set; } = null!;
    public string? KodKreskowy { get; set; }
    public decimal CenaSprzedazyNetto { get; set; }
    public decimal StawkaVat { get; set; } = 23.00m;
    public decimal? MarzaProcent { get; set; }
    public int OkresWaznosciDni { get; set; }
    public int MinimalnyStan { get; set; }
    public decimal? WagaKg { get; set; }
    public bool Aktywny { get; set; } = true;

    // --- NOWE: wymiary pojedynczej sztuki towaru (cm) ---
    public decimal DlugoscCm { get; set; }
    public decimal SzerokoscCm { get; set; }
    public decimal WysokoscCm { get; set; }

    // Objętość jednej sztuki — wyliczana, nie zapisywana w bazie
    [NotMapped]
    public decimal ObjetoscJednostkowaCm3 => DlugoscCm * SzerokoscCm * WysokoscCm;

    public ICollection<Partia> Partie { get; set; } = new List<Partia>();
    public ICollection<Blokada> Blokady { get; set; } = new List<Blokada>();
}