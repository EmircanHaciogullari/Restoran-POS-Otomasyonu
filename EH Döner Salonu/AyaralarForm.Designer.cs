namespace EH_Döner_Salonu
{
    partial class AyaralarForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnMasaSil = new System.Windows.Forms.Button();
            this.btnMasaEkle = new System.Windows.Forms.Button();
            this.txtMasa = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnKategoriSil = new System.Windows.Forms.Button();
            this.btnKategoriEkle = new System.Windows.Forms.Button();
            this.txtKategori = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnStokSifirla = new System.Windows.Forms.Button();
            this.btnGunSonu = new System.Windows.Forms.Button();
            this.gridMasalar = new System.Windows.Forms.DataGridView();
            this.gridKategoriler = new System.Windows.Forms.DataGridView();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMasalar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridKategoriler)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnMasaSil);
            this.groupBox1.Controls.Add(this.btnMasaEkle);
            this.groupBox1.Controls.Add(this.txtMasa);
            this.groupBox1.Location = new System.Drawing.Point(49, 37);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(346, 271);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Masa Yönetimi";
            // 
            // btnMasaSil
            // 
            this.btnMasaSil.BackColor = System.Drawing.Color.Red;
            this.btnMasaSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMasaSil.Location = new System.Drawing.Point(117, 172);
            this.btnMasaSil.Name = "btnMasaSil";
            this.btnMasaSil.Size = new System.Drawing.Size(105, 33);
            this.btnMasaSil.TabIndex = 2;
            this.btnMasaSil.Text = "Masa Sil";
            this.btnMasaSil.UseVisualStyleBackColor = false;
            this.btnMasaSil.Click += new System.EventHandler(this.btnMasaSil_Click);
            // 
            // btnMasaEkle
            // 
            this.btnMasaEkle.BackColor = System.Drawing.Color.SpringGreen;
            this.btnMasaEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMasaEkle.Location = new System.Drawing.Point(117, 133);
            this.btnMasaEkle.Name = "btnMasaEkle";
            this.btnMasaEkle.Size = new System.Drawing.Size(105, 33);
            this.btnMasaEkle.TabIndex = 1;
            this.btnMasaEkle.Text = "Masa Ekle";
            this.btnMasaEkle.UseVisualStyleBackColor = false;
            this.btnMasaEkle.Click += new System.EventHandler(this.btnMasaEkle_Click);
            // 
            // txtMasa
            // 
            this.txtMasa.Location = new System.Drawing.Point(105, 84);
            this.txtMasa.Name = "txtMasa";
            this.txtMasa.Size = new System.Drawing.Size(136, 22);
            this.txtMasa.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnKategoriSil);
            this.groupBox2.Controls.Add(this.btnKategoriEkle);
            this.groupBox2.Controls.Add(this.txtKategori);
            this.groupBox2.Location = new System.Drawing.Point(49, 349);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(346, 271);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Kategori Yönetimi";
            // 
            // btnKategoriSil
            // 
            this.btnKategoriSil.BackColor = System.Drawing.Color.Red;
            this.btnKategoriSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKategoriSil.Location = new System.Drawing.Point(118, 163);
            this.btnKategoriSil.Name = "btnKategoriSil";
            this.btnKategoriSil.Size = new System.Drawing.Size(105, 42);
            this.btnKategoriSil.TabIndex = 4;
            this.btnKategoriSil.Text = "Kategori Sil";
            this.btnKategoriSil.UseVisualStyleBackColor = false;
            this.btnKategoriSil.Click += new System.EventHandler(this.btnKategoriSil_Click);
            // 
            // btnKategoriEkle
            // 
            this.btnKategoriEkle.BackColor = System.Drawing.Color.SpringGreen;
            this.btnKategoriEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKategoriEkle.Location = new System.Drawing.Point(118, 117);
            this.btnKategoriEkle.Name = "btnKategoriEkle";
            this.btnKategoriEkle.Size = new System.Drawing.Size(105, 49);
            this.btnKategoriEkle.TabIndex = 3;
            this.btnKategoriEkle.Text = "Kategori Ekle";
            this.btnKategoriEkle.UseVisualStyleBackColor = false;
            this.btnKategoriEkle.Click += new System.EventHandler(this.btnKategoriEkle_Click);
            // 
            // txtKategori
            // 
            this.txtKategori.Location = new System.Drawing.Point(106, 64);
            this.txtKategori.Name = "txtKategori";
            this.txtKategori.Size = new System.Drawing.Size(135, 22);
            this.txtKategori.TabIndex = 2;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnStokSifirla);
            this.groupBox3.Controls.Add(this.btnGunSonu);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox3.ForeColor = System.Drawing.Color.Red;
            this.groupBox3.Location = new System.Drawing.Point(679, 417);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(446, 203);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Sistem Sıfırlama";
            // 
            // btnStokSifirla
            // 
            this.btnStokSifirla.BackColor = System.Drawing.Color.Red;
            this.btnStokSifirla.ForeColor = System.Drawing.Color.Black;
            this.btnStokSifirla.Location = new System.Drawing.Point(241, 92);
            this.btnStokSifirla.Name = "btnStokSifirla";
            this.btnStokSifirla.Size = new System.Drawing.Size(159, 50);
            this.btnStokSifirla.TabIndex = 1;
            this.btnStokSifirla.Text = "Tüm Stokları Sıfırla";
            this.btnStokSifirla.UseVisualStyleBackColor = false;
            this.btnStokSifirla.Click += new System.EventHandler(this.btnStokSifirla_Click);
            // 
            // btnGunSonu
            // 
            this.btnGunSonu.BackColor = System.Drawing.Color.SpringGreen;
            this.btnGunSonu.ForeColor = System.Drawing.Color.Black;
            this.btnGunSonu.Location = new System.Drawing.Point(41, 92);
            this.btnGunSonu.Name = "btnGunSonu";
            this.btnGunSonu.Size = new System.Drawing.Size(159, 50);
            this.btnGunSonu.TabIndex = 0;
            this.btnGunSonu.Text = "Günü Kapat";
            this.btnGunSonu.UseVisualStyleBackColor = false;
            this.btnGunSonu.Click += new System.EventHandler(this.btnGunSonu_Click);
            // 
            // gridMasalar
            // 
            this.gridMasalar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridMasalar.Location = new System.Drawing.Point(592, 61);
            this.gridMasalar.Name = "gridMasalar";
            this.gridMasalar.RowHeadersWidth = 51;
            this.gridMasalar.RowTemplate.Height = 24;
            this.gridMasalar.Size = new System.Drawing.Size(286, 329);
            this.gridMasalar.TabIndex = 3;
            this.gridMasalar.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridMasalar_CellDoubleClick);
            // 
            // gridKategoriler
            // 
            this.gridKategoriler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridKategoriler.Location = new System.Drawing.Point(937, 61);
            this.gridKategoriler.Name = "gridKategoriler";
            this.gridKategoriler.RowHeadersWidth = 51;
            this.gridKategoriler.RowTemplate.Height = 24;
            this.gridKategoriler.Size = new System.Drawing.Size(286, 329);
            this.gridKategoriler.TabIndex = 4;
            this.gridKategoriler.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridKategoriler_CellDoubleClick);
            // 
            // AyaralarForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1055);
            this.Controls.Add(this.gridKategoriler);
            this.Controls.Add(this.gridMasalar);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "AyaralarForm";
            this.Text = "AyaralarForm";
            this.Load += new System.EventHandler(this.AyaralarForm_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridMasalar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridKategoriler)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnMasaEkle;
        private System.Windows.Forms.TextBox txtMasa;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnKategoriEkle;
        private System.Windows.Forms.TextBox txtKategori;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnStokSifirla;
        private System.Windows.Forms.Button btnGunSonu;
        private System.Windows.Forms.Button btnMasaSil;
        private System.Windows.Forms.Button btnKategoriSil;
        private System.Windows.Forms.DataGridView gridMasalar;
        private System.Windows.Forms.DataGridView gridKategoriler;
    }
}