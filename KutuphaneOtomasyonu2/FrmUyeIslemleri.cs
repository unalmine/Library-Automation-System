using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient; // SQL Kütüphanesi

namespace KutuphaneOtomasyonu2
{
    public partial class FrmUyeIslemleri : Form
    {
        public FrmUyeIslemleri()
        {
            InitializeComponent();
        }

        // Global Bağlantı Nesnemiz
        SQLBaglantisi bgl = new SQLBaglantisi();

        // Güncelleme ve Silme işlemleri için hangi satıra tıklandığını tutan değişken
        int secilenUyeID = -1;
        int secilenKullaniciID = -1;
        // -------------------------------------------------------------
        // 1. LİSTELEME (READ)
        // -------------------------------------------------------------
        private void btnListele_Click(object sender, EventArgs e)
        {
            // SQL Sorgusu: Uye (U) ve Kullanici (K) tablolarını birleştiriyoruz.
            // U.KullaniciID ile K.KullaniciID birbirine eşit olanları yan yana getirir.
            // btnListele veya Load içindeki sorgu:
            string sorgu = "Select U.UyeID, U.KullaniciID, U.Ad, U.Soyad, U.Tel, U.Adres, K.Email, K.Sifre " +
                           "From Uye U " +
                           "INNER JOIN Kullanici K ON U.KullaniciID = K.KullaniciID";
            // ... gerisi aynı

            // Bağlantı nesneni kullanarak veriyi çek
            SqlDataAdapter da = new SqlDataAdapter(sorgu, bgl.baglanti());

            // Hafızada sanal bir tablo oluştur
            DataTable dt = new DataTable();

            // Sanal tabloyu verilerle doldur
            da.Fill(dt);

            // DataGridView aracına bu tabloyu kaynağı olarak göster
            dataGridView1.DataSource = dt;
        }

        // -------------------------------------------------------------
        // 2. KAYDETME (CREATE)
        // -------------------------------------------------------------
       

        // -------------------------------------------------------------
        // 3. TIKLAYINCA BİLGİLERİ KUTULARA ÇEKME (CELL CLICK)
        // -------------------------------------------------------------
        // DİKKAT: Tasarım ekranında Grid'e tıklayıp Events(Şimşek) kısmından CellClick'i bağlamayı unutma!
        // Veya bu kodu yapıştırdıktan sonra form tasarımında tabloya çift tıklarsan Visual Studio bağlar mı emin ol.
        // EN GARANTİ YOL: Tasarımda Tabloyu seç -> Events (Şimşek) -> CellClick yanına çift tıkla, oluşan boşluğa bu içini yapıştır.
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Başlığa tıklanırsa hata vermesin diye kontrol
            if (e.RowIndex >= 0)
            {
                // Tıklanan satırı al
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // İŞTE EKSİK OLAN PARÇA BU:
                secilenUyeID = Convert.ToInt32(row.Cells["UyeID"].Value);
                secilenKullaniciID = Convert.ToInt32(row.Cells["KullaniciID"].Value);

                // Mevcut Kutuları Doldur
                // (ID değişkenini güncelleme işlemi için hafızada tutuyorsan buraya ekle)
                // secilenUyeID = Convert.ToInt32(row.Cells["UyeID"].Value); 

                txtAd.Text = row.Cells["Ad"].Value.ToString();
                txtSoyad.Text = row.Cells["Soyad"].Value.ToString();
                txtTel.Text = row.Cells["Tel"].Value.ToString();
                txtAdres.Text = row.Cells["Adres"].Value.ToString();

                // --- YENİ EKLENEN KISIM ---
                // Artık sorgumuzda "Email" ve "Sifre" sütunları da var, o yüzden hata vermez.
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtSifre.Text = row.Cells["Sifre"].Value.ToString();
            }
        }

