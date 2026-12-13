using System;

namespace MagazynProjekt.Models.Entities;

// UWAGA: tabela niemodyfikowalna (trigger trg_dziennik_niezmienny) – tylko insert.
public class DziennikOperacji
{
    public long Id { get; set; }
    public DateTimeOffset Czas { get; set; }
    public int? PracownikId { get; set; }
    public Pracownik? Pracownik { get; set; }
    public string Operacja { get; set; } = null!;
    public string? Encja { get; set; }
    public long? EncjaId { get; set; }
    public string? Opis { get; set; }
}