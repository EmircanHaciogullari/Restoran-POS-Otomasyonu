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
    public partial class AyaralarForm : Form
    {
        public AyaralarForm()
        {
            InitializeComponent();
        }

        SqlBaglantisi bgl = new SqlBaglantisi();
        private void AyaralarForm_Load(object sender, EventArgs e)
        {
            ListeleriGetir();
        }
        void ListeleriGetir()
        {
            SqlConnection conn = bgl.baglanti();

            SqlDataAdapter daMasa = new SqlDataAdapter("SELECT MasaID, MasaAdi FROM Masalar", conn);
            DataTable dtMasa = new DataTable();
            daMasa.Fill(dtMasa);
            gridMasalar.DataSource = dtMasa;

            SqlDataAdapter daKategori = new SqlDataAdapter("SELECT KategoriID, KategoriAdi FROM Kategoriler", conn);
            DataTable dtKategori = new DataTable();
            daKategori.Fill(dtKategori);
            gridKategoriler.DataSource = dtKategori;

            conn.Close();
        }
        private void btnMasaEkle_Click(object sender, EventArgs e)
        {
            if (txtMasa.Text != "")
            {
                SqlConnection conn = bgl.baglanti();

                
                SqlCommand cmdKontrol = new SqlCommand("SELECT COUNT(*) FROM Masalar WHERE MasaAdi = @p1", conn);
                cmdKontrol.Parameters.AddWithValue("@p1", txtMasa.Text);
                int sayi = Convert.ToInt32(cmdKontrol.ExecuteScalar());

                if (sayi > 0)
                {
                    MessageBox.Show("Bu isimde bir masa zaten var! Lütfen başka bir isim deneyin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    conn.Close();
                }
                else
                {
                   
                    SqlCommand cmdEkle = new SqlCommand("INSERT INTO Masalar (MasaAdi) VALUES (@p1)", conn);
                    cmdEkle.Parameters.AddWithValue("@p1", txtMasa.Text);
                    cmdEkle.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Yeni masa sisteme eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtMasa.Clear();
                    ListeleriGetir();
                }
            }
        }

        private void btnKategoriEkle_Click(object sender, EventArgs e)
        {
            if (txtKategori.Text != "")
            {
                SqlConnection conn = bgl.baglanti();

                SqlCommand cmdKontrol = new SqlCommand("SELECT COUNT(*) FROM Kategoriler WHERE KategoriAdi = @p1", conn);
                cmdKontrol.Parameters.AddWithValue("@p1", txtKategori.Text);
                int sayi = Convert.ToInt32(cmdKontrol.ExecuteScalar());

                if (sayi > 0)
                {
                    MessageBox.Show("Bu kategori zaten mevcut!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    conn.Close();
                }
                else
                {
                    SqlCommand cmdEkle = new SqlCommand("INSERT INTO Kategoriler (KategoriAdi) VALUES (@p1)", conn);
                    cmdEkle.Parameters.AddWithValue("@p1", txtKategori.Text);
                    cmdEkle.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Yeni kategori sisteme eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtKategori.Clear();
                    ListeleriGetir();
                }
            }
        }

        private void btnGunSonu_Click(object sender, EventArgs e)
        {
            DialogResult onay = MessageBox.Show("DİKKAT! Tüm geçmiş siparişler, fiş detayları ve bugünün cirosu KALICI OLARAK SİLİNECEK! Emin misiniz?", "Gün Sonu Kapanış", MessageBoxButtons.YesNo, MessageBoxIcon.Stop);

            if (onay == DialogResult.Yes)
            {
                SqlConnection conn = bgl.baglanti();
                SqlCommand cmdDetay = new SqlCommand("DELETE FROM SiparisDetay", conn);
                cmdDetay.ExecuteNonQuery();
                SqlCommand cmdAna = new SqlCommand("DELETE FROM Siparisler", conn);
                cmdAna.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Sistem başarıyla sıfırlandı. Yeni güne hazırsınız!", "Gün Sonu Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnStokSifirla_Click(object sender, EventArgs e)
        {
            DialogResult onay = MessageBox.Show("ÇOK RİSKLİ İŞLEM! Veritabanındaki tüm yemek ve içeceklerin stok miktarı 0 (SIFIR) yapılacak! Devam edilsin mi?", "Stok Sıfırlama Uyarısı", MessageBoxButtons.YesNo, MessageBoxIcon.Error);

            if (onay == DialogResult.Yes)
            {
                SqlConnection conn = bgl.baglanti();
                SqlCommand cmdStok = new SqlCommand("UPDATE Urunler SET StokMiktari = 0", conn);
                cmdStok.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Tüm ürünlerin stokları sıfırlandı! Ana sayfada kritik stok alarmı verebilirler.", "İşlem Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnMasaSil_Click(object sender, EventArgs e)
        {


            if (txtMasa.Text != "")
            {
                DialogResult onay = MessageBox.Show($"'{txtMasa.Text}' isimli masayı sistemden silmek istediğinize emin misiniz?", "Masa Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (onay == DialogResult.Yes)
                {
                    SqlConnection conn = bgl.baglanti();

                    SqlCommand cmd = new SqlCommand("DELETE FROM Masalar WHERE MasaAdi = @p1", conn);
                    cmd.Parameters.AddWithValue("@p1", txtMasa.Text);

                    int sonuc = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (sonuc > 0)
                    {
                        MessageBox.Show("Masa başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Yazdığınız isimde bir masa bulunamadı. Lütfen kontrol edin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    txtMasa.Clear();
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek istediğiniz masanın adını yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            ListeleriGetir();
        }

        private void btnKategoriSil_Click(object sender, EventArgs e)
        {
            if (txtKategori.Text != "")
            {
                DialogResult onay = MessageBox.Show($"'{txtKategori.Text}' kategorisini silmek istediğinize emin misiniz?", "Kategori Silme", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (onay == DialogResult.Yes)
                {
                    SqlConnection conn = bgl.baglanti();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Kategoriler WHERE KategoriAdi = @p1", conn);
                    cmd.Parameters.AddWithValue("@p1", txtKategori.Text);

                    
                    try
                    {
                        int sonuc = cmd.ExecuteNonQuery();

                        if (sonuc > 0)
                            MessageBox.Show("Kategori başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                            MessageBox.Show("Yazdığınız isimde bir kategori bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        txtKategori.Clear();
                        ListeleriGetir();
                    }
                    catch (SqlException)
                    {
                        
                        MessageBox.Show("SQL REDDETTİ: Bu kategoriye ait kayıtlı ürünler (Kola, Ayran vb.) var! Önce stok sayfasından o ürünleri silmelisiniz.", "Veritabanı Koruması", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        conn.Close();
                    }
                    ListeleriGetir();
                }
            }
        }

        private void gridMasalar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            {
                if (e.RowIndex >= 0)
                {
                    int secilenID = Convert.ToInt32(gridMasalar.Rows[e.RowIndex].Cells["MasaID"].Value);
                    string secilenAd = gridMasalar.Rows[e.RowIndex].Cells["MasaAdi"].Value.ToString();

                    DialogResult onay = MessageBox.Show($"'{secilenAd}' isimli masayı silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (onay == DialogResult.Yes)
                    {
                        SqlConnection conn = bgl.baglanti();
                        SqlCommand cmd = new SqlCommand("DELETE FROM Masalar WHERE MasaID = @id", conn);
                        cmd.Parameters.AddWithValue("@id", secilenID);

                        try
                        {
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Masa silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ListeleriGetir();
                        }
                        catch (SqlException)
                        {
                            MessageBox.Show("Bu masaya ait geçmiş siparişler var! Önce Günü Kapatarak sistemi sıfırlamalısınız.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        finally { conn.Close(); }
                    }
                }
            }
        }

        private void gridKategoriler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int secilenID = Convert.ToInt32(gridKategoriler.Rows[e.RowIndex].Cells["KategoriID"].Value);
                string secilenAd = gridKategoriler.Rows[e.RowIndex].Cells["KategoriAdi"].Value.ToString();

                DialogResult onay = MessageBox.Show($"'{secilenAd}' kategorisini silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (onay == DialogResult.Yes)
                {
                    SqlConnection conn = bgl.baglanti();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Kategoriler WHERE KategoriID = @id", conn);
                    cmd.Parameters.AddWithValue("@id", secilenID);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Kategori silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ListeleriGetir();
                    }
                    catch (SqlException)
                    {
                        MessageBox.Show("Bu kategorinin içinde kayıtlı ürünler (Kola, Ayran vb.) var! Önce Stok sayfasından ürünleri silmelisiniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally { conn.Close(); }
                }
            }
        }
    }
}






    

