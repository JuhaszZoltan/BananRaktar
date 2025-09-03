namespace BananRaktarGUI;

using MySql.Data.MySqlClient;

public partial class BananRaktarForm : Form
{
    string connStr = "SERVER=127.0.0.1;DATABASE=banana_db;uid=root;pwd=;";

    public BananRaktarForm()
    {
        InitializeComponent();
        this.Load += BananRaktarForm_Load;
        cbxRaktarak.SelectedIndexChanged += CbxRaktarak_SelectedIndexChanged;
        dgvMain.CellClick += DgvMain_CellClick;
        btnModosit.Click += BtnModosit_Click;
    }

    private void BtnModosit_Click(object? sender, EventArgs e)
    {
        string[] validMinoseg = ["A", "B"];
        string[] validEresiFok = ["zöld", "félig érett", "érett"];

        string hibaUzenet = string.Empty;

        if (!validMinoseg.Contains(txtMinoseg.Text))
            hibaUzenet += "nem megfelelõ a minõségjelölés!\n";
        if (!validEresiFok.Contains(txtEresiFok.Text))
            hibaUzenet += "nem ismert érési fok!\n";

        if (string.IsNullOrEmpty(hibaUzenet))
        {
            //lehet módosítani, mert valid az input
            MessageBox.Show("sikerült! :3");
        }
        else
        {
            MessageBox.Show(
                icon: MessageBoxIcon.Error,
                text: hibaUzenet,
                buttons: MessageBoxButtons.OK,
                caption: "HIBA!");
            //... és ezen túl nem csinálunk semmit
        }
    }

    private void DgvMain_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        int kijeloltID = (int)dgvMain[0, e.RowIndex].Value;

        using MySqlConnection conn = new(connStr);
        conn.Open();

        var reader = new MySqlCommand("SELECT minoseg, eresi_fok " +
            "FROM banan INNER JOIN keszlet " +
            "ON keszlet.banan_id = banan.banan_id " +
            $"WHERE keszlet_id = {kijeloltID};", conn).ExecuteReader();

        reader.Read();
        txtMinoseg.Text = $"{reader["minoseg"]}";
        txtEresiFok.Text = $"{reader["eresi_fok"]}";
    }

    private void CbxRaktarak_SelectedIndexChanged(object? sender, EventArgs e)
    {
        Lekerdezes();
    }

    private void BananRaktarForm_Load(object? sender, EventArgs e)
    {
        Lekerdezes();

        using MySqlConnection conn = new(connStr);
        conn.Open();
        var reader = new MySqlCommand("SELECT DISTINCT nev FROM raktar;", conn).ExecuteReader();

        while (reader.Read())
        {
            cbxRaktarak.Items.Add($"{reader["nev"]}");
        }
    }

    private void Lekerdezes()
    {
        dgvMain.Rows.Clear();

        using MySqlConnection conn = new(connStr);
        conn.Open();

        var reader = new MySqlCommand(
            "SELECT keszlet_id, raktar.nev, banan.fajta, " +
            "keszlet.mennyiseg, keszlet.beerk_datum " +
            "FROM banan INNER JOIN keszlet ON banan.banan_id = keszlet.banan_id " +
            "INNER JOIN raktar ON keszlet.raktar_id = raktar.raktar_id " +
            $"WHERE raktar.nev LIKE '{cbxRaktarak.SelectedItem}%'" +
            "ORDER BY keszlet.beerk_datum ASC;", conn).ExecuteReader();

        while (reader.Read())
        {
            dgvMain.Rows.Add(
                reader["keszlet_id"],
                reader["nev"],
                reader["fajta"],
                reader["mennyiseg"],
                $"{(DateTime)reader["beerk_datum"]:yyyy-MM-dd}");
        }
    }
}
