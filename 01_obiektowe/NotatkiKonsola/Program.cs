//Klasa = Notatka
//opi s= Reprezentuje pojedyncza notatke z tytułem i treścią oraz automatycznym identyfikatorem.
//pola = licznik(static), id,tytul,tresc
//metody = wyswietl,diagnostyka
//numer autora = Patryk Wiatr
using System;
namespace NonatkiKonsola
{
    class Notatka
    {
        private static int _licznik = 0;
        private int id;
        protected string tytul;
        protected string tresc;

        public Notatka(string tytul, string tresc)
        {
            _licznik++;
            id = _licznik;
            this.tytul = tytul;
            this.tresc = tresc;
        }
        public void wyswietl()
        {
            Console.WriteLine("tytul = " + tytul);
            Console.WriteLine("tresc = " + tresc);
        }
        public void diagnostyka()
        {
            Console.WriteLine($"{_licznik};{id};{tytul};{tresc}");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Notatka n1 = new Notatka("Dzien tygodnia", "Poniedzialek");
            Notatka n2 = new Notatka("Miesiac", "Wrzesien");

            n1.wyswietl();
            n1.diagnostyka();
            Console.WriteLine();
            n2.wyswietl();
            n2.diagnostyka();

        }
    }
}
