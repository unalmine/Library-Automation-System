using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace KutuphaneOtomasyonu2
{
    // Sınıf adının dosya adınla (FrmPersonelGiris) aynı olduğundan emin ol
    public partial class FrmPersonelGiris : Form
    {
        public FrmPersonelGiris()
        {
            InitializeComponent();
        }

        SQLBaglantisi bgl = new SQLBaglantisi();

        private void btnGiris_Click(object sender, EventArgs e)
        {
            // 1. Kutular boş mu?
            if (string.IsNullOrEmpty(txtEmail.Text) || string.IsNullOrEmpty(txtSifre.Text))
            {
                MessageBox.Show("Email ve Şifre giriniz.");
                return;
            }

            SqlConnection baglan = bgl.baglanti();
            if (baglan.State == ConnectionState.Closed) baglan.Open();

            try
            {
                // 2. Kullanıcıyı Sorgula
                SqlCommand cmd = new SqlCommand("SELECT * FROM Kullanici WHERE Email=@p1 AND Sifre=@p2", baglan);
                cmd.Parameters.AddWithValue("@p1", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@p2", txtSifre.Text.Trim());

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    string rol = dr["Rol"].ToString();

                    if (rol == "Admin")
                    {
                        FrmAdminPaneli fr = new FrmAdminPaneli();

                        // --- ADMİN İÇİN ZATEN VARDI ---
                        fr.mail = txtEmail.Text;
                        // ------------------------------

                        fr.Show();
                        this.Hide();
                    }
                    else if (rol == "Personel")
                    {
                        FrmPersonelPaneli fr = new FrmPersonelPaneli();

                        // --- İŞTE EKLEMEN GEREKEN EKSİK SATIR BURASI! ---
                        fr.mail = txtEmail.Text; // Artık Personel paneli de maili biliyor!
                        // ------------------------------------------------

                        fr.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Bu panele giriş yetkiniz yok.");
                    }
                }
                else
                {
                    MessageBox.Show("Hatalı Email veya Şifre!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                baglan.Close();
            }
        }

        private void FrmPersonelGiris_Load(object sender, EventArgs e)
        {

        }
    }
}