namespace KutuphaneOtomasyonu2
{
    partial class FrmOdunc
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
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbUye = new System.Windows.Forms.ComboBox();
            this.cmbKitap = new System.Windows.Forms.ComboBox();
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.btnOduncVer = new System.Windows.Forms.Button();
            this.btnIadeAl = new System.Windows.Forms.Button();
            this.dgwEmanetler = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgwEmanetler)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(55, 96);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Üye Seçimi";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(55, 244);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Kitap Seçimi";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(56, 378);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Tarih Seçimi";
            // 
            // cmbUye
            // 
            this.cmbUye.FormattingEnabled = true;
            this.cmbUye.Location = new System.Drawing.Point(56, 144);
            this.cmbUye.Name = "cmbUye";
            this.cmbUye.Size = new System.Drawing.Size(298, 28);
            this.cmbUye.TabIndex = 3;
            // 
            // cmbKitap
            // 
            this.cmbKitap.FormattingEnabled = true;
            this.cmbKitap.Location = new System.Drawing.Point(61, 299);
            this.cmbKitap.Name = "cmbKitap";
            this.cmbKitap.Size = new System.Drawing.Size(293, 28);
            this.cmbKitap.TabIndex = 4;
            // 
            // dtpTarih
            // 
            this.dtpTarih.Location = new System.Drawing.Point(56, 441);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new System.Drawing.Size(306, 26);
            this.dtpTarih.TabIndex = 5;
            // 
            // btnOduncVer
            // 
            this.btnOduncVer.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnOduncVer.Location = new System.Drawing.Point(61, 575);
            this.btnOduncVer.Name = "btnOduncVer";
            this.btnOduncVer.Size = new System.Drawing.Size(121, 72);
            this.btnOduncVer.TabIndex = 6;
            this.btnOduncVer.Text = "ÖDÜNÇ VER";
            this.btnOduncVer.UseVisualStyleBackColor = false;
            this.btnOduncVer.Click += new System.EventHandler(this.btnOduncVer_Click);
            // 
            // btnIadeAl
            // 
            this.btnIadeAl.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnIadeAl.Location = new System.Drawing.Point(248, 575);
            this.btnIadeAl.Name = "btnIadeAl";
            this.btnIadeAl.Size = new System.Drawing.Size(114, 72);
            this.btnIadeAl.TabIndex = 7;
            this.btnIadeAl.Text = "İADE AL";
            this.btnIadeAl.UseVisualStyleBackColor = false;
            this.btnIadeAl.Click += new System.EventHandler(this.btnIadeAl_Click);
            // 
            // dgwEmanetler
            // 
            this.dgwEmanetler.BackgroundColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.dgwEmanetler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgwEmanetler.Location = new System.Drawing.Point(489, 96);
            this.dgwEmanetler.Name = "dgwEmanetler";
            this.dgwEmanetler.RowHeadersWidth = 62;
            this.dgwEmanetler.RowTemplate.Height = 28;
            this.dgwEmanetler.Size = new System.Drawing.Size(1090, 593);
            this.dgwEmanetler.TabIndex = 8;
            // 
            // FrmOdunc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1731, 894);
            this.Controls.Add(this.dgwEmanetler);
            this.Controls.Add(this.btnIadeAl);
            this.Controls.Add(this.btnOduncVer);
            this.Controls.Add(this.dtpTarih);
            this.Controls.Add(this.cmbKitap);
            this.Controls.Add(this.cmbUye);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FrmOdunc";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmOdunc";
            this.Load += new System.EventHandler(this.FrmOdunc_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgwEmanetler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbUye;
        private System.Windows.Forms.ComboBox cmbKitap;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.Button btnOduncVer;
        private System.Windows.Forms.Button btnIadeAl;
        private System.Windows.Forms.DataGridView dgwEmanetler;
    }
}