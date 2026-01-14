using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace KutuphaneOtomasyonu2
{
    public partial class FrmUyePaneli : Form
    {
        // 1. KAPI GİRİŞİ: Bu değişken, giriş yapan öğrencinin ID'sini tutacak.
        public int gelenID;

        // Yapıcı Metot (Form ilk oluşurken çalışır)
        public FrmUyePaneli(int id)
        {
            InitializeComponent();
            gelenID = id; // Kapıdan gelen ID'yi cebimize koyduk.
        }

        SQLBaglantisi bgl = new SQLBaglantisi();

        // 2. FORM YÜKLENİRKEN (LOAD)
        private void FrmUyePaneli_Load(object sender, EventArgs e)
        {
            IsimGetir();          // Hoşgeldin yazısını ayarla
            KitaplarimiListele(); // Tabloyu doldur
        }

        // A) İSİM GETİRME FONKSİYONU
        void IsimGetir()
        {
            SqlConnection baglan = bgl.baglanti();
            if (baglan.State == ConnectionState.Closed) baglan.Open();

            // UyeID'ye göre ismi çek
            SqlCommand cmd = new SqlCommand("SELECT Ad, Soyad FROM Uye WHERE UyeID=@p1", baglan);
            cmd.Parameters.AddWithValue("@p1", gelenID);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                lblKarsilama.Text = "Hoşgeldin, " + dr["Ad"].ToString() + " " + dr["Soyad"].ToString();
            }
            baglan.Close();
        }

        // B) KİTAP LİSTELEME FONKSİYONU (GÜÇLENDİRİLMİŞ)
        void KitaplarimiListele()
        {
            SqlConnection baglan = bgl.baglanti();
            if (baglan.State == ConnectionState.Closed) baglan.Open();

            // SQL Sorgusunu GÜNCELLEDİK
            // Artık 'Uzatma Hakkı' sütunu daha zeki davranıyor:
            // 1. Eğer süre uzatılmışsa -> 'Kullanıldı'
            // 2. Eğer gün bugünden küçükse (Gecikmişse) -> 'Süresi Geçti'
            // 3. Hiçbiri değilse -> 'Var'
            string sorgu = @"
        SELECT 
            O.OduncID,
            K.KitapAdi AS [Kitap Adı],
            O.OduncTarihi AS [Alış Tarihi],
            O.TahminiIadeTarihi AS [Son Teslim],
            I.IadeTarihi AS [İade Tarihi],
            O.Durum AS [Durum],
            DATEDIFF(day, O.TahminiIadeTarihi, ISNULL(I.IadeTarihi, GETDATE())) AS [Gecikme (Gün)],
            C.CezaTutari AS [Ceza (TL)],
            CASE 
                WHEN O.UzatildiMi = 1 THEN 'Kullanıldı'
                WHEN O.TahminiIadeTarihi < CAST(GETDATE() AS DATE) AND I.IadeTarihi IS NULL THEN 'Süresi Geçti'
                ELSE 'Var' 
            END AS [Uzatma Hakkı]
        FROM Odunc O
        INNER JOIN Kitap K ON O.KitapID = K.KitapID
        LEFT JOIN Iade I ON O.OduncID = I.OduncID
        LEFT JOIN Ceza C ON I.IadeID = C.IadeID
        WHERE O.UyeID = @p1
        ORDER BY O.OduncTarihi DESC";

            SqlDataAdapter da = new SqlDataAdapter(sorgu, baglan);
            da.SelectCommand.Parameters.AddWithValue("@p1", gelenID);
            DataTable dt = new DataTable();
            da.Fill(dt);
            gridUyeKitaplari.DataSource = dt;

            if (gridUyeKitaplari.Columns.Contains("OduncID"))
                gridUyeKitaplari.Columns["OduncID"].Visible = false;

            Renklendir();

            baglan.Close();
        }

        // C) RENKLENDİRME VE GÖRSELLEŞTİRME
        void Renklendir()
        {
            foreach (DataGridViewRow row in gridUyeKitaplari.Rows)
            {
                var gecikmeHucre = row.Cells["Gecikme (Gün)"].Value;
                var durumHucre = row.Cells["Durum"].Value;

                if (gecikmeHucre != null && durumHucre != null)
                {
                    int gun = 0;
                    int.TryParse(gecikmeHucre.ToString(), out gun); // Güvenli çeviri
                    string durum = durumHucre.ToString();

                    if (durum == "Devam Ediyor")
                    {
                        if (gun > 0) // Gecikmiş (Süresi geçmiş)
                        {
                            row.DefaultCellStyle.BackColor = Color.Red;
                            row.DefaultCellStyle.ForeColor = Color.White;
                        }
                        else if (gun >= -3) // 3 gün veya daha az kalmış (Yaklaşıyor)
                        {
                            // Dikkat: Gecikme negatif çıkar (örn: -2 gün kaldı). 
                            // O yüzden -3'ten büyükse diyoruz (-1, -2, -3)
                            row.DefaultCellStyle.BackColor = Color.Yellow;
                            row.DefaultCellStyle.ForeColor = Color.Black;
                        }
                        else // Sorun yok, zamanı var
                        {
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                        }
                    }
                    else // İade Edilmiş kitaplar
                    {
                        row.DefaultCellStyle.BackColor = Color.LightGray; // Gri olsun, kapansın
                    }
                }
            }
            gridUyeKitaplari.ClearSelection();
        }

        // D) BUTONA TIKLAYINCA (SÜRE UZATMA)
        private void btnSureUzat_Click(object sender, EventArgs e)
        {
            // 1. Kitap seçili mi?
            if (gridUyeKitaplari.CurrentRow == null)
            {
                MessageBox.Show("Lütfen listeden süresini uzatmak istediğiniz kitabı seçin.");
                return;
            }

            // Seçilen satırdaki bilgileri alalım
            int oduncID = Convert.ToInt32(gridUyeKitaplari.CurrentRow.Cells["OduncID"].Value);
            string hakDurumu = gridUyeKitaplari.CurrentRow.Cells["Uzatma Hakkı"].Value.ToString();
            string durum = gridUyeKitaplari.CurrentRow.Cells["Durum"].Value.ToString();
            DateTime sonTarih = Convert.ToDateTime(gridUyeKitaplari.CurrentRow.Cells["Son Teslim"].Value);

            // 2. Kitap zaten iade edilmiş mi?
            if (durum != "Devam Ediyor")
            {
                MessageBox.Show("İade ettiğiniz bir kitabın süresini uzatamazsınız.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. Hakkı var mı?
            if (hakDurumu == "Kullanıldı")
            {
                MessageBox.Show("Bu kitap için uzatma hakkınızı zaten kullandınız!", "Hak Bitti", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 4. Gecikmiş mi?
            if (sonTarih < DateTime.Now)
            {
                MessageBox.Show("Süresi geçen kitaplar uzatılamaz! Lütfen kütüphaneye gidip iade ediniz ve cezasını ödeyiniz.", "Gecikme Cezası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 5. Her şey tamamsa uzatalım
            SqlConnection baglan = bgl.baglanti();
            if (baglan.State == ConnectionState.Closed) baglan.Open();

            try
            {
                // Tarihi 15 gün ileri at ve 'UzatildiMi' kutusunu işaretle (1 yap)
                string sql = "UPDATE Odunc SET TahminiIadeTarihi = DATEADD(day, 15, TahminiIadeTarihi), UzatildiMi = 1 WHERE OduncID = @p1";
                SqlCommand komut = new SqlCommand(sql, baglan);
                komut.Parameters.AddWithValue("@p1", oduncID);
                komut.ExecuteNonQuery();

                MessageBox.Show("İşlem Başarılı! Kitap süresi 15 gün uzatıldı.");

                // Listeyi yenile ki yeni tarihi ve değişen rengi görelim
                KitaplarimiListele();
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
    }
}