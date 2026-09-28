using System;

namespace szkola
{
    public class Osoba
    {
        public string imie;
        public int wiek;
        //imie i wiek to pola klasy
        //konstruktor
        //metoda wywolywana w momencie tworzenia obiekty
        //przypisuje wartosci poczatkowe do pol klasy

        public Osoba(string imie, int wiek)
        {
            this.imie = imie;
            this.wiek = wiek;
        }

        public Osoba()
        {
   
        }
        public override string? ToString()
        {
            return "imie"+imie+ " wiek " + wiek;
        }
        //przeciazanie konstruktora - metody o tej samej nazwie
        // różnej liczbie parametrow

    }
}


