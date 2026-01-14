using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace KutuphaneOtomasyonu2
{
    public partial class FrmPersonelIslemleri : Form
    {
        public FrmPersonelIslemleri()
        {
            InitializeComponent();
        }

        SQLBaglantisi bgl = new SQLBaglantisi();

        // Seçilen satırın ID'lerini tutalım
        int secilenPersonelID = -1;
        int secilenKullaniciID = -1;

        private void FrmPersonelIslemleri_Load(object sender, EventArgs e)
        {
            Listele();
        }

        // 1. LİSTELEME (Gorev, Tel ve Adres DAHİL)
        void Listele()
        {
            SqlConnection baglan = bgl.baglanti();
            // BURADA P.Gorev EKSİKTİ, EKLEDİK:
            string sql = @"
                SELECT 
                    P.PersonelID, 
                    P.KullaniciID, 
                    P.Ad, 
                    P.Soyad, 
                    P.Gorev,   -- ARTIK GÖREV DE GELİYOR
                    P.Tel, 
                    P.Adres, 
                    K.Email, 
                    K.Sifre 
                FROM Personel P
                INNER JOIN Kullanici K ON P.KullaniciID = K.KullaniciID";

            SqlDataAdapter da = new SqlDataAdapter(sql, baglan);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            // ID sütunlarını gizle
            if (dataGridView1.Columns.Contains("PersonelID")) dataGridView1.Columns["PersonelID"].Visible = false;
            if (dataGridView1.Columns.Contains("KullaniciID")) dataGridView1.Columns["KullaniciID"].Visible = false;
        }

        // 2. TIKLAYINCA KUTULARI DOLDUR
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                secilenPersonelID = Convert.ToInt32(row.Cells["PersonelID"].Value);
                secilenKullaniciID = Convert.ToInt32(row.Cells["KullaniciID"].Value);

                txtAd.Text = row.Cells["Ad"].Value.ToString();
                txtSoyad.Text = row.Cells["Soyad"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtSifre.Text = row.Cells["Sifre"].Value.ToString();

                // BOŞ OLABİLECEK ALANLAR İÇİN KONTROL (Null Check)
                txtTel.Text = row.Cells["Tel"].Value != DBNull.Value ? row.Cells["Tel"].Value.ToString() : "";
                txtAdres.Text = row.Cells["Adres"].Value != DBNull.Value ? row.Cells["Adres"].Value.ToString() : "";

                // Görev Kutusunu Doldur (Eğer txtGorev eklediysen)
                if (dataGridView1.Columns.Contains("Gorev"))
                {
                    txtGorev.Text = row.Cells["Gorev"].Value != DBNull.Value ? row.Cells["Gorev"].Value.ToString() : "";
                }
            }
        }

        // 3. KAYDET (Gorev Dahil)
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (txtAd.Text == "" || txtEmail.Text == "" || txtSifre.Text == "")
            {
                MessageBox.Show("Ad, Email ve Şifre zorunludur!");
                return;
            }

            SqlConnection baglan = bgl.baglanti();
            if (baglan.State == ConnectionState.Closed) baglan.Open();
            SqlTransaction trans = baglan.BeginTransaction();

            try
            {
                // A) Kullanıcı Ekle
                string sqlK = "INSERT INTO Kullanici (Email, Sifre, Rol) VALUES (@p1, @p2, 'Personel'); SELECT SCOPE_IDENTITY();";
                SqlCommand cmdK = new SqlCommand(sqlK, baglan, trans);
                cmdK.Parameters.AddWithValue("@p1", txtEmail.Text);
                cmdK.Parameters.AddWithValue("@p2", txtSifre.Text);
                int yeniKulID = Convert.ToInt32(cmdK.ExecuteScalar());

                // B) Personel Ekle (GOREV EKLENDİ)
                string sqlP = "INSERT INTO Personel (KullaniciID, Ad, Soyad, Gorev, Tel, Adres) VALUES (@p1, @p2, @p3, @p4, @p5, @p6)";
                SqlCommand cmdP = new SqlCommand(sqlP, baglan, trans);
                cmdP.Parameters.AddWithValue("@p1", yeniKulID);
                cmdP.Parameters.AddWithValue("@p2", txtAd.Text);
                cmdP.Parameters.AddWithValue("@p3", txtSoyad.Text);
                cmdP.Parameters.AddWithValue("@p4", txtGorev.Text); // YENİ
                cmdP.Parameters.AddWithValue("@p5", txtTel.Text);
                cmdP.Parameters.AddWithValue("@p6", txtAdres.Text);
                cmdP.ExecuteNonQuery();

                trans.Commit();
                MessageBox.Show("Personel eklendi.");
                Listele();
                Temizle();
            }
            catch (Exception ex) { trans.Rollback(); MessageBox.Show("Hata: " + ex.Message); }
        }

        // 4. GÜNCELLE (Gorev Dahil)
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            // 1. GÜVENLİK KONTROLÜ: Bir satır seçili mi?
            if (secilenPersonelID == -1)
            {
                MessageBox.Show("Lütfen önce tablodan ismini değiştirmek istediğiniz personeli seçiniz (Tıklayınız).");
                return;
            }

            // 2. KONTROL MESAJI (Test Amaçlı - Çalışınca bunu silebilirsin)
            // Bu mesaj çıkmıyorsa, butonun "Click" olayı bağlanmamış demektir!
            MessageBox.Show("Güncellenecek Personel ID: " + secilenPersonelID + "\nYeni İsim: " + txtAd.Text);

            SqlConnection baglan = bgl.baglanti();
            if (baglan.State == ConnectionState.Closed) baglan.Open();
            SqlTransaction trans = baglan.BeginTransaction();

            try
            {
                // A) KULLANICI TABLOSUNU GÜNCELLE (Email ve Şifre)
                string sqlK = "UPDATE Kullanici SET Email=@p1, Sifre=@p2 WHERE KullaniciID=@id";
                SqlCommand cmdK = new SqlCommand(sqlK, baglan, trans);
                cmdK.Parameters.AddWithValue("@p1", txtEmail.Text);
                cmdK.Parameters.AddWithValue("@p2", txtSifre.Text);
                cmdK.Parameters.AddWithValue("@id", secilenKullaniciID);
                cmdK.ExecuteNonQuery();

                // B) PERSONEL TABLOSUNU GÜNCELLE (Ad, Soyad, Görev, Tel, Adres)
                string sqlP = "UPDATE Personel SET Ad=@p1, Soyad=@p2, Gorev=@p3, Tel=@p4, Adres=@p5 WHERE PersonelID=@id";
                SqlCommand cmdP = new SqlCommand(sqlP, baglan, trans);
                cmdP.Parameters.AddWithValue("@p1", txtAd.Text);    // İsim buradan gidiyor
                cmdP.Parameters.AddWithValue("@p2", txtSoyad.Text);
                cmdP.Parameters.AddWithValue("@p3", txtGorev.Text); // Görev buradan gidiyor
                cmdP.Parameters.AddWithValue("@p4", txtTel.Text);
                cmdP.Parameters.AddWithValue("@p5", txtAdres.Text);
                cmdP.Parameters.AddWithValue("@id", secilenPersonelID); // Hangi personel?
                cmdP.ExecuteNonQuery();

                // Hata yoksa veritabanına işle
                trans.Commit();

                MessageBox.Show("Güncelleme Başarılı!");

                // Listeyi yenile ki değişikliği görelim
                Listele();

                // Kutuları ve hafızayı temizle
                Temizle();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                MessageBox.Show("Hata Oluştu: " + ex.Message);
            }
        }

        // 5. SİL
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenPersonelID == -1) { MessageBox.Show("Seçim yapınız."); return; }

            if (MessageBox.Show("Silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                SqlConnection baglan = bgl.baglanti();
                if (baglan.State == ConnectionState.Closed) baglan.Open();
                SqlTransaction trans = baglan.BeginTransaction();

                try
                {
                    SqlCommand cmdP = new SqlCommand("DELETE FROM Personel WHERE PersonelID=@p1", baglan, trans);
                    cmdP.Parameters.AddWithValue("@p1", secilenPersonelID);
                    cmdP.ExecuteNonQuery();

                    SqlCommand cmdK = new SqlCommand("DELETE FROM Kullanici WHERE KullaniciID=@p1", baglan, trans);
                    cmdK.Parameters.AddWithValue("@p1", secilenKullaniciID);
                    cmdK.ExecuteNonQuery();

                    trans.Commit();
                    MessageBox.Show("Silindi.");
                    Listele();
                    Temizle();
                }
                catch (Exception ex) { trans.Rollback(); MessageBox.Show("Hata: " + ex.Message); }
            }
        }

        void Temizle()
        {
            txtAd.Text = ""; txtSoyad.Text = ""; txtEmail.Text = ""; txtSifre.Text = "";
            txtTel.Text = ""; txtAdres.Text = ""; txtGorev.Text = "";
            secilenPersonelID = -1;
            secilenKullaniciID = -1;
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }
    }
}