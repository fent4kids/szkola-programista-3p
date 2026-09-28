using System;
using System.Collections.Generic;
using System.Text;

namespace szkola
{
    public class Uczen : Osoba
    {
        private int nuUcznia;
        public static int liczbaUczniow = 0;
        // static to pole dla klasy nie dla obiektu
        //kazdy obiekt bedzie widzial to samo pole liczbaUczniow

        public Uczen(int nuUcznia)
        {
            this.nuUcznia = nuUcznia;
            liczbaUczniow++;
        }
        public Uczen()
        {
            liczbaUczniow++;
            nuUcznia = liczbaUczniow;
        }
        public Uczen(string imie, int wiek) : base(imie, wiek)
        {
            liczbaUczniow++;
            nuUcznia = liczbaUczniow;
        }

        public override string ToString()
        {
            return base.ToString() + " nr ucznia:" + nuUcznia;
        }
    }
}
// String