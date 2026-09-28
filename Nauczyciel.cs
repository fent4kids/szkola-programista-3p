using System;
using System.Collections.Generic;
using System.Text;

namespace szkola
{
    public class Nauczyciel : Osoba
    {
        private string przedmiot;

        public Nauczyciel()
        {
        }

        public Nauczyciel(string imie, int wiek, string przedmiot) : base(imie, wiek)
        {
            this.przedmiot = przedmiot;
            //this.przedmiot - pole klasy
            //przedmiot zmienna lokalna w konstruktorze
        }
    }
}
