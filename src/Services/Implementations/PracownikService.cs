using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MagazynProjekt.Exceptions;
using MagazynProjekt.Models.Dto;
using MagazynProjekt.Models.Entities;
using MagazynProjekt.Models.Enums;
using MagazynProjekt.Repositories.Interfaces;
using MagazynProjekt.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace MagazynProjekt.Services.Implementations;

public class PracownikService : IPracownikService
{
    private readonly IPracownikRepository _pracownicy;
    private readonly IDziennikOperacjiRepository _dziennik;
    private readonly PasswordHasher<object> _hasher = new();

    public PracownikService(IPracownikRepository pracownicy, IDziennikOperacjiRepository dziennik)
    {
        _pracownicy = pracownicy;
        _dziennik = dziennik;
    }

    public async Task<PracownikWidok> UtworzPracownikaAsync(UtworzPracownikaRequest request, int kierownikId)
    {
        if (await _pracownicy.GetByLoginAsync(request.Login) is not null)
            throw new ConflictException($"Login '{request.Login}' jest już zajęty.");

        if (!Enum.TryParse<RolaPracownika>(request.Rola, out var rola))
            throw new ValidationException("Nieprawidłowa grupa dostępowa – dozwolone: MAGAZYNIER, KIEROWNIK.");

        AuthService.WalidujSilaHasla(request.HasloPoczatkowe);

        var pracownik = new Pracownik
        {
            Imie = request.Imie,
            Nazwisko = request.Nazwisko,
            Login = request.Login,
            Stanowisko = request.Stanowisko,
            PrzelozonyId = request.PrzelozonyId,
            Rola = rola,
            WymaganaZmianaHasla = true,
            Aktywne = true,
            DataUtworzenia = DateTimeOffset.UtcNow
        };
        pracownik.HasloHash = _hasher.HashPassword(pracownik, request.HasloPoczatkowe);

        await _pracownicy.AddAsync(pracownik);
        await _pracownicy.SaveChangesAsync();
        await _dziennik.ZapiszAsync(kierownikId, "UTWORZENIE_KONTA", "pracownik", pracownik.Id,
            $"Utworzono konto {pracownik.Login} ({pracownik.Rola}).");

        return Mapuj(pracownik);
    }

    public async Task<List<PracownikWidok>> GetWszystkichAsync() =>
        (await _pracownicy.GetAllAsync()).Select(Mapuj).ToList();

    private static PracownikWidok Mapuj(Pracownik p) =>
        new(p.Id, p.Imie, p.Nazwisko, p.Rola.ToString(), p.Login, p.Aktywne);
}