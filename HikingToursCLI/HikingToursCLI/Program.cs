using HikingToursCLI;
using System.Text;

List<Tours> turak = new();
FileStream fs = new FileStream("tours.csv", FileMode.Open);
StreamReader sr = new StreamReader(fs);
sr.ReadLine();
while (!sr.EndOfStream)
{
    Tours t = new Tours(sr.ReadLine());
    turak.Add(t);
}
sr.Close();
fs.Close();

var turaSzam = turak.Count();
Console.WriteLine($"1. feladat: {turaSzam} turat szervezett a klub");

var resztvevok = turak.Sum(t => t.Letszam);
Console.WriteLine($"2. feladat: osszesen {resztvevok} fo vett reszt a turakon");

var leghosszabb = turak.MaxBy(t => t.Tav_km);
Console.WriteLine($"3. feladat: a leghosszabb tura: {leghosszabb}");

var atlag = turak.Average(t => t.Tav_km);
Console.WriteLine($"4. feladat: turak atlagos hossza: {Math.Round(atlag, 2)}");

bool volte = turak.Any(t => t.Letszam > 30);
if (volte)
{
    Console.WriteLine("5. feladat: Volt olyan túra ahol 30-nál többen vettek részt");
}
else
{
    Console.WriteLine("5. feladat: NEM volt olyan túra ahol 30-nál többen vettek részt");
}

var max10 = turak.FindAll(t => t.Tav_km <= 10);
Console.WriteLine("6. feladat: legfeljebb 10km-es turak:");
foreach(var m in max10.OrderBy(t => t.Nev))
{
    Console.WriteLine($"{m.Nev}, {m.Tav_km}\n");
}

/*var hegysegenkent = turak.Select(t => t.Hegyseg.Distinct());
var szama = turak.Sum(t => t.Hegyseg.Count());
Console.WriteLine("7. feladat: hegysegenkent turak szama: ");
foreach(var x in hegysegenkent)
{
    Console.WriteLine(hegysegenkent+": "+szama);
}*/