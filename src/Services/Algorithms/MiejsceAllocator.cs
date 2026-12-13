// Services/Algorithms/MiejsceAllocator.cs

using System;
using System.Collections.Generic;
using System.Linq;

namespace MagazynProjekt.Services.Algorithms;

public record WolneMiejsce(int MiejsceId, decimal WolnaObjetoscCm3);
public record PlanPrzydzialu(int MiejsceId, int Ilosc);

public static class MiejsceAllocator
{
    /// <summary>
    /// Kryterium 1: najpierw próbuje zmieścić całość w JEDNYM, najmniejszym
    /// wystarczającym miejscu (best-fit) — nie zajmuje dużego miejsca pod małą dostawę.
    /// Kryterium 2: jeśli żadne jedno miejsce nie wystarcza, dzieli dostawę,
    /// zapełniając od najmniejszych wolnych miejsc w górę, aż starczy pojemności.
    /// </summary>
    public static List<PlanPrzydzialu> Zaplanuj(
        int iloscDoPrzydzielenia,
        decimal objetoscJednostkowaCm3,
        IEnumerable<WolneMiejsce> wolneMiejsca)
    {
        if (objetoscJednostkowaCm3 <= 0)
            throw new InvalidOperationException("Towar nie ma ustawionej objętości jednostkowej (wymiarów).");

        var potrzebnaObjetosc = iloscDoPrzydzielenia * objetoscJednostkowaCm3;

        var posortowane = wolneMiejsca
            .Where(m => m.WolnaObjetoscCm3 > 0)
            .OrderBy(m => m.WolnaObjetoscCm3)
            .ToList();

        // --- Kryterium 1 + 2: jedno, najmniejsze wystarczające miejsce ---
        var kandydat = posortowane.FirstOrDefault(m => m.WolnaObjetoscCm3 >= potrzebnaObjetosc);
        if (kandydat is not null)
            return new List<PlanPrzydzialu> { new(kandydat.MiejsceId, iloscDoPrzydzielenia) };

        // --- Brak jednego miejsca -> podział, od najmniejszych w górę ---
        var plan = new List<PlanPrzydzialu>();
        var pozostalo = iloscDoPrzydzielenia;

        foreach (var miejsce in posortowane)
        {
            if (pozostalo <= 0) break;

            var zmieściSieSztuk = (int)Math.Floor(miejsce.WolnaObjetoscCm3 / objetoscJednostkowaCm3);
            if (zmieściSieSztuk <= 0) continue;

            var ileTu = Math.Min(zmieściSieSztuk, pozostalo);
            plan.Add(new PlanPrzydzialu(miejsce.MiejsceId, ileTu));
            pozostalo -= ileTu;
        }

        if (pozostalo > 0)
            throw new InvalidOperationException(
                $"Brak wystarczającej wolnej przestrzeni w magazynie. Nieprzydzielono {pozostalo} szt.");

        return plan;
    }
}