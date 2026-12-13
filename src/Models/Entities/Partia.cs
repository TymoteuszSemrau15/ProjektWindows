using System;
using System.Collections.Generic;

namespace MagazynProjekt.Models.Entities;

public class Partia
{
    public int Id { get; set; }
    public int TowarId { get; set; }
    public Towar Towar { get; set; } = null!;
    public int PozycjaDostawyId { get; set; }
    public PozycjaDostawy PozycjaDostawy { get; set; } = null!;
    public DateOnly DataProdukcji { get; set; }
    public int OkresWaznosciDni { get; set; }
    public DateOnly DataWaznosci { get; set; } // GENERATED ALWAYS – tylko do odczytu
    public decimal CenaZakupu { get; set; }
    public int IloscPrzyjeta { get; set; }
    public DateTimeOffset DataPrzyjecia { get; set; }

    public ICollection<StanPartiiMiejsce> Stany { get; set; } = new List<StanPartiiMiejsce>();
}