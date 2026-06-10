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
    public partial class StokForm : Form
    {
        public StokForm()
        {
            InitializeComponent();
        }

        SqlBaglantisi bgl = new SqlBaglantisi();
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void StokForm_Load(object sender, EventArgs e)
        {
            Listele();
        }

        void Listele()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * From Urunler", bgl.baglanti());
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            dataGridView1.Columns["UrunID"].Visible = false;
            dataGridView1.Columns["KategoriID"].Visible = false;
            dataGridView1.Columns["UrunAdi"].HeaderText = "Ürün Adı";
            dataGridView1.Columns["StokMiktari"].HeaderText = "Stok Miktarı";
            dataGridView1.Columns["Fiyat"].HeaderText = "Birim Fiyatı (TL)";
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = bgl.baglanti();

            string akilliSorgu = @"
            IF EXISTS(SELECT * FROM Urunler WHERE UrunAdi = @ad)
             UPDATE Urunler SET StokMiktari = StokMiktari + @stok, Fiyat = @fiyat WHERE UrunAdi = @ad
             ELSE
            INSERT INTO Urunler (KategoriID, UrunAdi, StokMiktari, Fiyat) VALUES (@katID, @ad, @stok, @fiyat)";

            SqlCommand cmdEkle = new SqlCommand(akilliSorgu, conn);
            cmdEkle.Parameters.AddWithValue("@katID", Convert.ToInt32(txtKategori.Text));
            cmdEkle.Parameters.AddWithValue("@ad", txtUrunAdi.Text);
            cmdEkle.Parameters.AddWithValue("@stok", Convert.ToInt32(txtStok.Text));
            cmdEkle.Parameters.AddWithValue("@fiyat", Convert.ToDecimal(txtFiyat.Text));

            cmdEkle.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Stok başarıyla işlendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int secilenID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["UrunID"].Value);
                string urunAdi = dataGridView1.Rows[e.RowIndex].Cells["UrunAdi"].Value.ToString();

                DialogResult onay = MessageBox.Show($"'{urunAdi}' ürününü sistemden tamamen silmek istediğinize emin misiniz?", "Ürün Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (onay == DialogResult.Yes)
                {
                    SqlConnection conn = bgl.baglanti();
                    SqlCommand cmdSil = new SqlCommand("DELETE FROM Urunler WHERE UrunID = @p1", conn);
                    cmdSil.Parameters.AddWithValue("@p1", secilenID);

                    cmdSil.ExecuteNonQuery();
                    conn.Close();

                    Listele();
                }
            }
        }
    }
    
    
}
