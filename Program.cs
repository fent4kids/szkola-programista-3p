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

Console.WriteLine("liczba uczniow" + Uczen.liczbaUczniow);
//odwolanie do pola statycznego liczba uczniow
// nazwa_klasy.nazwa pola
Uczen uczen1 = new Uczen();
Console.WriteLine(uczen1);//wywoluje sie toString z klasy Uczen
Console.WriteLine("liczba uczniow" + Uczen.liczbaUczniow);
Uczen uczen2 = new Uczen();
Console.WriteLine(uczen2);
Console.WriteLine("liczba uczniow" + Uczen.liczbaUczniow);
Uczen uczen3 = new Uczen("Jaś",13);
Console.WriteLine(uczen3);
Console.WriteLine("liczba uczniow" + Uczen.liczbaUczniow);
Nauczyciel nauczyciel = new Nauczyciel("Anna", 60, "wf");
Console