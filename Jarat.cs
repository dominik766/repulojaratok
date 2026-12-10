using System;
using System.Collections.Generic;
using System.Text;

namespace repulojaratok
{
    internal class Jarat
    {
        // tulajdonságok/properties
        public string Jaratszam { get; set; }
        public string Celallomas { get; set; }
        public string Legitarsasag { get; set; }
        public int TavolsagKm { get; set; }
        public int Jegyar { get; set; }
        public int EladottJegyek { get; set; }

        // konstruktor
        public Jarat(string sor)
        {
            string[] adatok = sor.Split(';');
            Jaratszam = adatok[0];
            Celallomas = adatok[1];
            Legitarsasag = adatok[2];
            TavolsagKm = int.Parse(adatok[3]);
            Jegyar = int.Parse(adatok[4]);
            EladottJegyek = int.Parse(adatok[5]);
        }

        // metódusok
        public int OsszesBevetel() { return (Jegyar * EladottJegyek); }
        public bool LegitarsasagEgyezik(string keresettLegitarsasag) { return Legitarsasag.ToLower() == keresettLegitarsasag.ToLower(); }
        public override string ToString()
        {
            return $"[{Jaratszam}] {Celallomas} ({Legitarsasag}) - távolság: {TavolsagKm} km | jegyár: {Jegyar} | utasok: {EladottJegyek} fő";
        }
    }
}
