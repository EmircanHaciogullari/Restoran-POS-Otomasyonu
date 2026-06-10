using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace EH_Döner_Salonu
{
    public partial class AnaSayfaForm : Form
    {
        public AnaSayfaForm()
        {
            InitializeComponent();
        }

        SqlBaglantisi bgl = new SqlBaglantisi();

        private void AnaSayfaForm_Load(object sender, EventArgs e)
        {
            lblSaat.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");

            KritikStoklariGetir();
            DashboardOzetleriniGetir();
            SonBesSiparisiGetir();
            FavoriUrunleriGetir();
        }
        void FavoriUrunleriGetir()
        {
            SqlConnection conn = bgl.baglanti();

            string favoriSorgu = @"
        SELECT TOP 5 Urunler.UrunAdi, COUNT(SiparisDetay.UrunID) AS [Satiş Adeti], Urunler.Fiyat 
        FROM SiparisDetay 
        INNER JOIN Urunler ON SiparisDetay.UrunID = Urunler.UrunID 
        GROUP BY Urunler.UrunAdi, Urunler.Fiyat 
        ORDER BY [Satiş Adeti] DESC";

            SqlDataAdapter da = new SqlDataAdapter(favoriSorgu, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            gridFavoriler.DataSource = dt;

            gridFavoriler.Columns["UrunAdi"].HeaderText = "Popüler Ürün";
            gridFavoriler.Columns["Fiyat"].HeaderText = "Birim Fiyat (TL)";
            gridFavoriler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            conn.Close();
        }
        void SonBesSiparisiGetir()
        {
            lstSonSiparisler.Items.Clear();
            SqlConnection conn = bgl.baglanti();

            SqlCommand cmd = new SqlCommand("SELECT TOP 5 Masalar.MasaAdi, Siparisler.ToplamTutar FROM Siparisler INNER JOIN Masalar ON Siparisler.MasaID = Masalar.MasaID ORDER BY Siparisler.SiparisID DESC", conn);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lstSonSiparisler.Items.Add(dr["MasaAdi"].ToString() + "  ->  " + Convert.ToDecimal(dr["ToplamTutar"]).ToString("0.00") + " TL");
            }
            conn.Close();
        }
        void DashboardOzetleriniGetir()
        {
            SqlConnection conn = bgl.baglanti();

            SqlCommand cmdCiro = new SqlCommand("SELECT ISNULL(SUM(ToplamTutar), 0) FROM Siparisler", conn);
            decimal ciro = Convert.ToDecimal(cmdCiro.ExecuteScalar());
            lblCiro.Text = "Günlük Ciro\n" + ciro.ToString("0.00") + " TL";

            SqlCommand cmdAdet = new SqlCommand("SELECT COUNT(*) FROM Siparisler", conn);
            int siparisAdeti = Convert.ToInt32(cmdAdet.ExecuteScalar());
            lblToplamSiparis.Text = "Toplam Sipariş\n" + siparisAdeti.ToString();

            SqlCommand cmdUrun = new SqlCommand("SELECT COUNT(*) FROM SiparisDetay", conn);
            int urunAdeti = Convert.ToInt32(cmdUrun.ExecuteScalar());
            lblSatilanUrun.Text = "Satılan Ürün\n" + urunAdeti.ToString();

            conn.Close();
        }

        void KritikStoklariGetir()
        {
            SqlConnection conn = bgl.baglanti();

            SqlDataAdapter da = new SqlDataAdapter("SELECT UrunAdi, StokMiktari, Fiyat FROM Urunler WHERE StokMiktari < 10", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;

            dataGridView1.Columns["UrunAdi"].HeaderText = "Kritik Ürün";
            dataGridView1.Columns["StokMiktari"].HeaderText = "Kalan Stok";
            dataGridView1.Columns["Fiyat"].HeaderText = "Birim Fiyat (TL)";

            conn.Close();
        }

        private void lblSatilanUrun_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblSaat.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        }
    }
    
}
