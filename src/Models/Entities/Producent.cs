using System.Collections.Generic;

namespace MagazynProjekt.Models.Entities;

public class Producent
{
    public int Id { get; set; }
    public string Nazwa { get; set; } = null!;
    public string Nip { get; set; } = null!;
    public string? Siedziba { get; set; }
    public decimal? OcenaJakosci { get; set; }

    public ICollection<Towar> Towary { get; set; } = new List<Towar>();
}