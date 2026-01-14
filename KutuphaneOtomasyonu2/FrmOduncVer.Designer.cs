namespace KutuphaneOtomasyonu2
{
    partial class FrmOduncVer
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
            this.label1 = new System.Windows.Forms.Label();
            this.gridUyeler = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.gridKitaplar = new System.Windows.Forms.DataGridView();
            this.btnOduncVer = new System.Windows.Forms.Button();
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.txtUyeAra = new System.Windows.Forms.MaskedTextBox();
            this.txtKitapAra = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.gridUyeler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridKitaplar)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(47, 94);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "ÜYE ARA";
            // 
            // gridUyeler
            // 
            this.gridUyeler.BackgroundColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.gridUyeler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridUyeler.Location = new System.Drawing.Point(41, 140);
            this.gridUyeler.Name = "gridUyeler";
            this.gridUyeler.RowHeadersWidth = 62;
            this.gridUyeler.RowTemplate.Height = 28;
            this.gridUyeler.Size = new System.Drawing.Size(369, 618);
            this.gridUyeler.TabIndex = 2;
            this.gridUyeler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridUyeler_CellClick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(486, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "KİTAP ARA:";
            // 
            // gridKitaplar
            // 
            this.gridKitaplar.BackgroundColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.gridKitaplar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridKitaplar.Location = new System.Drawing.Point(490, 140);
            this.gridKitaplar.Name = "gridKitaplar";
            this.gridKitaplar.RowHeadersWidth = 62;
            this.gridKitaplar.RowTemplate.Height = 28;
            this.gridKitaplar.Size = new System.Drawing.Size(364, 618);
            this.gridKitaplar.TabIndex = 5;
            this.gridKitaplar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridKitaplar_CellClick);
            // 
            // btnOduncVer
            // 
            this.btnOduncVer.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnOduncVer.Location = new System.Drawing.Point(1172, 235);
            this.btnOduncVer.Name = "btnOduncVer";
            this.btnOduncVer.Size = new System.Drawing.Size(128, 53);
            this.btnOduncVer.TabIndex = 6;
            this.btnOduncVer.Text = "ÖDÜNÇ VER";
            this.btnOduncVer.UseVisualStyleBackColor = false;
            this.btnOduncVer.Click += new System.EventHandler(this.btnOduncVer_Click);
            // 
            // dtpTarih
            // 
            this.dtpTarih.Location = new System.Drawing.Point(930, 140);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new System.Drawing.Size(421, 26);
            this.dtpTarih.TabIndex = 7;
            // 
            // txtUyeAra
            // 
            this.txtUyeAra.Location = new System.Drawing.Point(151, 95);
            this.txtUyeAra.Name = "txtUyeAra";
            this.txtUyeAra.Size = new System.Drawing.Size(259, 26);
            this.txtUyeAra.TabIndex = 8;
            this.txtUyeAra.TextChanged += new System.EventHandler(this.txtUyeAra_TextChanged);
            // 
            // txtKitapAra
            // 
            this.txtKitapAra.Location = new System.Drawing.Point(588, 98);
            this.txtKitapAra.Name = "txtKitapAra";
            this.txtKitapAra.Size = new System.Drawing.Size(266, 26);
            this.txtKitapAra.TabIndex = 9;
            this.txtKitapAra.TextChanged += new System.EventHandler(this.txtKitapAra_TextChanged);
            // 
            // FrmOduncVer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1426, 912);
            this.Controls.Add(this.txtKitapAra);
            this.Controls.Add(this.txtUyeAra);
            this.Controls.Add(this.dtpTarih);
            this.Controls.Add(this.btnOduncVer);
            this.Controls.Add(this.gridKitaplar);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.gridUyeler);
            this.Controls.Add(this.label1);
            this.Name = "FrmOduncVer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmOduncVer";
            this.Load += new System.EventHandler(this.FrmOduncVer_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridUyeler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridKitaplar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView gridUyeler;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView gridKitaplar;
        private System.Windows.Forms.Button btnOduncVer;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.MaskedTextBox txtUyeAra;
        private System.Windows.Forms.TextBox txtKitapAra;
    }
}