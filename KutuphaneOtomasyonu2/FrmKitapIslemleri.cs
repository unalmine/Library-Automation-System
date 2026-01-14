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
    public partial class FrmKitapIslemleri : Form
    {
        public FrmKitapIslemleri()
        {
            InitializeComponent();
        }

        // Global Bağlantı Nesnemiz
        SQLBaglantisi bgl = new SQLBaglantisi();

        // ---------------------------------------------------------
        // FORM YÜKLENİRKEN (Sadece Kategori ve Yayınevi Dolacak)
        // ---------------------------------------------------------
        private void FrmKitapIslemleri_Load(object sender, EventArgs e)
        {
            // 1. KATEGORİLERİ ÇEKME
            SqlCommand komutKategori = new SqlCommand("Select KategoriID, KategoriAd From Kategori", bgl.baglanti());
            SqlDataAdapter daKategori = new SqlDataAdapter(komutKategori);
            DataTable dtKategori = new DataTable();
            daKategori.Fill(dtKategori);

            cmbKategori.DisplayMember = "KategoriAd";
            cmbKategori.ValueMember = "KategoriID";
            cmbKategori.DataSource = dtKategori;

            // 2. YAYINEVLERİNİ ÇEKME
            SqlCommand komutYayin = new SqlCommand("Select YayinEviID, YayinEviAd From YayinEvi", bgl.baglanti());
            SqlDataAdapter daYayin = new SqlDataAdapter(komutYayin);
            DataTable dtYayin = new DataTable();
            daYayin.Fill(dtYayin);

            cmbYayinEvi.DisplayMember = "YayinEviAd";
            cmbYayinEvi.ValueMember = "YayinEviID";
            cmbYayinEvi.DataSource = dtYayin;

            // NOT: Yazar artık TextBox olduğu için buradan veri çekmeye gerek yok.
        }

        // ---------------------------------------------------------
        // LİSTELEME BUTONU (READ)
        // ---------------------------------------------------------
        private void btnListele_Click(object sender, EventArgs e)
        {
            // K.Stok EKLENDİ!
            string sorgu = "Select K.KitapID, K.KitapAdi, K.ISBN, K.YayinYili, K.Stok, KA.KategoriAd, YE.YayinEviAd, Y.Ad, Y.Soyad " +
                           "From Kitap K " +
                           "INNER JOIN Kategori KA ON K.KategoriID = KA.KategoriID " +
                           "INNER JOIN YayinEvi YE ON K.YayinEviID = YE.YayinEviID " +
                           "INNER JOIN KitapYazar KY ON K.KitapID = KY.KitapID " +
                           "INNER JOIN Yazar Y ON KY.YazarID = Y.YazarID";

            SqlDataAdapter da = new SqlDataAdapter(sorgu, bgl.baglanti());
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        // ---------------------------------------------------------
        // KAYDET BUTONU (CREATE + TRANSACTION + CHECK/INSERT LOGIC)
        // ---------------------------------------------------------
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // Önce basit bir doğrulama yapalım: Boş bırakmasınlar
            if (txtYazarAd.Text == "" || txtYazarSoyad.Text == "")
            {
                MessageBox.Show("Lütfen Yazar Adı ve Soyadını eksiksiz giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SqlConnection baglan = bgl.baglanti();
            if (baglan.State == ConnectionState.Closed) baglan.Open();

            SqlTransaction trans = baglan.BeginTransaction();

            try
            {
                // -----------------------------------------------------------------
                // 1. ADIM: KUTULARDAN VERİYİ AL (Parçalamaya gerek kalmadı!)
                // -----------------------------------------------------------------
                string yazarAd = txtYazarAd.Text.Trim();
                string yazarSoyad = txtYazarSoyad.Text.Trim();

                // -----------------------------------------------------------------
                // 2. ADIM: YAZAR KONTROLÜ (Check-Insert Logic)
                // -----------------------------------------------------------------
                int yazarID = 0;

                // Bu isim ve soyadda yazar var mı?
                SqlCommand komutYazarBul = new SqlCommand("Select YazarID From Yazar Where Ad=@a1 and Soyad=@a2", baglan, trans);
                komutYazarBul.Parameters.AddWithValue("@a1", yazarAd);
                komutYazarBul.Parameters.AddWithValue("@a2", yazarSoyad);

                object yazarSonuc = komutYazarBul.ExecuteScalar();

                if (yazarSonuc != null)
                {
                    // Yazar ZATEN VARSA ID'sini al
                    yazarID = Convert.ToInt32(yazarSonuc);
                }
                else
                {
                    // Yazar YOKSA ekle ve yeni ID'yi al
                    SqlCommand komutYazarEkle = new SqlCommand("INSERT INTO Yazar (Ad, Soyad) VALUES (@y1, @y2); SELECT SCOPE_IDENTITY();", baglan, trans);
                    komutYazarEkle.Parameters.AddWithValue("@y1", yazarAd);
                    komutYazarEkle.Parameters.AddWithValue("@y2", yazarSoyad);

                    yazarID = Convert.ToInt32(komutYazarEkle.ExecuteScalar());
                }

                // -----------------------------------------------------------------
                // 3. ADIM: KİTABI EKLE VE ID'Yİ AL
                // -----------------------------------------------------------------
                // 3. ADIM KISMINDAKİ SORGUNU ŞÖYLE DEĞİŞTİR:
                string sorguKitap = "INSERT INTO Kitap (KitapAdi, ISBN, YayinYili, KategoriID, YayinEviID, Stok) VALUES (@k1, @k2, @k3, @k4, @k5, @k6); SELECT SCOPE_IDENTITY();";
                SqlCommand komutKitap = new SqlCommand(sorguKitap, baglan, trans);

                komutKitap.Parameters.AddWithValue("@k1", txtKitapAd.Text);
                komutKitap.Parameters.AddWithValue("@k2", txtISBN.Text);
                komutKitap.Parameters.AddWithValue("@k3", txtYil.Text);
                komutKitap.Parameters.AddWithValue("@k4", cmbKategori.SelectedValue);
                komutKitap.Parameters.AddWithValue("@k5", cmbYayinEvi.SelectedValue);
                // BURASI EKLENDİ (NumericUpDown ismin neyse onu yaz):
                // Parametre ekleme kısmında ilgili satırı şöyle değiştir:
                // txtStok.Text yerine nudStok.Value kullanıyoruz.

                komutKitap.Parameters.AddWithValue("@k6", Convert.ToInt32(nudStok.Value));

                int yeniKitapID = Convert.ToInt32(komutKitap.ExecuteScalar());

                // -----------------------------------------------------------------
                // 4. ADIM: KİTAP - YAZAR İLİŞKİSİNİ KUR
                // -----------------------------------------------------------------
                SqlCommand komutIliski = new SqlCommand("INSERT INTO KitapYazar (KitapID, YazarID) VALUES (@z1, @z2)", baglan, trans);
                komutIliski.Parameters.AddWithValue("@z1", yeniKitapID);
                komutIliski.Parameters.AddWithValue("@z2", yazarID);
                komutIliski.ExecuteNonQuery();

                // HATA YOKSA ONAYLA
                trans.Commit();
                MessageBox.Show("Kitap ve Yazar başarıyla kaydedildi.", "Sistem", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Temizlik: Kutuları boşaltalım ki yeni kayıt için hazır olsun
                txtKitapAd.Text = "";
                txtISBN.Text = "";
                txtYil.Text = "";
                txtYazarAd.Text = "";
                txtYazarSoyad.Text = "";

                // Listeyi Yenile
                btnListele.PerformClick();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                MessageBox.Show("Bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenKitapID == -1)
            {
                MessageBox.Show("Lütfen listeden silinecek kitabı seçiniz.");
                return;
            }

            DialogResult cevap = MessageBox.Show("Bu kitabı ve yazar bağlantısını silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (cevap == DialogResult.Yes)
            {
                SqlConnection baglan = bgl.baglanti();
                if (baglan.State == ConnectionState.Closed) baglan.Open();
                SqlTransaction trans = baglan.BeginTransaction();

                try
                {
                    // Önce İlişkileri Sil (KitapYazar)
                    SqlCommand komutIliski = new SqlCommand("DELETE FROM KitapYazar WHERE KitapID=@k1", baglan, trans);
                    komutIliski.Parameters.AddWithValue("@k1", secilenKitapID);
                    komutIliski.ExecuteNonQuery();

                    // Sonra Kitabı Sil
                    SqlCommand komutKitap = new SqlCommand("DELETE FROM Kitap WHERE KitapID=@k1", baglan, trans);
                    komutKitap.Parameters.AddWithValue("@k1", secilenKitapID);
                    komutKitap.ExecuteNonQuery();

                    trans.Commit();
                    MessageBox.Show("Silme başarılı.");

                    // Temizlik
                    btnListele.PerformClick();
                    secilenKitapID = -1; // ID'yi sıfırla
                    txtKitapAd.Text = ""; // Kutuları temizle ki yanlışlıkla tekrar işlem yapılmasın
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }


        int secilenKitapID = -1;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                secilenKitapID = Convert.ToInt32(row.Cells["KitapID"].Value);
                txtKitapAd.Text = row.Cells["KitapAdi"].Value.ToString();
                txtISBN.Text = row.Cells["ISBN"].Value.ToString();
                txtYil.Text = row.Cells["YayinYili"].Value.ToString();

                // --- STOK KISMI BURASI (DÜZELTİLDİ) ---
                if (row.Cells["Stok"].Value != DBNull.Value)
                {
                    // Veritabanındaki int değeri, NumericUpDown'ın anlayacağı decimal'a çeviriyoruz
                    nudStok.Value = Convert.ToDecimal(row.Cells["Stok"].Value);
                }
                else
                {
                    nudStok.Value = 0; // Eğer boşsa 0 yap
                }
                // -

                cmbKategori.Text = row.Cells["KategoriAd"].Value.ToString();
                cmbYayinEvi.Text = row.Cells["YayinEviAd"].Value.ToString();
                txtYazarAd.Text = row.Cells["Ad"].Value.ToString();
                txtYazarSoyad.Text = row.Cells["Soyad"].Value.ToString();
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenKitapID == -1)
            {
                MessageBox.Show("Lütfen güncellenecek kitabı seçiniz.");
                return;
            }

            SqlConnection baglan = bgl.baglanti();
            if (baglan.State == ConnectionState.Closed) baglan.Open();
            SqlTransaction trans = baglan.BeginTransaction();

            try
            {
                // 1. YAZAR GÜNCELLEME / KONTROL
                // (Kullanıcı yazar ismini değiştirmiş olabilir, bu yüzden yine ID bulmamız lazım)
                string yazarAd = txtYazarAd.Text.Trim();
                string yazarSoyad = txtYazarSoyad.Text.Trim();
                int yazarID = 0;

                SqlCommand komutYazarBul = new SqlCommand("Select YazarID From Yazar Where Ad=@a1 and Soyad=@a2", baglan, trans);
                komutYazarBul.Parameters.AddWithValue("@a1", yazarAd);
                komutYazarBul.Parameters.AddWithValue("@a2", yazarSoyad);
                object sonuc = komutYazarBul.ExecuteScalar();

                if (sonuc != null)
                {
                    yazarID = Convert.ToInt32(sonuc);
                }
                else
                {
                    // Yeni yazar ismi girdiyse onu ekleyelim
                    SqlCommand komutYazarEkle = new SqlCommand("INSERT INTO Yazar (Ad, Soyad) VALUES (@y1, @y2); SELECT SCOPE_IDENTITY();", baglan, trans);
                    komutYazarEkle.Parameters.AddWithValue("@y1", yazarAd);
                    komutYazarEkle.Parameters.AddWithValue("@y2", yazarSoyad);
                    yazarID = Convert.ToInt32(komutYazarEkle.ExecuteScalar());
                }

                // 2. KİTAP BİLGİLERİNİ GÜNCELLE (UPDATE Sorgusu)
                // 2. KİTAP BİLGİLERİNİ GÜNCELLE KISMINI ŞÖYLE DEĞİŞTİR:
                string sorgu = "UPDATE Kitap SET KitapAdi=@k1, ISBN=@k2, YayinYili=@k3, KategoriID=@k4, YayinEviID=@k5, Stok=@k6 WHERE KitapID=@id";

                SqlCommand komutGuncelle = new SqlCommand(sorgu, baglan, trans);
                komutGuncelle.Parameters.AddWithValue("@k1", txtKitapAd.Text);
                komutGuncelle.Parameters.AddWithValue("@k2", txtISBN.Text);
                komutGuncelle.Parameters.AddWithValue("@k3", txtYil.Text);
                komutGuncelle.Parameters.AddWithValue("@k4", cmbKategori.SelectedValue);
                komutGuncelle.Parameters.AddWithValue("@k5", cmbYayinEvi.SelectedValue);
                // BURASI EKLENDİ:
                // Güncelleme parametrelerinde ilgili satırı şöyle değiştir:

                komutGuncelle.Parameters.AddWithValue("@k6", Convert.ToInt32(nudStok.Value));

                komutGuncelle.Parameters.AddWithValue("@id", secilenKitapID);
                komutGuncelle.ExecuteNonQuery();

                // 3. KİTAP-YAZAR BAĞINI GÜNCELLE
                // Eski bağı silip yenisini eklemek yerine UPDATE yapıyoruz
                SqlCommand komutBag = new SqlCommand("UPDATE KitapYazar SET YazarID=@y1 WHERE KitapID=@k1", baglan, trans);
                komutBag.Parameters.AddWithValue("@y1", yazarID);
                komutBag.Parameters.AddWithValue("@k1", secilenKitapID);
                komutBag.ExecuteNonQuery();

                trans.Commit();
                MessageBox.Show("Güncelleme başarılı!");
                btnListele.PerformClick();
                secilenKitapID = -1;
            }
            catch (Exception ex)
            {
                trans.Rollback();
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}