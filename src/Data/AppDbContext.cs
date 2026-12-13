using MagazynProjekt.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace MagazynProjekt.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Pracownik> Pracownicy => Set<Pracownik>();
    public DbSet<Producent> Producenci => Set<Producent>();
    public DbSet<RodzajTowaru> RodzajeTowaru => Set<RodzajTowaru>();
    public DbSet<Towar> Towary => Set<Towar>();
    public DbSet<Dostawca> Dostawcy => Set<Dostawca>();
    public DbSet<Klient> Klienci => Set<Klient>();
    public DbSet<Magazyn> Magazyny => Set<Magazyn>();
    public DbSet<MiejsceMagazynowe> MiejscaMagazynowe => Set<MiejsceMagazynowe>();
    public DbSet<Dostawa> Dostawy => Set<Dostawa>();
    public DbSet<PozycjaDostawy> PozycjeDostawy => Set<PozycjaDostawy>();
    public DbSet<Partia> Partie => Set<Partia>();
    public DbSet<StanPartiiMiejsce> StanyPartiiMiejsce => Set<StanPartiiMiejsce>();
    public DbSet<Sprzedaz> Sprzedaze => Set<Sprzedaz>();
    public DbSet<PozycjaSprzedazy> PozycjeSprzedazy => Set<PozycjaSprzedazy>();
    public DbSet<Faktura> Faktury => Set<Faktura>();
    public DbSet<Blokada> Blokady => Set<Blokada>();
    public DbSet<DziennikOperacji> DziennikOperacji => Set<DziennikOperacji>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // ---------------- Pracownik ----------------
        b.Entity<Pracownik>(e =>
        {
            e.ToTable("pracownik");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Imie).HasColumnName("imie");
            e.Property(x => x.Nazwisko).HasColumnName("nazwisko");
            e.Property(x => x.Stanowisko).HasColumnName("stanowisko");
            e.Property(x => x.Rola).HasColumnName("rola").HasConversion<string>();
            e.Property(x => x.PrzelozonyId).HasColumnName("przelozony_id");
            e.Property(x => x.GodzinyPracy).HasColumnName("godziny_pracy");
            e.Property(x => x.DataZatrudnienia).HasColumnName("data_zatrudnienia");
            e.Property(x => x.DataWaznosciBadanLek).HasColumnName("data_waznosci_badan_lek");
            e.Property(x => x.PensjaMiesieczna).HasColumnName("pensja_miesieczna");
            e.Property(x => x.Premia).HasColumnName("premia");
            e.Property(x => x.Login).HasColumnName("login");
            e.Property(x => x.HasloHash).HasColumnName("haslo_hash");
            e.Property(x => x.WymaganaZmianaHasla).HasColumnName("wymagana_zmiana_hasla");
            e.Property(x => x.NieudaneProby).HasColumnName("nieudane_proby");
            e.Property(x => x.ZablokowaneDo).HasColumnName("zablokowane_do");
            e.Property(x => x.Aktywne).HasColumnName("aktywne");
            e.Property(x => x.DataUtworzenia).HasColumnName("data_utworzenia");

            e.HasOne(x => x.Przelozony).WithMany().HasForeignKey(x => x.PrzelozonyId);
            e.HasIndex(x => x.Login).IsUnique();
        });

        // ---------------- Producent ----------------
        b.Entity<Producent>(e =>
        {
            e.ToTable("producent");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Nazwa).HasColumnName("nazwa");
            e.Property(x => x.Nip).HasColumnName("nip");
            e.Property(x => x.Siedziba).HasColumnName("siedziba");
            e.Property(x => x.OcenaJakosci).HasColumnName("ocena_jakosci");
            e.HasIndex(x => x.Nip).IsUnique();
        });

        // ---------------- RodzajTowaru ----------------
        b.Entity<RodzajTowaru>(e =>
        {
            e.ToTable("rodzaj_towaru");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Nazwa).HasColumnName("nazwa");
            e.HasIndex(x => x.Nazwa).IsUnique();
        });

        // ---------------- Towar ----------------
        b.Entity<Towar>(e =>
        {
            e.ToTable("towar");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Nazwa).HasColumnName("nazwa");
            e.Property(x => x.ProducentId).HasColumnName("producent_id");
            e.Property(x => x.RodzajId).HasColumnName("rodzaj_id");
            e.Property(x => x.KodKreskowy).HasColumnName("kod_kreskowy");
            e.Property(x => x.CenaSprzedazyNetto).HasColumnName("cena_sprzedazy_netto");
            e.Property(x => x.StawkaVat).HasColumnName("stawka_vat");
            e.Property(x => x.MarzaProcent).HasColumnName("marza_procent");
            e.Property(x => x.OkresWaznosciDni).HasColumnName("okres_waznosci_dni");
            e.Property(x => x.MinimalnyStan).HasColumnName("minimalny_stan");
            e.Property(x => x.WagaKg).HasColumnName("waga_kg");
            e.Property(x => x.DlugoscCm).HasColumnName("dlugosc_cm");
            e.Property(x => x.SzerokoscCm).HasColumnName("szerokosc_cm");
            e.Property(x => x.WysokoscCm).HasColumnName("wysokosc_cm");
            e.Property(x => x.Aktywny).HasColumnName("aktywny");
            e.Ignore(x => x.ObjetoscJednostkowaCm3); // wyliczane w C#, nie kolumna w bazie

            e.HasOne(x => x.Producent).WithMany(p => p.Towary).HasForeignKey(x => x.ProducentId);
            e.HasOne(x => x.Rodzaj).WithMany().HasForeignKey(x => x.RodzajId);
            e.HasIndex(x => x.KodKreskowy).IsUnique();
        });

        // ---------------- Dostawca ----------------
        b.Entity<Dostawca>(e =>
        {
            e.ToTable("dostawca");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Nazwa).HasColumnName("nazwa");
            e.Property(x => x.Nip).HasColumnName("nip");
            e.Property(x => x.Adres).HasColumnName("adres");
            e.Property(x => x.Telefon).HasColumnName("telefon");
            e.Property(x => x.Email).HasColumnName("email");
            e.HasIndex(x => x.Nip).IsUnique();
        });

        // ---------------- Klient ----------------
        b.Entity<Klient>(e =>
        {
            e.ToTable("klient");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Nazwa).HasColumnName("nazwa");
            e.Property(x => x.Nip).HasColumnName("nip");
            e.Property(x => x.Adres).HasColumnName("adres");
            e.Property(x => x.StalyKlient).HasColumnName("staly_klient");
            e.Property(x => x.TypKlienta).HasColumnName("typ_klienta");
            e.Property(x => x.DataCzlonkostwa).HasColumnName("data_czlonkostwa");
            e.Property(x => x.PunktyLojalnosciowe).HasColumnName("punkty_lojalnosciowe");
            e.Property(x => x.RabatProcent).HasColumnName("rabat_procent");
            e.HasIndex(x => x.Nip).IsUnique();
        });

        // ---------------- Magazyn / MiejsceMagazynowe ----------------
        b.Entity<Magazyn>(e =>
        {
            e.ToTable("magazyn");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Nazwa).HasColumnName("nazwa");
            e.HasIndex(x => x.Nazwa).IsUnique();
        });

        b.Entity<MiejsceMagazynowe>(e =>
        {
            e.ToTable("miejsce_magazynowe");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.MagazynId).HasColumnName("magazyn_id");
            e.Property(x => x.Kod).HasColumnName("kod");
            e.Property(x => x.DlugoscCm).HasColumnName("dlugosc_cm");
            e.Property(x => x.SzerokoscCm).HasColumnName("szerokosc_cm");
            e.Property(x => x.WysokoscCm).HasColumnName("wysokosc_cm");
            e.Ignore(x => x.PojemnoscCm3); // wyliczane w C#, nie kolumna w bazie

            e.HasOne(x => x.Magazyn).WithMany(m => m.Miejsca).HasForeignKey(x => x.MagazynId);
            e.HasIndex(x => new { x.MagazynId, x.Kod }).IsUnique();
        });

        // ---------------- Dostawa / PozycjaDostawy ----------------
        b.Entity<Dostawa>(e =>
        {
            e.ToTable("dostawa");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.NumerDokumentu).HasColumnName("numer_dokumentu");
            e.Property(x => x.DostawcaId).HasColumnName("dostawca_id");
            e.Property(x => x.PracownikId).HasColumnName("pracownik_id");
            e.Property(x => x.DataDostawy).HasColumnName("data_dostawy");
            e.Property(x => x.Status).HasColumnName("status").HasConversion<string>();
            e.Property(x => x.DataZatwierdzenia).HasColumnName("data_zatwierdzenia");
            e.Property(x => x.NumerFakturyProforma).HasColumnName("numer_faktury_proforma");
            e.Property(x => x.NumerRampy).HasColumnName("numer_rampy");
            e.Property(x => x.Kierowca).HasColumnName("kierowca");
            e.Property(x => x.NrPojazdu).HasColumnName("nr_pojazdu");
            e.Property(x => x.Uwagi).HasColumnName("uwagi");

            e.HasOne(x => x.Dostawca).WithMany().HasForeignKey(x => x.DostawcaId);
            e.HasOne(x => x.Pracownik).WithMany().HasForeignKey(x => x.PracownikId);
            e.HasIndex(x => x.NumerDokumentu).IsUnique();
        });

        b.Entity<PozycjaDostawy>(e =>
        {
            e.ToTable("pozycja_dostawy");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.DostawaId).HasColumnName("dostawa_id");
            e.Property(x => x.TowarId).HasColumnName("towar_id");
            e.Property(x => x.Ilosc).HasColumnName("ilosc");
            e.Property(x => x.DataProdukcji).HasColumnName("data_produkcji");
            e.Property(x => x.CenaZakupu).HasColumnName("cena_zakupu");
            e.Property(x => x.StatusWeryfikacji).HasColumnName("status_weryfikacji").HasConversion<string>();
            e.Property(x => x.UwagiWeryfikacji).HasColumnName("uwagi_weryfikacji");

            e.HasOne(x => x.Dostawa).WithMany(d => d.Pozycje).HasForeignKey(x => x.DostawaId);
            e.HasOne(x => x.Towar).WithMany().HasForeignKey(x => x.TowarId);
        });

        // ---------------- Partia / StanPartiiMiejsce ----------------
        b.Entity<Partia>(e =>
        {
            e.ToTable("partia");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.TowarId).HasColumnName("towar_id");
            e.Property(x => x.PozycjaDostawyId).HasColumnName("pozycja_dostawy_id");
            e.Property(x => x.DataProdukcji).HasColumnName("data_produkcji");
            e.Property(x => x.OkresWaznosciDni).HasColumnName("okres_waznosci_dni");
            e.Property(x => x.DataWaznosci).HasColumnName("data_waznosci")
                .ValueGeneratedOnAddOrUpdate() // kolumna GENERATED ALWAYS STORED – nie wysyłamy jej w insertach
                .Metadata.SetAfterSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);
            e.Property(x => x.CenaZakupu).HasColumnName("cena_zakupu");
            e.Property(x => x.IloscPrzyjeta).HasColumnName("ilosc_przyjeta");
            e.Property(x => x.DataPrzyjecia).HasColumnName("data_przyjecia");

            e.HasOne(x => x.Towar).WithMany(t => t.Partie).HasForeignKey(x => x.TowarId);
            e.HasOne(x => x.PozycjaDostawy).WithOne(p => p.Partia)
                .HasForeignKey<Partia>(x => x.PozycjaDostawyId);
            e.HasIndex(x => x.PozycjaDostawyId).IsUnique();
            e.HasIndex(x => new { x.TowarId, x.DataWaznosci }); // pod FEFO
        });

        b.Entity<StanPartiiMiejsce>(e =>
        {
            e.ToTable("stan_partii_miejsce");
            e.HasKey(x => new { x.PartiaId, x.MiejsceId });
            e.Property(x => x.PartiaId).HasColumnName("partia_id");
            e.Property(x => x.MiejsceId).HasColumnName("miejsce_id");
            e.Property(x => x.Ilosc).HasColumnName("ilosc");

            e.HasOne(x => x.Partia).WithMany(p => p.Stany).HasForeignKey(x => x.PartiaId);
            e.HasOne(x => x.Miejsce).WithMany(m => m.Stany).HasForeignKey(x => x.MiejsceId);
        });

        // ---------------- Sprzedaz / PozycjaSprzedazy / Faktura ----------------
        b.Entity<Sprzedaz>(e =>
        {
            e.ToTable("sprzedaz");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.KlientId).HasColumnName("klient_id");
            e.Property(x => x.PracownikId).HasColumnName("pracownik_id");
            e.Property(x => x.DataSprzedazy).HasColumnName("data_sprzedazy");
            e.Property(x => x.TypPlatnosci).HasColumnName("typ_platnosci").HasConversion<string>();
            e.Property(x => x.RabatProcent).HasColumnName("rabat_procent");
            e.Property(x => x.SumaNetto).HasColumnName("suma_netto");
            e.Property(x => x.SumaVat).HasColumnName("suma_vat");
            e.Property(x => x.SumaBrutto).HasColumnName("suma_brutto");

            e.HasOne(x => x.Klient).WithMany().HasForeignKey(x => x.KlientId);
            e.HasOne(x => x.Pracownik).WithMany().HasForeignKey(x => x.PracownikId);
        });

        b.Entity<PozycjaSprzedazy>(e =>
        {
            e.ToTable("pozycja_sprzedazy");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.SprzedazId).HasColumnName("sprzedaz_id");
            e.Property(x => x.TowarId).HasColumnName("towar_id");
            e.Property(x => x.PartiaId).HasColumnName("partia_id");
            e.Property(x => x.MiejsceId).HasColumnName("miejsce_id");
            e.Property(x => x.Ilosc).HasColumnName("ilosc");
            e.Property(x => x.CenaNetto).HasColumnName("cena_netto");
            e.Property(x => x.StawkaVat).HasColumnName("stawka_vat");
            e.Property(x => x.CenaZakupu).HasColumnName("cena_zakupu");

            e.HasOne(x => x.Sprzedaz).WithMany(s => s.Pozycje).HasForeignKey(x => x.SprzedazId);
            e.HasOne(x => x.Towar).WithMany().HasForeignKey(x => x.TowarId);
            e.HasOne(x => x.Partia).WithMany().HasForeignKey(x => x.PartiaId);
            e.HasOne(x => x.Miejsce).WithMany().HasForeignKey(x => x.MiejsceId);
        });

        b.Entity<Faktura>(e =>
        {
            e.ToTable("faktura");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.NumerKolejny).HasColumnName("numer_kolejny").ValueGeneratedOnAdd();
            e.Property(x => x.NumerFaktury).HasColumnName("numer_faktury");
            e.Property(x => x.SprzedazId).HasColumnName("sprzedaz_id");
            e.Property(x => x.DataWystawienia).HasColumnName("data_wystawienia");
            e.Property(x => x.SumaNetto).HasColumnName("suma_netto");
            e.Property(x => x.SumaVat).HasColumnName("suma_vat");
            e.Property(x => x.SumaBrutto).HasColumnName("suma_brutto");

            e.HasOne(x => x.Sprzedaz).WithOne(s => s.Faktura).HasForeignKey<Faktura>(x => x.SprzedazId);
            e.HasIndex(x => x.NumerFaktury).IsUnique();
            e.HasIndex(x => x.SprzedazId).IsUnique();
            // UPDATE/DELETE zablokowane przez trigger trg_faktura_niezmienna w bazie.
        });

        // ---------------- Blokada ----------------
        b.Entity<Blokada>(e =>
        {
            e.ToTable("blokada");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.TowarId).HasColumnName("towar_id");
            e.Property(x => x.DataOd).HasColumnName("data_od");
            e.Property(x => x.DataDo).HasColumnName("data_do");
            e.Property(x => x.Notatka).HasColumnName("notatka");
            e.Property(x => x.ZalozylId).HasColumnName("zalozyl_id");
            e.Property(x => x.DataZalozenia).HasColumnName("data_zalozenia");
            e.Property(x => x.DataZdjecia).HasColumnName("data_zdjecia");
            e.Property(x => x.PowodZdjecia).HasColumnName("powod_zdjecia");
            e.Property(x => x.ZdjalId).HasColumnName("zdjal_id");

            e.HasOne(x => x.Towar).WithMany(t => t.Blokady).HasForeignKey(x => x.TowarId);
            e.HasOne(x => x.Zalozyl).WithMany().HasForeignKey(x => x.ZalozylId);
            e.HasOne(x => x.Zdjal).WithMany().HasForeignKey(x => x.ZdjalId);
            e.Ignore(x => x.JestAktywna);
            // EXCLUDE USING gist (brak nakładających się aktywnych blokad) egzekwowane przez bazę.
        });

        // ---------------- DziennikOperacji ----------------
        b.Entity<DziennikOperacji>(e =>
        {
            e.ToTable("dziennik_operacji");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Czas).HasColumnName("czas");
            e.Property(x => x.PracownikId).HasColumnName("pracownik_id");
            e.Property(x => x.Operacja).HasColumnName("operacja");
            e.Property(x => x.Encja).HasColumnName("encja");
            e.Property(x => x.EncjaId).HasColumnName("encja_id");
            e.Property(x => x.Opis).HasColumnName("opis");

            e.HasOne(x => x.Pracownik).WithMany().HasForeignKey(x => x.PracownikId);
            // UPDATE/DELETE zablokowane przez trigger trg_dziennik_niezmienny w bazie.
        });
    }
}