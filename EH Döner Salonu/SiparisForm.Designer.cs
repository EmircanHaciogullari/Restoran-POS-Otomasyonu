namespace EH_Döner_Salonu
{
    partial class SiparisForm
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
            this.lblSeciliMasa = new System.Windows.Forms.Label();
            this.gridMenu = new System.Windows.Forms.DataGridView();
            this.lstAdisyon = new System.Windows.Forms.ListBox();
            this.lblToplam = new System.Windows.Forms.Label();
            this.btnSiparisTamamla = new System.Windows.Forms.Button();
            this.flpMasalar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnOdemeAl = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridMenu)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSeciliMasa
            // 
            this.lblSeciliMasa.AutoSize = true;
            this.lblSeciliMasa.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSeciliMasa.Location = new System.Drawing.Point(94, 48);
            this.lblSeciliMasa.Name = "lblSeciliMasa";
            this.lblSeciliMasa.Size = new System.Drawing.Size(103, 16);
            this.lblSeciliMasa.TabIndex = 0;
            this.lblSeciliMasa.Text = "Masa Seçiniz:";
            // 
            // gridMenu
            // 
            this.gridMenu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridMenu.Location = new System.Drawing.Point(398, 48);
            this.gridMenu.Name = "gridMenu";
            this.gridMenu.RowHeadersWidth = 51;
            this.gridMenu.RowTemplate.Height = 24;
            this.gridMenu.Size = new System.Drawing.Size(408, 500);
            this.gridMenu.TabIndex = 2;
            this.gridMenu.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridMenu_CellDoubleClick);
            // 
            // lstAdisyon
            // 
            this.lstAdisyon.FormattingEnabled = true;
            this.lstAdisyon.ItemHeight = 16;
            this.lstAdisyon.Location = new System.Drawing.Point(812, 48);
            this.lstAdisyon.Name = "lstAdisyon";
            this.lstAdisyon.Size = new System.Drawing.Size(271, 500);
            this.lstAdisyon.TabIndex = 3;
            this.lstAdisyon.DoubleClick += new System.EventHandler(this.lstAdisyon_DoubleClick);
            // 
            // lblToplam
            // 
            this.lblToplam.AutoSize = true;
            this.lblToplam.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplam.Location = new System.Drawing.Point(890, 572);
            this.lblToplam.Name = "lblToplam";
            this.lblToplam.Size = new System.Drawing.Size(103, 16);
            this.lblToplam.TabIndex = 4;
            this.lblToplam.Text = "Toplum Tutar:";
            // 
            // btnSiparisTamamla
            // 
            this.btnSiparisTamamla.BackColor = System.Drawing.Color.LimeGreen;
            this.btnSiparisTamamla.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSiparisTamamla.Location = new System.Drawing.Point(533, 554);
            this.btnSiparisTamamla.Name = "btnSiparisTamamla";
            this.btnSiparisTamamla.Size = new System.Drawing.Size(140, 52);
            this.btnSiparisTamamla.TabIndex = 5;
            this.btnSiparisTamamla.Text = "Sipariş Ekle";
            this.btnSiparisTamamla.UseVisualStyleBackColor = false;
            this.btnSiparisTamamla.Click += new System.EventHandler(this.btnSiparisTamamla_Click);
            // 
            // flpMasalar
            // 
            this.flpMasalar.Location = new System.Drawing.Point(11, 86);
            this.flpMasalar.Name = "flpMasalar";
            this.flpMasalar.Size = new System.Drawing.Size(374, 520);
            this.flpMasalar.TabIndex = 6;
            // 
            // btnOdemeAl
            // 
            this.btnOdemeAl.BackColor = System.Drawing.Color.SpringGreen;
            this.btnOdemeAl.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOdemeAl.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnOdemeAl.Location = new System.Drawing.Point(533, 624);
            this.btnOdemeAl.Name = "btnOdemeAl";
            this.btnOdemeAl.Size = new System.Drawing.Size(139, 52);
            this.btnOdemeAl.TabIndex = 7;
            this.btnOdemeAl.Text = "Ödeme Al";
            this.btnOdemeAl.UseVisualStyleBackColor = false;
            this.btnOdemeAl.Click += new System.EventHandler(this.btnOdemeAl_Click);
            // 
            // SiparisForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1055);
            this.Controls.Add(this.btnOdemeAl);
            this.Controls.Add(this.flpMasalar);
            this.Controls.Add(this.btnSiparisTamamla);
            this.Controls.Add(this.lblToplam);
            this.Controls.Add(this.lstAdisyon);
            this.Controls.Add(this.gridMenu);
            this.Controls.Add(this.lblSeciliMasa);
            this.Name = "SiparisForm";
            this.Text = "SiparisForm";
            this.Load += new System.EventHandler(this.SiparisForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridMenu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSeciliMasa;
        private System.Windows.Forms.DataGridView gridMenu;
        private System.Windows.Forms.ListBox lstAdisyon;
        private System.Windows.Forms.Label lblToplam;
        private System.Windows.Forms.Button btnSiparisTamamla;
        private System.Windows.Forms.FlowLayoutPanel flpMasalar;
        private System.Windows.Forms.Button btnOdemeAl;
    }
}