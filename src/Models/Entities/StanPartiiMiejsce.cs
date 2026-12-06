namespace MagazynProjekt.Models.Entities;

// Klucz złożony (PartiaId, MiejsceId) – bez osobnego Id
public class StanPartiiMiejsce
{
    public int PartiaId { get; set; }
    public Partia Partia { get; set; } = null!;
    public int MiejsceId { get; set; }
    public MiejsceMagazynowe Miejsce { get; set; } = null!;
    public int Ilosc { get; set; }
}