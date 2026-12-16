using System;
using System.Collections.Generic;
using System.Text;

namespace HikingToursCLI
{
    internal class Tours
    {
        public string Nev {  get; set; }
        public string Hegyseg { get; set; }
        public DateTime Datum { get; set; }
        public double Tav_km {  get; set; }
        public int Szint_m { get; set; }
        public int Letszam {  get; set; }
        public string Vezeto { get; set; }

        public Tours(string sor)
        {
            string[] db = sor.Split(',');
            Nev = db[0];
            Hegyseg = db[1];
            Datum = DateTime.Parse(db[2]);
            Tav_km = double.Parse(db[3].Replace(".",","));
            Szint_m = int.Parse(db[4]);
            Letszam = int.Parse(db[5]);
            Vezeto = db[6];
        }

        public override string ToString() =>

            $"Tura neve: {Nev}" +
            $"\n Hegyseg: {Hegyseg}" +
            $"\n Datum: {Datum}" +
            $"\n Tura hossza: {Tav_km}" +
            $"\n Szintemelkedes: {Szint_m}" +
            $"\n Letszam: {Letszam}" +
            $"\n Turavezeto neve: {Vezeto}";
    }
}
