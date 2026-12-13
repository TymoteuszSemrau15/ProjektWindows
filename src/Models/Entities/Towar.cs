using System.Collections.Generic;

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
    public string? Gabaryty { get; set; }
    public bool Aktywny { get; set; } = true;

    public ICollection<Partia> Partie { get; set; } = new List<Partia>();
    public ICollection<Blokada> Blokady { get; set; } = new List<Blokada>();
}