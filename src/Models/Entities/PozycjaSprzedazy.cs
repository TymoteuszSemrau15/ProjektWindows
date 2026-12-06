namespace MagazynProjekt.Models.Entities;

public class PozycjaSprzedazy
{
    public int Id { get; set; }
    public int SprzedazId { get; set; }
    public Sprzedaz Sprzedaz { get; set; } = null!;
    public int TowarId { get; set; }
    public Towar Towar { get; set; } = null!;
    public int PartiaId { get; set; }
    public Partia Partia { get; set; } = null!;
    public int MiejsceId { get; set; }
    public MiejsceMagazynowe Miejsce { get; set; } = null!;
    public int Ilosc { get; set; }
    public decimal CenaNetto { get; set; }
    public decimal StawkaVat { get; set; }
    public decimal CenaZakupu { get; set; }
}