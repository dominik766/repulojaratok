using repulojaratok;
List<Jarat> jaratok = new List<Jarat>();
if (File.Exists("jaratok.txt"))
{
    foreach (string sor in File.ReadAllLines("jaratok.txt"))
    {
        if (string.IsNullOrWhitespace(sor)) { continue }
        else{
            Jarat aktualisjarat = new Jarat(sor);
            jaratok.Add(new Jarat(sor));
            Console.WriteLine(aktualisjarat);}
    }
} else { Console.WriteLine("forrásfájl nem található, program leállt! :("); }
