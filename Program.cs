using repulojaratok;
List<Jarat> jaratok = new List<Jarat>();
if (File.Exists("jaratok.txt"))
{
    foreach (string sor in File.ReadAllLines("jaratok.txt"))
    {
        if (string.IsNullOrWhiteSpace(sor)) { continue; }
        else { Jarat aktualisjarat = new Jarat(sor);
               jaratok.Add(new Jarat(sor));
               Console.WriteLine(aktualisjarat);
        }
    }
} else { Console.WriteLine("[HIBA] forrásfájl nem található, program leállt! :("); }
//linq-függvények
int osszUtas = jaratok.Sum(j => j.EladottJegyek); // osszegzes
double atlagAr = jaratok.Average(j => j.Jegyar); // atlag
int legrovidebb = jaratok.Min(j => j.TavolsagKm); // legkisebb ertek
int legdragabb = jaratok.Max(j => j.Jegyar); // legnagyobb ertek
int db = jaratok.Count(j => j.Legitarsasag == "Wizz Air"); // mennyi
bool vanHosszu = jaratok.Any(j => j.TavolsagKm > 3000); // dontes "bool"
//kiiratás
Console.WriteLine($"összes utas száma: {osszUtas}");
Console.WriteLine($"átlagos jegyár: {atlagAr:F0}");
Console.WriteLine($"legrövidebb repülési távolság: {legrovidebb} km");
Console.WriteLine($"legmagasabb jegyár: {legdragabb}");
Console.WriteLine($"wizz air repülések száma: {db}");
Console.WriteLine($"van 3000 km-nél hosszabb repülés: {(vanHosszu ? "Igen" : "Nem")}");