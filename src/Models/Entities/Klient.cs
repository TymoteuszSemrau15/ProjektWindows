using System;

namespace MagazynProjekt.Models.Entities;

public class Klient
{
    public int Id { get; set; }
    public string Nazwa { get; set; } = null!;
    public string Nip { get; set; } = null!;
    public string? Adres { get; set; }
    public bool StalyKlient { get; set; }
    public string? TypKlienta { get; set; }
    public DateOnly? DataCzlonkostwa { get; set; }
    public int PunktyLojalnosciowe { get; set; }
    public decimal RabatProcent { get; set; }
}