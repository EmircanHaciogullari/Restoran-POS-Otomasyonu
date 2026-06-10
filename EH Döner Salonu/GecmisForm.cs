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
    public partial class GecmisForm : Form
    {
        public GecmisForm()
        {
            InitializeComponent();
        }
        SqlBaglantisi bgl = new SqlBaglantisi();

        private void GecmisForm_Load(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT Siparisler.SiparisID, Masalar.MasaAdi, Siparisler.SiparisTarihi, Siparisler.ToplamTutar FROM Siparisler INNER JOIN Masalar ON Siparisler.MasaID = Masalar.MasaID ORDER BY Siparisler.SiparisID DESC", bgl.baglanti());

            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            dataGridView1.Columns["SiparisID"].HeaderText = "Fiş No";
            dataGridView1.Columns["MasaAdi"].HeaderText = "Masa";
            dataGridView1.Columns["SiparisTarihi"].HeaderText = "Sipariş Zamanı";
            dataGridView1.Columns["ToplamTutar"].HeaderText = "Tutar (TL)";

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int secilenSiparisID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["SiparisID"].Value);

                SqlConnection conn = bgl.baglanti();
                SqlCommand cmdDetay = new SqlCommand("SELECT Urunler.UrunAdi, Urunler.Fiyat FROM SiparisDetay INNER JOIN Urunler ON SiparisDetay.UrunID = Urunler.UrunID WHERE SiparisDetay.SiparisID = @p1", conn);
                cmdDetay.Parameters.AddWithValue("@p1", secilenSiparisID);

                SqlDataAdapter da = new SqlDataAdapter(cmdDetay);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gridDetaylar.DataSource = dt;

                gridDetaylar.Columns["UrunAdi"].HeaderText = "Satılan Ürün";
                gridDetaylar.Columns["Fiyat"].HeaderText = "Birim Fiyat (TL)";
                gridDetaylar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                conn.Close();
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int secilenSiparisID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["SiparisID"].Value);
                string masaAdi = dataGridView1.Rows[e.RowIndex].Cells["MasaAdi"].Value.ToString();

                DialogResult onay = MessageBox.Show($"{secilenSiparisID} numaralı {masaAdi} siparişini ve adisyon detaylarını sistemden tamamen silmek istediğinize emin misiniz?", "Sipariş İptal Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (onay == DialogResult.Yes)
                {
                    SqlConnection conn = bgl.baglanti();

                    SqlCommand cmdDetaySil = new SqlCommand("DELETE FROM SiparisDetay WHERE SiparisID = @p1", conn);
                    cmdDetaySil.Parameters.AddWithValue("@p1", secilenSiparisID);
                    cmdDetaySil.ExecuteNonQuery();

                    SqlCommand cmdAnaSil = new SqlCommand("DELETE FROM Siparisler WHERE SiparisID = @p1", conn);
                    cmdAnaSil.Parameters.AddWithValue("@p1", secilenSiparisID);
                    cmdAnaSil.ExecuteNonQuery();

                    conn.Close();

                    MessageBox.Show("Sipariş ve adisyon geçmişi başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    GecmisForm_Load(null, null);

                    if (gridDetaylar.DataSource != null)
                    {
                        ((DataTable)gridDetaylar.DataSource).Rows.Clear();
                    }
                }
            }
        }
    }
    
}
