// Models/Entities/MiejsceMagazynowe.cs

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MagazynProjekt.Models.Entities;

public class MiejsceMagazynowe
{
    public int Id { get; set; }
    public int MagazynId { get; set; }
    public Magazyn Magazyn { get; set; } = null!;
    public string Kod { get; set; } = null!;

    // --- ZASTĘPUJE stare "Pojemnosc" (int, sztuki) ---
    public decimal DlugoscCm { get; set; }
    public decimal SzerokoscCm { get; set; }
    public decimal WysokoscCm { get; set; }

    [NotMapped]
    public decimal PojemnoscCm3 => DlugoscCm * SzerokoscCm * WysokoscCm;

    public ICollection<StanPartiiMiejsce> Stany { get; set; } = new List<StanPartiiMiejsce>();
}