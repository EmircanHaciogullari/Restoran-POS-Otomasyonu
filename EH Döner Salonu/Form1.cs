using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EH_Döner_Salonu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            pnlIcerik.Controls.Clear();

            SiparisForm frmSiparis = new SiparisForm();

            frmSiparis.TopLevel = false;

            frmSiparis.FormBorderStyle = FormBorderStyle.None;
            frmSiparis.Dock = DockStyle.Fill;

            pnlIcerik.Controls.Add(frmSiparis);
            frmSiparis.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            pnlIcerik.Controls.Clear();

            StokForm frmSiparis = new StokForm();

            frmSiparis.TopLevel = false;

            frmSiparis.FormBorderStyle = FormBorderStyle.None;
            frmSiparis.Dock = DockStyle.Fill;

            pnlIcerik.Controls.Add(frmSiparis);
            frmSiparis.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlIcerik.Controls.Clear();
            AnaSayfaForm frmAna = new AnaSayfaForm();
            frmAna.TopLevel = false;
            frmAna.FormBorderStyle = FormBorderStyle.None;
            frmAna.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(frmAna);
            frmAna.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            pnlIcerik.Controls.Clear();
            GecmisForm frmGecmis = new GecmisForm();
            frmGecmis.TopLevel = false;
            frmGecmis.FormBorderStyle = FormBorderStyle.None;
            frmGecmis.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(frmGecmis);
            frmGecmis.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pnlIcerik.Controls.Clear();
            AnaSayfaForm frmAna = new AnaSayfaForm();
            frmAna.TopLevel = false;
            frmAna.FormBorderStyle = FormBorderStyle.None;
            frmAna.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(frmAna);
            frmAna.Show();
            frmAna.BringToFront();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            pnlIcerik.Controls.Clear();
            AyaralarForm frmAyar = new AyaralarForm();
            frmAyar.TopLevel = false;
            frmAyar.FormBorderStyle = FormBorderStyle.None;
            frmAyar.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(frmAyar);
            frmAyar.Show();
            frmAyar.BringToFront();
        }
    }
}
