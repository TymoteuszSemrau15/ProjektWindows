using System;
using MagazynProjekt.Models.Enums;

namespace MagazynProjekt.Models.Entities;

public class PozycjaDostawy
{
    public int Id { get; set; }
    public int DostawaId { get; set; }
    public Dostawa Dostawa { get; set; } = null!;
    public int TowarId { get; set; }
    public Towar Towar { get; set; } = null!;
    public int Ilosc { get; set; }
    public DateOnly DataProdukcji { get; set; }
    public decimal CenaZakupu { get; set; }
    public StatusWeryfikacjiPozycji StatusWeryfikacji { get; set; } = StatusWeryfikacjiPozycji.OCZEKUJE;
    public string? UwagiWeryfikacji { get; set; }

    public Partia? Partia { get; set; }
}