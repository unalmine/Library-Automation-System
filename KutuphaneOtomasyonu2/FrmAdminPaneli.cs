using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace KutuphaneOtomasyonu2
{
    public partial class FrmAdminPaneli : Form
    {
        public FrmAdminPaneli()
        {
            InitializeComponent();
        }

        SQLBaglantisi bgl = new SQLBaglantisi();

        // MAİL DEĞİŞKENİ (Giriş ekranından gelecek)
        public string mail;

        private void FrmAdminPaneli_Load(object sender, EventArgs e)
        {
            // Form açılınca hem istatistikleri hem ismi getir
            IstatistikleriGuncelle();
            IsimGetir();
        }

        void IsimGetir()
        {
            // Eğer mail boş geldiyse (Test için direk açtıysan)
            if (string.IsNullOrEmpty(mail))
            {
                lblAdSoyad.Text = "Admin Modu";
                return;
            }

            SqlConnection baglan = bgl.baglanti();
            if (baglan.State == ConnectionState.Closed) baglan.Open();

            // Mail adresine göre Ad, Soyad ve Görev bilgisini çek
            string sql = @"
                SELECT P.Ad, P.Soyad, P.Gorev 
                FROM Personel P
                INNER JOIN Kullanici K ON P.KullaniciID = K.KullaniciID
                WHERE K.Email = @p1";

            SqlCommand cmd = new SqlCommand(sql, baglan);
            cmd.Parameters.AddWithValue("@p1", mail);

            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                // BURADAKİ LABEL İSİMLERİ SENİN FORMUNDAKİLERLE AYNI OLMALI
                lblAdSoyad.Text = "Hoş Geldiniz, " + dr["Ad"].ToString() + " " + dr["Soyad"].ToString();

                if (dr["Gorev"] != DBNull.Value)
                    lblUnvan.Text = dr["Gorev"].ToString();
                else
                    lblUnvan.Text = "Yönetici";
            }
            baglan.Close();
        }

        void IstatistikleriGuncelle()
        {
            // Senin eski istatistik kodların (Hata vermemesi için basitçe koydum)
            SqlConnection baglan = bgl.baglanti();
            if (baglan.State == ConnectionState.Closed) baglan.Open();
            try
            {
                SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Uye", baglan);
                lblToplamUye.Text = cmd1.ExecuteScalar().ToString();

                SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Odunc WHERE Durum = 'Devam Ediyor'", baglan);
                lblEmanetSay.Text = cmd2.ExecuteScalar().ToString();

                SqlCommand cmd3 = new SqlCommand("SELECT ISNULL(SUM(CezaTutari), 0) FROM Ceza", baglan);
                lblToplamCeza.Text = cmd3.ExecuteScalar().ToString() + " TL";
            }
            catch { }
            baglan.Close();
        }

        // BUTONLAR (Linklemeyi unutma!)
        private void btnKitapIslemleri_Click(object sender, EventArgs e) { FrmKitapIslemleri fr = new FrmKitapIslemleri(); fr.Show(); }
        private void btnUyeIslemleri_Click(object sender, EventArgs e) { FrmUyeIslemleri fr = new FrmUyeIslemleri(); fr.Show(); }
        private void btnOduncIslemleri_Click(object sender, EventArgs e) { FrmOdunc fr = new FrmOdunc(); fr.Show(); }
        private void btnPersonelIslemleri_Click(object sender, EventArgs e) { FrmPersonelIslemleri fr = new FrmPersonelIslemleri(); fr.ShowDialog(); }
    }
}