using System.Collections.Generic;

namespace MagazynProjekt.Models.Entities;

public class MiejsceMagazynowe
{
    public int Id { get; set; }
    public int MagazynId { get; set; }
    public Magazyn Magazyn { get; set; } = null!;
    public string Kod { get; set; } = null!;
    public int Pojemnosc { get; set; }

    public ICollection<StanPartiiMiejsce> Stany { get; set; } = new List<StanPartiiMiejsce>();
}