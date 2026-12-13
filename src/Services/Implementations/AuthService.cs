using System;
using System.Linq;
using System.Threading.Tasks;
using MagazynProjekt.Exceptions;
using MagazynProjekt.Models.Dto;
using MagazynProjekt.Repositories.Interfaces;
using MagazynProjekt.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace MagazynProjekt.Services.Implementations;

public class AuthService : IAuthService
{
    private const int MaxNieudanychProb = 3;
    private static readonly TimeSpan CzasBlokady = TimeSpan.FromMinutes(15);

    private readonly IPracownikRepository _pracownicy;
    private readonly IDziennikOperacjiRepository _dziennik;
    private readonly PasswordHasher<object> _hasher = new();

    public AuthService(IPracownikRepository pracownicy, IDziennikOperacjiRepository dziennik)
    {
        _pracownicy = pracownicy;
        _dziennik = dziennik;
    }

    public async Task<LoginResponse> ZalogujAsync(LoginRequest request)
    {
        var pracownik = await _pracownicy.GetByLoginAsync(request.Login);
        if (pracownik is null || !pracownik.Aktywne)
        {
            await _dziennik.ZapiszAsync(null, "LOGOWANIE_NIEUDANE", opis: $"Nieznany login: {request.Login}");
            throw new InvalidCredentialsException();
        }

        if (pracownik.ZablokowaneDo is { } zablokowaneDo && zablokowaneDo > DateTimeOffset.UtcNow)
        {
            throw new AccountLockedException(zablokowaneDo);
        }

        var wynik = _hasher.VerifyHashedPassword(pracownik, pracownik.HasloHash, request.Haslo);
        if (wynik == PasswordVerificationResult.Failed)
        {
            pracownik.NieudaneProby++;
            if (pracownik.NieudaneProby >= MaxNieudanychProb)
            {
                pracownik.ZablokowaneDo = DateTimeOffset.UtcNow.Add(CzasBlokady);
                pracownik.NieudaneProby = 0;
            }
            await _pracownicy.SaveChangesAsync();
            await _dziennik.ZapiszAsync(pracownik.Id, "LOGOWANIE_NIEUDANE", "pracownik", pracownik.Id);
            throw new InvalidCredentialsException();
        }

        pracownik.NieudaneProby = 0;
        pracownik.ZablokowaneDo = null;
        await _pracownicy.SaveChangesAsync();
        await _dziennik.ZapiszAsync(pracownik.Id, "LOGOWANIE", "pracownik", pracownik.Id);

        return new LoginResponse(
            pracownik.Id,
            $"{pracownik.Imie} {pracownik.Nazwisko}",
            pracownik.Rola.ToString(),
            pracownik.WymaganaZmianaHasla);
    }

    public async Task ZmienHasloAsync(int pracownikId, ZmianaHaslaRequest request)
    {
        var pracownik = await _pracownicy.GetByIdAsync(pracownikId)
            ?? throw new NotFoundException("Nie znaleziono pracownika.");

        var wynik = _hasher.VerifyHashedPassword(pracownik, pracownik.HasloHash, request.StareHaslo);
        if (wynik == PasswordVerificationResult.Failed)
            throw new InvalidCredentialsException();

        WalidujSilaHasla(request.NoweHaslo);

        pracownik.HasloHash = _hasher.HashPassword(pracownik, request.NoweHaslo);
        pracownik.WymaganaZmianaHasla = false;
        await _pracownicy.SaveChangesAsync();
        await _dziennik.ZapiszAsync(pracownik.Id, "ZMIANA_HASLA", "pracownik", pracownik.Id);
    }

    /// Co najmniej 8 znaków, mała i duża litera, cyfra, znak specjalny (wymaganie z UC01/UC07).
    public static void WalidujSilaHasla(string haslo)
    {
        if (haslo.Length < 8
            || !haslo.Any(char.IsLower)
            || !haslo.Any(char.IsUpper)
            || !haslo.Any(char.IsDigit)
            || haslo.All(char.IsLetterOrDigit))
        {
            throw new ValidationException(
                "Hasło musi mieć min. 8 znaków oraz zawierać małą i dużą literę, cyfrę i znak specjalny.");
        }
    }
}