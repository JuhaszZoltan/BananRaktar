namespace BananRaktarCLI;

internal class RaktarTetel
{
    public string Raktar { get; set; }
    public string BananFajta { get; set; }
    public int LadakSzama { get; set; }
    public DateTime BeerkezesNapja { get; set; }

    public override string ToString() =>
        $"raktár neve: {Raktar}\n" +
        $"babánfajta: {BananFajta}\n" +
        $"ládák száma: {LadakSzama}\n" +
        $"beérkezés napja: {BeerkezesNapja:yyyy-MM-dd}\n";

    public RaktarTetel(string s)
    {
        var v = s.Split(';');
        Raktar = v[0];
        BananFajta = v[1];
        LadakSzama = int.Parse(v[2]);
        BeerkezesNapja = DateTime.Parse(v[3]);
    }
}
