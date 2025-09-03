using BananRaktarCLI;
using System.Text;

const string FILEPATH = "..\\..\\..\\src\\banana_txt.txt";

List<RaktarTetel> tetelek = [];

using StreamReader sr = new(FILEPATH, Encoding.UTF8);
while (!sr.EndOfStream) tetelek.Add(new(sr.ReadLine()));

//beolvasás teszt:
//foreach (var tetel in tetelek) Console.WriteLine(tetel);

//sorok száma:
Console.WriteLine($"raktártétel bejegyzések száma: {tetelek.Count}");

//hány láda 'Lady Finger' érkezett be a raktárainkba összesen?
var ladaLadyFinger = tetelek
    .Where(t => t.BananFajta == "Lady Finger")
    .Sum(t => t.LadakSzama);
Console.WriteLine($"összesen {ladaLadyFinger} érkezett be a raktárainkba");

//hány banánrakomány érkezett 2025 augusztus 2.-án?
var aug2SzallitmanySzam = tetelek.Count(
    t => t.BeerkezesNapja == DateTime.Parse("2025-08-02"));
Console.WriteLine($"augusztus 2. napján {aug2SzallitmanySzam} szállítmány érkezett");

//szélsőérték
//melyik napon érkezett először banánszállítmány a keleti raktárba?
var elsoKeletiSzallitmanyNapja = tetelek
    .Where(t => t.Raktar == "Keleti Raktár")
    .MinBy(t => t.BeerkezesNapja).BeerkezesNapja;

Console.WriteLine($"a keleti raktárba előszor {elsoKeletiSzallitmanyNapja:MMMM d.} napján érkezett banán");

//kerés
// kérje be egy banánfajta nevét
// határozza meg, hogy mely raktárakban van ilyen fajta banán
// ha nincs sehol, akkor írja ki azt

Console.Write("írja be egy banánfajta nevét: ");
string keresettBananFajta = Console.ReadLine();

if (tetelek.Any(t => t.BananFajta == keresettBananFajta))
{
    var raktarak = tetelek.Where(t => t.BananFajta == keresettBananFajta)
        .Select(t => t.Raktar).Distinct().Order();
    Console.WriteLine($"a következő raktárakban található {keresettBananFajta} banán:");
    foreach (var raktar in raktarak) Console.WriteLine($"- {raktar}");
}
else Console.WriteLine($"\tegyik raktárban sem található {keresettBananFajta} banán");

//csoportosítás
Console.WriteLine("melyik banánból hány láda van összesen");
var grps1 = tetelek.GroupBy(t => t.BananFajta);
foreach (var grp in grps1)
    Console.WriteLine($"\t- {grp.Key}: {grp.Sum(t => t.LadakSzama)} láda");

Console.WriteLine("a raktárak hány szállítmányt fogadtak egyenként:");
var grps2 = tetelek.GroupBy(t => t.Raktar);
foreach (var grp in grps2)
    Console.WriteLine($"\t- {grp.Key}: {grp.Count()} szállítmány");