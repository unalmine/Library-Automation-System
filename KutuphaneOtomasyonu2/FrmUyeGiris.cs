using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient; // SQL Kütüphanesi ŞART!

namespace KutuphaneOtomasyonu2
{
    public partial class FrmUyeGiris : Form
    {
        public FrmUyeGiris()
        {
            InitializeComponent();
        }

        // İŞTE EKSİK OLAN SATIR buydu! Artık 'bgl' hatası vermez.
        SQLBaglantisi bgl = new SQLBaglantisi();

        private void btnGiris_Click(object sender, EventArgs e)
        {
            SqlConnection baglan = bgl.baglanti();
            if (baglan.State == ConnectionState.Closed) baglan.Open();

            // Üye tablosundan ID'yi buluyoruz
            string sorgu = @"
                SELECT U.UyeID 
                FROM Kullanici K 
                INNER JOIN Uye U ON K.KullaniciID = U.KullaniciID 
                WHERE K.Email=@p1 AND K.Sifre=@p2 AND K.Rol='Uye'";

            SqlCommand komut = new SqlCommand(sorgu, baglan);
            // Tasarımdaki TextBox isimlerini kontrol et: txtEmail ve txtSifre olmalı
            komut.Parameters.AddWithValue("@p1", txtEmail.Text);
            komut.Parameters.AddWithValue("@p2", txtSifre.Text);

            object sonuc = komut.ExecuteScalar();

            if (sonuc != null)
            {
                int girisYapanID = Convert.ToInt32(sonuc);

                // Artık hata vermez çünkü ADIM 2'de burayı hazırladık
                FrmUyePaneli fr = new FrmUyePaneli(girisYapanID);
                fr.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı Email veya Şifre!");
            }
        }
    }
}