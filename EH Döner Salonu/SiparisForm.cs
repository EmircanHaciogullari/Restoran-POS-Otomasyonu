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
    public partial class SiparisForm : Form
    {
        public SiparisForm()
        {
            InitializeComponent();
        }

        SqlBaglantisi bgl = new SqlBaglantisi();
        decimal toplamTutar = 0;

        List<int> sepetUrunIDler = new List<int>();
        List<decimal> sepetFiyatlar = new List<decimal>();

        int seciliMasaID = 0;
        Button seciliMasaBtn = null;

        private void SiparisForm_Load(object sender, EventArgs e)
        {
            MasalariCiz(); 
            MenuGetir(); 
        }

        void MenuGetir()
        {
            SqlConnection conn = bgl.baglanti();
            SqlDataAdapter da = new SqlDataAdapter("SELECT UrunID, UrunAdi, Fiyat FROM Urunler WHERE StokMiktari > 0", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            gridMenu.DataSource = dt;
            conn.Close();
        }

        void MasalariCiz()
        {
            flpMasalar.Controls.Clear();
            SqlConnection conn = bgl.baglanti();
            SqlCommand cmd = new SqlCommand("SELECT * FROM Masalar", conn);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Button btnMasa = new Button();
                btnMasa.Text = dr["MasaAdi"].ToString();
                btnMasa.Tag = dr["MasaID"].ToString();
                btnMasa.Width = 90;
                btnMasa.Height = 80;
                btnMasa.FlatStyle = FlatStyle.Flat;
                btnMasa.Font = new Font("Segoe UI", 10, FontStyle.Bold);

                bool durum = Convert.ToBoolean(dr["Durum"]);
                if (durum == true) 
                {
                    btnMasa.BackColor = Color.Crimson; 
                    btnMasa.ForeColor = Color.White;
                }
                else 
                {
                    btnMasa.BackColor = Color.MediumSeaGreen;
                    btnMasa.ForeColor = Color.White;
                }

                btnMasa.Click += Masa_Tiklandi;
                flpMasalar.Controls.Add(btnMasa);
            }
            conn.Close();
        }

        private void Masa_Tiklandi(object sender, EventArgs e)
        {
            Button tiklanan = (Button)sender;
            seciliMasaID = Convert.ToInt32(tiklanan.Tag);
            seciliMasaBtn = tiklanan;
            lblSeciliMasa.Text = "Seçilen: " + tiklanan.Text;
        }

        private void gridMenu_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilenUrunID = Convert.ToInt32(gridMenu.CurrentRow.Cells["UrunID"].Value);
            string secilenUrunAdi = gridMenu.CurrentRow.Cells["UrunAdi"].Value.ToString();
            decimal secilenFiyat = Convert.ToDecimal(gridMenu.CurrentRow.Cells["Fiyat"].Value);

            sepetUrunIDler.Add(secilenUrunID);
            sepetFiyatlar.Add(secilenFiyat);

            lstAdisyon.Items.Add(secilenUrunAdi + "  -  " + secilenFiyat + " TL");

            toplamTutar += secilenFiyat;
            lblToplam.Text = "Toplam Tutar: " + toplamTutar.ToString("0.00") + " TL";
        }

        private void lstAdisyon_DoubleClick(object sender, EventArgs e)
        {
            if (lstAdisyon.SelectedIndex != -1)
            {
                int silinecekSira = lstAdisyon.SelectedIndex;
                toplamTutar -= sepetFiyatlar[silinecekSira];
                lblToplam.Text = "Toplam Tutar: " + toplamTutar.ToString("0.00") + " TL";

                sepetUrunIDler.RemoveAt(silinecekSira);
                sepetFiyatlar.RemoveAt(silinecekSira);
                lstAdisyon.Items.RemoveAt(silinecekSira);
            }
        }

        private void btnSiparisTamamla_Click(object sender, EventArgs e)
        {
            if (seciliMasaID == 0) { MessageBox.Show("Lütfen önce bir masaya tıklayıp seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (sepetUrunIDler.Count == 0) { MessageBox.Show("Sepet boş! Lütfen menüden ürün seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            SqlConnection conn = bgl.baglanti();
            bool masaDoluMu = (seciliMasaBtn.BackColor == Color.Crimson);
            int aktifSiparisID = 0;

            if (masaDoluMu == false) 
            {
                SqlCommand cmdSiparis = new SqlCommand("INSERT INTO Siparisler (MasaID, SiparisTarihi, ToplamTutar, OdendiMi) VALUES (@masa, @tarih, @tutar, 0); SELECT SCOPE_IDENTITY();", conn);
                cmdSiparis.Parameters.AddWithValue("@masa", seciliMasaID);
                cmdSiparis.Parameters.AddWithValue("@tarih", DateTime.Now);
                cmdSiparis.Parameters.AddWithValue("@tutar", toplamTutar);
                aktifSiparisID = Convert.ToInt32(cmdSiparis.ExecuteScalar());

                SqlCommand cmdMasaDoldur = new SqlCommand("UPDATE Masalar SET Durum = 1 WHERE MasaID = @masa", conn);
                cmdMasaDoldur.Parameters.AddWithValue("@masa", seciliMasaID);
                cmdMasaDoldur.ExecuteNonQuery();
            }
            else
            {
                SqlCommand cmdBul = new SqlCommand("SELECT SiparisID FROM Siparisler WHERE MasaID = @masa AND OdendiMi = 0", conn);
                cmdBul.Parameters.AddWithValue("@masa", seciliMasaID);
                aktifSiparisID = Convert.ToInt32(cmdBul.ExecuteScalar());

                SqlCommand cmdFiyatArtir = new SqlCommand("UPDATE Siparisler SET ToplamTutar = ToplamTutar + @ekTutar WHERE SiparisID = @sipID", conn);
                cmdFiyatArtir.Parameters.AddWithValue("@ekTutar", toplamTutar);
                cmdFiyatArtir.Parameters.AddWithValue("@sipID", aktifSiparisID);
                cmdFiyatArtir.ExecuteNonQuery();
            }

            foreach (int urunID in sepetUrunIDler)
            {
                SqlCommand cmdDetay = new SqlCommand("INSERT INTO SiparisDetay (SiparisID, UrunID) VALUES (@siparisID, @urunID)", conn);
                cmdDetay.Parameters.AddWithValue("@siparisID", aktifSiparisID);
                cmdDetay.Parameters.AddWithValue("@urunID", urunID);
                cmdDetay.ExecuteNonQuery();

                SqlCommand cmdStok = new SqlCommand("UPDATE Urunler SET StokMiktari = StokMiktari - 1 WHERE UrunID = @p1", conn);
                cmdStok.Parameters.AddWithValue("@p1", urunID);
                cmdStok.ExecuteNonQuery();
            }
            conn.Close();

            lstAdisyon.Items.Clear();
            sepetUrunIDler.Clear();
            sepetFiyatlar.Clear();
            toplamTutar = 0;
            lblToplam.Text = "Toplam Tutar: 0.00 TL";
            lblSeciliMasa.Text = "Masa Seçilmedi";
            seciliMasaID = 0;

            MasalariCiz();
        }

        private void btnOdemeAl_Click(object sender, EventArgs e)
        {
            if (seciliMasaID == 0) { MessageBox.Show("Ödeme almak için önce hesabı kesilecek kırmızı bir masaya tıklayın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (seciliMasaBtn.BackColor != Color.Crimson) { MessageBox.Show("Bu masa zaten boş, alınacak bir hesap yok!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            DialogResult onay = MessageBox.Show($"{seciliMasaBtn.Text} hesabını kapatıp, ücreti tahsil etmek istiyor musunuz?", "Ödeme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                SqlConnection conn = bgl.baglanti();

                SqlCommand cmdOde = new SqlCommand("UPDATE Siparisler SET OdendiMi = 1 WHERE MasaID = @masa AND OdendiMi = 0", conn);
                cmdOde.Parameters.AddWithValue("@masa", seciliMasaID);
                cmdOde.ExecuteNonQuery();

                SqlCommand cmdMasaBosalt = new SqlCommand("UPDATE Masalar SET Durum = 0 WHERE MasaID = @masa", conn);
                cmdMasaBosalt.Parameters.AddWithValue("@masa", seciliMasaID);
                cmdMasaBosalt.ExecuteNonQuery();

                conn.Close();
                MessageBox.Show("Ödeme alındı, hesap kapatıldı. Masa temizlendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                lblSeciliMasa.Text = "Masa Seçilmedi";
                seciliMasaID = 0;

                MasalariCiz();
            }
        }
    }
}