        // -------------------------------------------------------------
        // 4. SİLME (DELETE)
        // -------------------------------------------------------------
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenUyeID == -1)
            {
                MessageBox.Show("Lütfen silinecek üyeyi seçiniz.");
                return;
            }

            DialogResult cevap = MessageBox.Show("Bu üyeyi ve giriş bilgilerini tamamen silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (cevap == DialogResult.Yes)
            {
                SqlConnection baglan = bgl.baglanti();
                if (baglan.State == ConnectionState.Closed) baglan.Open();

                // Silme işleminde de Transaction kullanalım ki yarım kalmasın
                SqlTransaction trans = baglan.BeginTransaction();

                try
                {
                    // 1. Önce UYE tablosundan sil (Çünkü FK bağımlılığı var)
                    SqlCommand komutUyeSil = new SqlCommand("DELETE FROM Uye WHERE UyeID=@p1", baglan, trans);
                    komutUyeSil.Parameters.AddWithValue("@p1", secilenUyeID);
                    komutUyeSil.ExecuteNonQuery();

                    // 2. Sonra KULLANICI tablosundan sil (Login bilgisi de gitsin)
                    SqlCommand komutKullSil = new SqlCommand("DELETE FROM Kullanici WHERE KullaniciID=@k1", baglan, trans);
                    komutKullSil.Parameters.AddWithValue("@k1", secilenKullaniciID); // CellClick'te bunu almıştık
                    komutKullSil.ExecuteNonQuery();

                    trans.Commit();
                    MessageBox.Show("Üye ve giriş kayıtları silindi.");

                    Temizle();
                    btnListele.PerformClick();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }


        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            // 1. Seçim Yapılmış mı Kontrolü
            if (secilenUyeID == -1)
            {
                MessageBox.Show("Lütfen listeden güncellenecek üyeyi seçiniz.");
                return;
            }

            SqlConnection baglan = bgl.baglanti();
            if (baglan.State == ConnectionState.Closed) baglan.Open();
            SqlTransaction trans = baglan.BeginTransaction();

            try
            {
                // 2. ÖNCE KULLANICI BİLGİLERİNİ (Email, Şifre) GÜNCELLE
                string sorguKullanici = "UPDATE Kullanici SET Email=@k1, Sifre=@k2 WHERE KullaniciID=@id";
                SqlCommand komutKullanici = new SqlCommand(sorguKullanici, baglan, trans);
                komutKullanici.Parameters.AddWithValue("@k1", txtEmail.Text.Trim());
                komutKullanici.Parameters.AddWithValue("@k2", txtSifre.Text.Trim());
                komutKullanici.Parameters.AddWithValue("@id", secilenKullaniciID);
                komutKullanici.ExecuteNonQuery();

                // 3. SONRA ÜYE BİLGİLERİNİ (Ad, Soyad vb.) GÜNCELLE
                string sorguUye = "UPDATE Uye SET Ad=@u1, Soyad=@u2, Tel=@u3, Adres=@u4 WHERE UyeID=@id";
                SqlCommand komutUye = new SqlCommand(sorguUye, baglan, trans);
                komutUye.Parameters.AddWithValue("@u1", txtAd.Text.Trim());
                komutUye.Parameters.AddWithValue("@u2", txtSoyad.Text.Trim());
                komutUye.Parameters.AddWithValue("@u3", txtTel.Text.Trim());
                komutUye.Parameters.AddWithValue("@u4", txtAdres.Text.Trim());
                komutUye.Parameters.AddWithValue("@id", secilenUyeID);
                komutUye.ExecuteNonQuery();

                // Her şey yolundaysa onayla
                trans.Commit();
                MessageBox.Show("Üye bilgileri ve şifresi başarıyla güncellendi.");

                // Listeyi yenile ve değişkenleri sıfırla
                btnListele.PerformClick(); // veya Listele() metodunu çağır
             
                // Kutuları temizle
                Temizle();
                // Tel ve Adres kutularını da temizle...
            }
            catch (Exception ex)
            {
                trans.Rollback();
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void FrmUyeIslemleri_Load(object sender, EventArgs e)
        {
            // Form açılır açılmaz listeyi getirsin
            btnListele.PerformClick();

            // (Opsiyonel) Şifre kutusu karakterini gizle
            // txtSifre.PasswordChar = '*'; 
        }
        // Bu metodu butonların dışına, boş bir yere yapıştır
        void Temizle()
        {
            // Kutuların içini boşalt
            txtAd.Text = "";
            txtSoyad.Text = "";
            txtTel.Text = "";
            txtAdres.Text = "";
            txtEmail.Text = "";
            txtSifre.Text = "";

            // Hafızadaki seçimleri sıfırla (Çok önemli!)
            secilenUyeID = -1;
            secilenKullaniciID = -1;
        }

        // Bu satır tasarım ekranında çift tıklayınca otomatik oluşur
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // --- BURADAN AŞAĞISINI YAPIŞTIR ---

            // 1. Basit Doğrulama
            if (txtAd.Text == "" || txtSoyad.Text == "" || txtEmail.Text == "" || txtSifre.Text == "")
            {
                MessageBox.Show("Ad, Soyad, Email ve Şifre alanları zorunludur!", "Uyarı");
                return;
            }

            SqlConnection baglan = bgl.baglanti();
            if (baglan.State == ConnectionState.Closed) baglan.Open();

            // Transaction Başlatıyoruz
            SqlTransaction trans = baglan.BeginTransaction();

            try
            {
                // ADIM 1: KULLANICI TABLOSUNA EKLEME
                string sorguKullanici = "INSERT INTO Kullanici (Email, Sifre, Rol) VALUES (@p1, @p2, 'Uye'); SELECT SCOPE_IDENTITY();";

                SqlCommand komutKullanici = new SqlCommand(sorguKullanici, baglan, trans);
                komutKullanici.Parameters.AddWithValue("@p1", txtEmail.Text.Trim());
                komutKullanici.Parameters.AddWithValue("@p2", txtSifre.Text.Trim());

                object yeniIDObj = komutKullanici.ExecuteScalar();
                int yeniKullaniciID = Convert.ToInt32(yeniIDObj);

                // ADIM 2: UYE TABLOSUNA EKLEME
                string sorguUye = "INSERT INTO Uye (KullaniciID, Ad, Soyad, Tel, Adres) VALUES (@u1, @u2, @u3, @u4, @u5)";

                SqlCommand komutUye = new SqlCommand(sorguUye, baglan, trans);
                komutUye.Parameters.AddWithValue("@u1", yeniKullaniciID);
                komutUye.Parameters.AddWithValue("@u2", txtAd.Text.Trim());
                komutUye.Parameters.AddWithValue("@u3", txtSoyad.Text.Trim());
                komutUye.Parameters.AddWithValue("@u4", txtTel.Text.Trim()); // txtTel yoksa formuna eklemeyi unutma
                komutUye.Parameters.AddWithValue("@u5", txtAdres.Text.Trim()); // txtAdres yoksa formuna eklemeyi unutma

                komutUye.ExecuteNonQuery();

                trans.Commit();
                MessageBox.Show("Yeni üye ve giriş bilgileri başarıyla oluşturuldu.");

                // Temizlik
                txtAd.Text = ""; txtSoyad.Text = ""; txtEmail.Text = ""; txtSifre.Text = "";
            }
            catch (Exception ex)
            {
                trans.Rollback();
                if (ex.Message.Contains("UNIQUE KEY"))
                {
                    MessageBox.Show("Bu E-Mail adresi zaten kullanılıyor!");
                }
                else
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
            // --- BURAYA KADAR ---
        }
    }
}