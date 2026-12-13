using System;
using System.Threading.Tasks;
using MagazynProjekt.Data;
using MagazynProjekt.Models.Entities;
using MagazynProjekt.Repositories.Interfaces;

namespace MagazynProjekt.Repositories.Implementations;

public class DziennikOperacjiRepository : IDziennikOperacjiRepository
{
    private readonly AppDbContext _context;
    public DziennikOperacjiRepository(AppDbContext context) => _context = context;

    public async Task ZapiszAsync(int? pracownikId, string operacja, string? encja = null, long? encjaId = null, string? opis = null)
    {
        // Tabela jest tylko-do-dopisywania (trigger w bazie) – wpis zapisujemy od razu, osobnym SaveChanges,
        // żeby log operacji przetrwał nawet gdyby transakcja biznesowa się nie powiodła i wymagał odrębnego zapisu.
        _context.DziennikOperacji.Add(new DziennikOperacji
        {
            Czas = DateTimeOffset.UtcNow,
            PracownikId = pracownikId,
            Operacja = operacja,
            Encja = encja,
            EncjaId = encjaId,
            Opis = opis
        });
        await _context.SaveChangesAsync();
    }
}