using System;
using System.Collections.Generic;

class Ksiazka
{
    // Pola
    public string tytul;
    public string autor;
    public int rokWydania;
    public string gatunek;
    public int liczbaStron;
    public string wydawnictwo;
    public string ISBN;
    public string opis;
    public List<string> recenzje;

    private bool wypozyczona;

    // Konstruktor
    public Ksiazka(string tytul, string autor, int rokWydania, string gatunek, int liczbaStron,
                   string wydawnictwo, string ISBN, string opis)
    {
        this.tytul = tytul;
        this.autor = autor;
        this.rokWydania = rokWydania;
        this.gatunek = gatunek;
        this.liczbaStron = liczbaStron;
        this.wydawnictwo = wydawnictwo;
        this.ISBN = ISBN;
        this.opis = opis;

        recenzje = new List<string>();
        wypozyczona = false;
    }

    // Metody

    public void WypiszInformacje()
    {
        Console.WriteLine("Ksiazka: " + tytul + " autor: " + autor + " rok wydania: " + rokWydania);
        Console.WriteLine("Gatunek: " + gatunek + ", Stron: " + liczbaStron + ", Wydawnictwo: " + wydawnictwo);
        Console.WriteLine("ISBN: " + ISBN);
        Console.WriteLine("Opis: " + opis);
    }

    public void Wypozycz()
    {
        if (!wypozyczona)
        {
            wypozyczona = true;
            Console.WriteLine("Ksiazka '" + tytul + "' zostala wypozyczona.");
        }
        else
        {
            Console.WriteLine("Ksiazka jest juz wypozyczona.");
        }
    }

    public void Przeczytaj()
    {
        Console.WriteLine("Czytasz ksiazke: " + tytul);
    }

    public void DodajDoListy(string lista)
    {
        Console.WriteLine("Ksiazka '" + tytul + "' dodana do listy: " + lista);
    }

    public void DodajRecenzje(string recenzja)
    {
        recenzje.Add(recenzja);
        Console.WriteLine("Dodano recenzje: " + recenzja);
    }
}