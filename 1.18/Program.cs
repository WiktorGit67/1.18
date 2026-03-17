class Program
{
    static void Main(string[] args)
    {
        Ksiazka ksiazka1 = new Ksiazka(
            "Wiedzmin: Krew Elfow",
            "Andrzej Sapkowski",
            1994,
            "Fantasy",
            320,
            "SuperNOWA",
            "9788374800000",
            "Trzecia ksiazka z sagi o Geralcie z Rivii."
        );

        ksiazka1.WypiszInformacje();
        ksiazka1.Wypozycz();
        ksiazka1.Przeczytaj();
        ksiazka1.DodajDoListy("Do przeczytania");
        ksiazka1.DodajRecenzje("Fantastyczna ksiazka, polecam wszystkim fanom fantasy!");
    }
}