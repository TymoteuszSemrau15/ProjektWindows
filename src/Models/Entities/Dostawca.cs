namespace MagazynProjekt.Models.Entities;

public class Dostawca
{
    public int Id { get; set; }
    public string Nazwa { get; set; } = null!;
    public string Nip { get; set; } = null!;
    public string? Adres { get; set; }
    public string? Telefon { get; set; }
    public string? Email { get; set; }
}