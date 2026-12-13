using System;

namespace MagazynProjekt.Models.Entities;

// UWAGA: tabela niemodyfikowalna (trigger trg_faktura_niezmienna) – tylko insert.
public class Faktura
{
    public int Id { get; set; }
    public long NumerKolejny { get; set; }
    public string NumerFaktury { get; set; } = null!;
    public int SprzedazId { get; set; }
    public Sprzedaz Sprzedaz { get; set; } = null!;
    public DateTimeOffset DataWystawienia { get; set; }
    public decimal SumaNetto { get; set; }
    public decimal SumaVat { get; set; }
    public decimal SumaBrutto { get; set; }
}