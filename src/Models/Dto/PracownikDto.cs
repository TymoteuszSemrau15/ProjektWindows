namespace MagazynProjekt.Models.Dto;

public record UtworzPracownikaRequest(
    string Imie,
    string Nazwisko,
    string Login,
    string HasloPoczatkowe,
    string Rola, // "MAGAZYNIER" | "KIEROWNIK"
    string? Stanowisko,
    int? PrzelozonyId);

public record PracownikWidok(
    int Id,
    string Imie,
    string Nazwisko,
    string Rola,
    string Login,
    bool Aktywne);