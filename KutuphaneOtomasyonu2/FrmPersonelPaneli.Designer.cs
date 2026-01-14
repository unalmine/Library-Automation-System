namespace KutuphaneOtomasyonu2
{
    partial class FrmPersonelPaneli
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
            this.lblAdSoyad = new System.Windows.Forms.Label();
            this.btnOduncVer = new System.Windows.Forms.Button();
            this.btnIadeAl = new System.Windows.Forms.Button();
            this.btnGecikenler = new System.Windows.Forms.Button();
            this.btnCeza = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.lblUnvan = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblAdSoyad
            // 
            this.lblAdSoyad.AutoSize = true;
            this.lblAdSoyad.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAdSoyad.Location = new System.Drawing.Point(12, 26);
            this.lblAdSoyad.Name = "lblAdSoyad";
            this.lblAdSoyad.Size = new System.Drawing.Size(0, 29);
            this.lblAdSoyad.TabIndex = 0;
            // 
            // btnOduncVer
            // 
            this.btnOduncVer.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnOduncVer.Location = new System.Drawing.Point(52, 268);
            this.btnOduncVer.Name = "btnOduncVer";
            this.btnOduncVer.Size = new System.Drawing.Size(114, 53);
            this.btnOduncVer.TabIndex = 1;
            this.btnOduncVer.Text = "Ödünç Ver";
            this.btnOduncVer.UseVisualStyleBackColor = false;
            this.btnOduncVer.Click += new System.EventHandler(this.btnOduncVer_Click);
            // 
            // btnIadeAl
            // 
            this.btnIadeAl.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnIadeAl.Location = new System.Drawing.Point(52, 396);
            this.btnIadeAl.Name = "btnIadeAl";
            this.btnIadeAl.Size = new System.Drawing.Size(114, 55);
            this.btnIadeAl.TabIndex = 2;
            this.btnIadeAl.Text = "Kitap İade";
            this.btnIadeAl.UseVisualStyleBackColor = false;
            this.btnIadeAl.Click += new System.EventHandler(this.btnIadeAl_Click);
            // 
            // btnGecikenler
            // 
            this.btnGecikenler.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnGecikenler.Location = new System.Drawing.Point(52, 647);
            this.btnGecikenler.Name = "btnGecikenler";
            this.btnGecikenler.Size = new System.Drawing.Size(114, 71);
            this.btnGecikenler.TabIndex = 3;
            this.btnGecikenler.Text = "Güncel Kayıtları Listele";
            this.btnGecikenler.UseVisualStyleBackColor = false;
            this.btnGecikenler.Click += new System.EventHandler(this.btnGecikenler_Click);
            // 
            // btnCeza
            // 
            this.btnCeza.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnCeza.Location = new System.Drawing.Point(52, 520);
            this.btnCeza.Name = "btnCeza";
            this.btnCeza.Size = new System.Drawing.Size(114, 69);
            this.btnCeza.TabIndex = 4;
            this.btnCeza.Text = "Ceza İşlemleri";
            this.btnCeza.UseVisualStyleBackColor = false;
            this.btnCeza.Click += new System.EventHandler(this.btnCeza_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(197, 220);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1172, 498);
            this.dataGridView1.TabIndex = 5;
            this.dataGridView1.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dataGridView1_DataBindingComplete);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(192, 175);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(231, 31);
            this.label2.TabIndex = 6;
            this.label2.Text = "📋 Güncel Kayıtlar";
            // 
            // lblUnvan
            // 
            this.lblUnvan.AutoSize = true;
            this.lblUnvan.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblUnvan.Location = new System.Drawing.Point(13, 64);
            this.lblUnvan.Name = "lblUnvan";
            this.lblUnvan.Size = new System.Drawing.Size(0, 27);
            this.lblUnvan.TabIndex = 7;
            // 
            // FrmPersonelPaneli
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1427, 840);
            this.Controls.Add(this.lblUnvan);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnCeza);
            this.Controls.Add(this.btnGecikenler);
            this.Controls.Add(this.btnIadeAl);
            this.Controls.Add(this.btnOduncVer);
            this.Controls.Add(this.lblAdSoyad);
            this.Name = "FrmPersonelPaneli";
            this.Text = "FrmPersonelPaneli";
            this.Load += new System.EventHandler(this.FrmPersonelPaneli_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.Button btnOduncVer;
        private System.Windows.Forms.Button btnIadeAl;
        private System.Windows.Forms.Button btnGecikenler;
        private System.Windows.Forms.Button btnCeza;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblUnvan;
    }
}