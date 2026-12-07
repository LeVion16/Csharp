using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;

namespace SzoloFeladat
{
    public class Szolo
    {
        // Konstruktor
        public Szolo(string fajta, int mennyisegKg, double cukorfok)
        {
            Fajta = fajta;
            MennyisegKg = mennyisegKg;
            Cukorfok = cukorfok;
        }

        public string Fajta { get; set; }
        public int MennyisegKg { get; set; }
        public double Cukorfok { get; set; }

        // Peldany szintu metodus
        public double BecsultMustLiter()
        {
            return MennyisegKg * 0.7;
        }

        // Peldany szintu metodus
        public bool Edes_e()
        {
            return Cukorfok >= 19.5;
        }

        // Osztalyszintu metodus
        public static void Kiir(string szoveg, double ertek)
        {
            Console.WriteLine($"{szoveg} : {ertek}");
        }
    }
    internal class Program
    {
        // Osztalyszintu metodus
        public static void Elvalaszto() 
        {
            Console.WriteLine("====================");
        }

        static void Main(string[] args)
        {

            List<Szolo> szolok = new List<Szolo>
            {
                new Szolo("Olaszrizling", 450, 18.5),
                new Szolo("Kékfrankos", 620, 20.0),
                new Szolo("Furmint", 380, 21.5),
                new Szolo("Irsai Olivér", 510, 17.5),
                new Szolo("Hárslevelű", 410, 20.5),
                new Szolo("Cserszegi Fűszeres", 580, 18.0),
                new Szolo("Cabernet Sauvignon", 340, 21.0),
                new Szolo("Chardonnay", 490, 19.5),
                new Szolo("Merlot", 390, 20.5),
                new Szolo("Szürkebarát", 430, 19.0),
                new Szolo("Kadarka", 360, 18.5),
                new Szolo("Muskotály", 470, 22.0),
                new Szolo("Tramini", 320, 20.0),
                new Szolo("Zweigelt", 540, 18.0),
                new Szolo("Pinot Noir", 310, 19.5),
                new Szolo("Leányka", 480, 18.5),
                new Szolo("Portugieser", 590, 17.5),
                new Szolo("Cabernet Franc", 330, 21.0),
                new Szolo("Sauvignon Blanc", 460, 19.0),
                new Szolo("Ezerjó", 500, 18.0)
            };

            foreach (var item in szolok)
            {
                Szolo.Kiir(item.Fajta, item.BecsultMustLiter());
            }

            Elvalaszto();

            var szoloDB = 0;
            foreach (var item in szolok)
            {
                if (item.Edes_e() == true)
                {
                    szoloDB++;
                }
            }
            Szolo.Kiir("Edes szollo darab", szoloDB);

            // Ossze zippelinegisketeknekedmindent 
            List<string> szoloFajtak = new List<string>
            {
                "Olaszrizling", "Kékfrankos", "Furmint", "Irsai Olivér",
                "Hárslevelű", "Cserszegi Fűszeres", "Cabernet Sauvignon", "Chardonnay",
                "Merlot", "Szürkebarát", "Kadarka", "Musko-tály",
                "Tramini", "Zweigelt", "Pinot Noir", "Leányka",
                "Portugieser", "Cabernet Franc", "Sauvignon Blanc", "Ezerjó"
            };

            // 2. lista: 20 felvásárlási ár (Ft/kg)
            List<int> szoloArak = new List<int>
            {
                180, 210, 240, 170,
                230, 175, 250, 200,
                235, 195, 205, 220,
                215, 185, 225, 180,
                170, 245, 195, 175
            };

            var osszezippelt = szoloFajtak.Zip(szoloArak, (szoloFajtak, ar) => $"{szoloFajtak} - {ar}Ft/Kg");

            foreach (var item in osszezippelt)
            {
                Console.WriteLine(item);
            }
        }
    }
}