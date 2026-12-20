using Gastino.Models.Entities;

namespace Gastino.PlacesSeeder.Helpers;

internal static class SampleDataGenerator
{
    private static readonly (string FuelType, decimal MinimumPrice, decimal MaximumPrice)[] FuelTypes =
    [
        ("PB95", 5.80m, 6.50m),
        ("PB98", 6.20m, 7.00m),
        ("ON", 5.90m, 6.60m),
        ("ON+", 6.30m, 7.10m),
        ("LPG", 2.80m, 3.40m)
    ];

    private static readonly (string Author, string Comment)[] ReviewSamples =
    [
        // Pozytywne - Obsługa i atmosfera
        ("Anna K.", "Miła obsługa i sprawne tankowanie."),
        ("Michał W.", "Stacja czysta, ceny przy dystrybutorze zgodne z tymi na pylonie."),
        ("Katarzyna P.", "Dobry dojazd i wygodny wjazd na stację."),
        ("Tomasz L.", "Tankowanie przebiegło bez problemów, sklep dobrze zaopatrzony."),
        ("Jakub M.", "Czyste stanowiska i łatwy dostęp do kompresora."),
        ("Ewa R.", "Przyzwoite ceny i duży wybór produktów w sklepie."),
        ("Piotr Z.", "Dobry punkt na szybki postój w trasie."),
        ("Krzysztof N.", "Pracownicy bardzo mili i pomocni. Polecam!"),
        ("Justyna D.", "Szybka obsługa pomimo dużego ruchu."),
        ("Marek S.", "Stacja nowocześnie wyposażona, łatwy podjazd z autostrady."),
        ("Agnieszka W.", "Zawsze uśmiech i profesjonalizm. Polecam serdecznie."),
        ("Rafał B.", "Czysty lokal, schludne pomieszenia sanitarne."),

        // Pozytywne - Ceny i oferta
        ("Renata L.", "Konkurencyjne ceny, atrakcyjne promocje."),
        ("Dariusz K.", "Dobry wybór artykułów spożywczych i napojów."),
        ("Marta P.", "Ceny paliwa zawsze w średniej krajowej."),
        ("Stanisław G.", "Wiele marek paliw do wyboru. Godz. otwarcia doskonałe."),
        ("Barbara H.", "Programy lojalnościowe sprawiają, że warto tu wracać."),
        ("Łukasz T.", "Kawę z ich automatu pije się z przyjemnością."),

        // Mieszane - Niewielkie minusy
        ("Paulina S.", "Obsługa mogłaby być szybsza, ale poza tym wszystko w porządku."),
        ("Irena C.", "Niezła stacja, brakuje mi tylko większej liczby kas."),
        ("Grzegorz J.", "Zasadniczo dobrze, ale czasem bywają problemy z kasą."),
        ("Urszula M.", "Obsługa przyjazna, chociaż w szczycie może być długa kolejka."),
        ("Sławomir D.", "Prawa obsługa, ale brakuje bardziej wygodnych miejsc do czekania."),

        // Mieszane - Konkretne opisy
        ("Zofia F.", "Stacja czyszcze się, paliwo ok, ale brakuje tu nowoczesności."),
        ("Kamil R.", "Średnia obsługa, średnie ceny. Nic specjalnego."),
        ("Halina B.", "Mogę tu zatankować, ale wolę konkurencję kilka km dalej."),
        ("Witold K.", "Paliwo OK, ale stacja wymaga remontu i odświeżenia."),

        // Negatywne - Obsługa
        ("Bogdan Z.", "Obsługa niegrzeczna i oziębła."),
        ("Lidia J.", "Długo czekałem, pracownikiem się zbyt zajęty."),
        ("Ryszard M.", "Obsługa zniechęcająca, więcej już nie wracam."),
        ("Helena W.", "Pracownik był nieuprzejmy przy płaceniu."),

        // Negatywne - Stan techniczny
        ("Tadeusz S.", "Stacja brudna i zaniedbana."),
        ("Danuta O.", "Urządzenie do tankowania nie działało prawidłowo."),
        ("Zdzisław L.", "Czyszcze, ale klimatyzacja nie działa latem."),
        ("Marianna T.", "Przecieki pod dystrybutorami. Niehigieniczne."),

        // Negatywne - Ceny
        ("Eugeniusz K.", "Ceny są wyższe niż u konkurencji. Nie polecam."),
        ("Wanda C.", "Tankowałem raz. Po cenach już nigdy."),
        ("Stanisław R.", "Rezygnuję z tej stacji ze względu na marżę."),

        // Specjalistyczne
        ("Jakub P.", "Obsługa motorów i opon na wysokim poziomie."),
        ("Małgorzata N.", "Automat do kawy najlepszy w okolicy."),
        ("Bolesław G.", "Punktu ładowania dla EV czekałem tygodniami. Wreszcie!"),
        ("Zofia S.", "Mogę tu sprzedać rzeczy z bagażnika? Fajny pomysł!"),
        ("Ludwik Z.", "WiFi bezpłatny, prysznic dostępny. Nieźle!"),

        // Praktyczne
        ("Arkadiusz W.", "Łatwo znaleźć stację ze względu na baner i oświetlenie."),
        ("Ksenia M.", "Zbyt blisko innej stacji, utrudnia dostęp."),
        ("Feliks H.", "Niewyraźne znaki informacyjne na wjeździe."),
        ("Izabela K.", "Parking przy stacji zawsze pełny."),
        ("Konrad L.", "Parking bezpłatny, co cieszy! Ale mały."),
        ("Natalia D.", "Łatwy dojazd z obu stron drogi."),

        // Konkretne doświadczenia
        ("Waldemar R.", "Pamiętam, jak tankowałem tu pół roku temu. Stacja się poprawiła."),
        ("Alina J.", "Co druga wizyta - problem z wydaniem piekarni. Irytujące."),
        ("Zygmunt P.", "Tankuję tu codziennie w drodze do pracy. Niezawodnie."),
        ("Jolanta G.", "Stacja zmienia właściciela? Czekam na zmiany."),
        ("Mieczysław L.", "Stałym klientem od trzech lat. Zadowolony."),
        ("Renata B.", "Obsługa nie zmieniła się - zawsze ta sama pani, zawsze miła."),

        // Rekomendacje
        ("Edmund K.", "Polecam wszystkim z pewnością. Solidna robota."),
        ("Genowefa S.", "Nie polecam. Są znacznie lepsze alternatywy."),
        ("Igor M.", "Wśród trzech stacji w mieście - ta średnia."),
        ("Joanna C.", "Jeśli będę w okolicy, to tankuję tu z wyboru.")
    ];

    public static List<FuelPriceEntity> CreateFuelPrices()
    {
        var count = Random.Shared.Next(3, FuelTypes.Length + 1);

        return FuelTypes
            .OrderBy(_ => Random.Shared.Next())
            .Take(count)
            .Select(fuel => new FuelPriceEntity
            {
                FuelType = fuel.FuelType,
                PricePerLiter = Random.Shared.Next(
                    (int)(fuel.MinimumPrice * 100),
                    (int)(fuel.MaximumPrice * 100) + 1) / 100m,
                LastUpdated = DateTime.UtcNow.AddHours(-Random.Shared.Next(1, 73)),
                Source = "Dane przykładowe"
            })
            .ToList();
    }

    public static List<ReviewEntity> CreateReviews()
    {
        var count = Random.Shared.Next(5, 12);

        return ReviewSamples
            .OrderBy(_ => Random.Shared.Next())
            .Take(count)
            .Select(review => new ReviewEntity
            {
                Author = review.Author,
                Rating = Random.Shared.Next(7, 11) / 2.0,
                Comment = review.Comment,
                CreatedAt = DateTime.UtcNow.AddDays(-Random.Shared.Next(1, 181))
            })
            .ToList();
    }
}
