namespace KutuphaneOtomasyonu2
{
    partial class FrmIadeIslemi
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
            this.txtArama = new System.Windows.Forms.TextBox();
            this.gridAktifOduncler = new System.Windows.Forms.DataGridView();
            this.btnIadeEt = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridAktifOduncler)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 73);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "ÜYE ADI ARA:";
            // 
            // txtArama
            // 
            this.txtArama.Location = new System.Drawing.Point(178, 70);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new System.Drawing.Size(483, 26);
            this.txtArama.TabIndex = 1;
            this.txtArama.TextChanged += new System.EventHandler(this.txtArama_TextChanged);
            // 
            // gridAktifOduncler
            // 
            this.gridAktifOduncler.BackgroundColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.gridAktifOduncler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridAktifOduncler.Location = new System.Drawing.Point(35, 145);
            this.gridAktifOduncler.Name = "gridAktifOduncler";
            this.gridAktifOduncler.RowHeadersWidth = 62;
            this.gridAktifOduncler.RowTemplate.Height = 28;
            this.gridAktifOduncler.Size = new System.Drawing.Size(747, 493);
            this.gridAktifOduncler.TabIndex = 2;
            this.gridAktifOduncler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridAktifOduncler_CellClick);
            // 
            // btnIadeEt
            // 
            this.btnIadeEt.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnIadeEt.Location = new System.Drawing.Point(809, 581);
            this.btnIadeEt.Name = "btnIadeEt";
            this.btnIadeEt.Size = new System.Drawing.Size(119, 57);
            this.btnIadeEt.TabIndex = 3;
            this.btnIadeEt.Text = "İADE AL";
            this.btnIadeEt.UseVisualStyleBackColor = false;
            this.btnIadeEt.Click += new System.EventHandler(this.btnIadeEt_Click);
            // 
            // FrmIadeIslemi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(954, 705);
            this.Controls.Add(this.btnIadeEt);
            this.Controls.Add(this.gridAktifOduncler);
            this.Controls.Add(this.txtArama);
            this.Controls.Add(this.label1);
            this.Name = "FrmIadeIslemi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmIadeIslemi";
            this.Load += new System.EventHandler(this.FrmIadeIslemi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridAktifOduncler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.DataGridView gridAktifOduncler;
        private System.Windows.Forms.Button btnIadeEt;
    }
}