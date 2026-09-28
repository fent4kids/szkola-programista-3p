using System;

namespace szkola
{
    public class Osoba
    {
       protected string imie;
        private int wiek;
        //imie i wiek to pola klasy
        //konstruktor
        //metoda wywolywana w momencie tworzenia obiekty
        //przypisuje wartosci poczatkowe do pol klasy

        /*
         * modyfikatory dostepu
         * private - dostep tylko w tej klasie, niedostepne w programie glownym
         * public - dostepne wszedzie tez w programie glownym
         * protected - dostepne tylko w tej klasie i klasach z niej dziedziczacych
         * 
         * jezeli stosujemy private i protected 
         * to hermetyzacja (inaczej enkapsulacja) 
         */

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


