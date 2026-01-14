using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // PERSONEL GİRİŞ BUTONU
        private void btnPersonelGiris_Click(object sender, EventArgs e)
        {
            FrmPersonelGiris fr = new FrmPersonelGiris();
            fr.Show();
            this.Hide(); // Ana ekranı gizle
        }

        // ÜYE GİRİŞ BUTONU
        private void btnUyeGiris_Click(object sender, EventArgs e)
        {
            FrmUyeGiris fr = new FrmUyeGiris();
            fr.Show();
            this.Hide(); // Ana ekranı gizle
        }

        // Form Yüklenirken (Şu an boş kalması en iyisi)
        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}