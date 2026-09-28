using szkola;

Console.WriteLine("Hello, World!");

Osoba osoba = new Osoba(); // tworzymy nowy obiekt wywołując konstruktor klasy Osoba
//osoba.imie = "Mykola"; // publiczne wiec mozna zmieniac
//Console.WriteLine("imie osoba");
//Console.WriteLine(osoba.imie);
Osoba osoba2 = new Osoba("Nikyta", 80);
//Console.WriteLine("imie osoba2");
//Console.WriteLine(osoba2.imie);
Console.WriteLine(osoba2);//wywoluje sie metoda ToString()


