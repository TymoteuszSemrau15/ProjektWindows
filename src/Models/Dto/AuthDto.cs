namespace MagazynProjekt.Models.Dto;

public record LoginRequest(string Login, string Haslo);

public record LoginResponse(int PracownikId, string ImieNazwisko, string Rola, bool WymaganaZmianaHasla);

public record ZmianaHaslaRequest(string StareHaslo, string NoweHaslo);