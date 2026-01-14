namespace KutuphaneOtomasyonu2
{
    partial class FrmUyePaneli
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
            this.lblKarsilama = new System.Windows.Forms.Label();
            this.gridUyeKitaplari = new System.Windows.Forms.DataGridView();
            this.btnSureUzat = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridUyeKitaplari)).BeginInit();
            this.SuspendLayout();
            // 
            // lblKarsilama
            // 
            this.lblKarsilama.AutoSize = true;
            this.lblKarsilama.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKarsilama.Location = new System.Drawing.Point(35, 69);
            this.lblKarsilama.Name = "lblKarsilama";
            this.lblKarsilama.Size = new System.Drawing.Size(0, 32);
            this.lblKarsilama.TabIndex = 0;
            // 
            // gridUyeKitaplari
            // 
            this.gridUyeKitaplari.BackgroundColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.gridUyeKitaplari.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridUyeKitaplari.Location = new System.Drawing.Point(32, 153);
            this.gridUyeKitaplari.Name = "gridUyeKitaplari";
            this.gridUyeKitaplari.RowHeadersWidth = 62;
            this.gridUyeKitaplari.RowTemplate.Height = 28;
            this.gridUyeKitaplari.Size = new System.Drawing.Size(1278, 366);
            this.gridUyeKitaplari.TabIndex = 1;
            // 
            // btnSureUzat
            // 
            this.btnSureUzat.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnSureUzat.Location = new System.Drawing.Point(1104, 548);
            this.btnSureUzat.Name = "btnSureUzat";
            this.btnSureUzat.Size = new System.Drawing.Size(206, 50);
            this.btnSureUzat.TabIndex = 2;
            this.btnSureUzat.Text = "SÜRE UZAT (+15 GÜN)";
            this.btnSureUzat.UseVisualStyleBackColor = false;
            this.btnSureUzat.Click += new System.EventHandler(this.btnSureUzat_Click);
            // 
            // FrmUyePaneli
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1331, 681);
            this.Controls.Add(this.btnSureUzat);
            this.Controls.Add(this.gridUyeKitaplari);
            this.Controls.Add(this.lblKarsilama);
            this.Name = "FrmUyePaneli";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmUyePaneli";
            this.Load += new System.EventHandler(this.FrmUyePaneli_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridUyeKitaplari)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblKarsilama;
        private System.Windows.Forms.DataGridView gridUyeKitaplari;
        private System.Windows.Forms.Button btnSureUzat;
    }
}