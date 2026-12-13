using System;

namespace MagazynProjekt.Models.Entities;

public class Blokada
{
    public int Id { get; set; }
    public int TowarId { get; set; }
    public Towar Towar { get; set; } = null!;
    public DateOnly DataOd { get; set; }
    public DateOnly DataDo { get; set; }
    public string Notatka { get; set; } = null!;
    public int ZalozylId { get; set; }
    public Pracownik Zalozyl { get; set; } = null!;
    public DateTimeOffset DataZalozenia { get; set; }
    public DateTimeOffset? DataZdjecia { get; set; }
    public string? PowodZdjecia { get; set; }
    public int? ZdjalId { get; set; }
    public Pracownik? Zdjal { get; set; }
    
    
    public bool JestAktywna =>
        DataZdjecia == null
        && DataOd <= DateOnly.FromDateTime(DateTime.UtcNow)
        && DataDo >= DateOnly.FromDateTime(DateTime.UtcNow);
}