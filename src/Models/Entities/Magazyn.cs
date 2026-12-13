using System.Collections.Generic;

namespace MagazynProjekt.Models.Entities;

public class Magazyn
{
    public int Id { get; set; }
    public string Nazwa { get; set; } = null!;

    public ICollection<MiejsceMagazynowe> Miejsca { get; set; } = new List<MiejsceMagazynowe>();
}