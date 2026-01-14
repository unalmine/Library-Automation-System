using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace KutuphaneOtomasyonu2
{
    public partial class FrmOdunc : Form
    {
        public FrmOdunc()
        {
            InitializeComponent();
        }

        SQLBaglantisi bgl = new SQLBaglantisi();

        private void FrmOdunc_Load(object sender, EventArgs e)
        {
            KutulariDoldur();
            EmanetleriListele();
            // Tarih seçimini bugünden 15 gün sonrasına ayarla
            dtpTarih.Value = DateTime.Now.AddDays(15);
        }

        // ----------------------------------------------------------------
        // 1. KUTULARI DOLDUR (ARTIK KOPYA YOK, STOK VAR)
        // ----------------------------------------------------------------
        void KutulariDoldur()
        {
            try
            {
                // A) ÜYELERİ DOLDUR
                SqlDataAdapter daUye = new SqlDataAdapter("SELECT UyeID, Ad + ' ' + Soyad AS AdSoyad FROM Uye", bgl.baglanti());
                DataTable dtUye = new DataTable();
                daUye.Fill(dtUye);
                cmbUye.DisplayMember = "AdSoyad";
                cmbUye.ValueMember = "UyeID";
                cmbUye.DataSource = dtUye;

                // B) KİTAPLARI DOLDUR (DÜZELTİLEN KISIM BURASI)
                // Artık KitapKopya tablosuna bakmıyoruz.
                // Sadece Stok sayısı 0'dan büyük olan kitapları getiriyoruz.
                string kitapSorgu = "SELECT KitapID, KitapAdi FROM Kitap WHERE Stok > 0 ORDER BY KitapAdi ASC";

                SqlDataAdapter daKitap = new SqlDataAdapter(kitapSorgu, bgl.baglanti());
                DataTable dtKitap = new DataTable();
                daKitap.Fill(dtKitap);

                cmbKitap.DisplayMember = "KitapAdi";
                cmbKitap.ValueMember = "KitapID";
                cmbKitap.DataSource = dtKitap;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri Yükleme Hatası: " + ex.Message);
            }
        }

        // ----------------------------------------------------------------
        // 2. LİSTELEME (Tabloyu Doldur)
        // ----------------------------------------------------------------
        void EmanetleriListele()
        {
            try
            {
                SqlConnection baglan = bgl.baglanti();
                // KitapKopya bağlantısını kaldırdık, direkt Kitap tablosuna bağladık.
                string sorgu = @"
                    SELECT 
                        O.OduncID, 
                        O.KitapID, -- Artık KopyaID değil KitapID var
                        U.Ad + ' ' + U.Soyad AS [Üye Adı],
                        K.KitapAdi AS [Kitap Adı],
                        O.OduncTarihi AS [Veriliş Tarihi],
                        O.TahminiIadeTarihi AS [Son İade Tarihi],
                        CASE 
                            WHEN O.Durum = 'İade Edildi' THEN 'İade Edildi'
                            WHEN O.TahminiIadeTarihi < CAST(GETDATE() AS DATE) AND O.Durum = 'Devam Ediyor' THEN 'GECİKMİŞ!'
                            ELSE 'Ödünçte'
                        END AS [Durum Bilgisi],
                        DATEDIFF(day, O.TahminiIadeTarihi, GETDATE()) AS [Gecikme (Gün)]
                    FROM Odunc O
                    INNER JOIN Uye U ON O.UyeID = U.UyeID
                    INNER JOIN Kitap K ON O.KitapID = K.KitapID
                    ORDER BY O.Durum ASC, O.OduncTarihi DESC";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglan);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Senin tasarımında Grid'in adı neyse onu kullan (dgwEmanetler veya dataGridView1)
                // Kodda dgwEmanetler olarak varsayıyorum, hata verirse ismini düzelt.
                // Eğer grid yoksa ve eklemediysen bu bloğu silebilirsin.
                // Ama resimde grid görünüyor, o yüzden ekliyorum:
                if (this.Controls.Find("dgwEmanetler", true).Length > 0)
                {
                    ((DataGridView)this.Controls.Find("dgwEmanetler", true)[0]).DataSource = dt;
                    // Gizlenecek sütunlar
                    ((DataGridView)this.Controls.Find("dgwEmanetler", true)[0]).Columns["OduncID"].Visible = false;
                    ((DataGridView)this.Controls.Find("dgwEmanetler", true)[0]).Columns["KitapID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                // Grid yoksa hata vermesin diye boş geçiyoruz veya mesaj basabilirsin
            }
        }

        // ----------------------------------------------------------------
        // 3. ÖDÜNÇ VER BUTONU (STOK DÜŞMELİ)
        // ----------------------------------------------------------------
        private void btnOduncVer_Click(object sender, EventArgs e)
        {
            if (cmbUye.SelectedValue == null || cmbKitap.SelectedValue == null)
            {
                MessageBox.Show("Lütfen Üye ve Kitap seçiniz.");
                return;
            }

            int secilenUyeID = Convert.ToInt32(cmbUye.SelectedValue);
            int secilenKitapID = Convert.ToInt32(cmbKitap.SelectedValue);
            DateTime iadeTarihi = dtpTarih.Value;

            SqlConnection baglan = bgl.baglanti();
            if (baglan.State == ConnectionState.Closed) baglan.Open();
            SqlTransaction trans = baglan.BeginTransaction();

            try
            {
                // A) Stok Kontrolü (Son bir kez daha bak)
                SqlCommand komutStok = new SqlCommand("SELECT Stok FROM Kitap WHERE KitapID=@k1", baglan, trans);
                komutStok.Parameters.AddWithValue("@k1", secilenKitapID);
                int mevcutStok = Convert.ToInt32(komutStok.ExecuteScalar());

                if (mevcutStok <= 0)
                {
                    MessageBox.Show("Bu kitabın stoğu tükenmiş!");
                    trans.Rollback();
                    return;
                }

                // B) Ödünç Tablosuna Ekle (KitapID ile)
                string sorguOdunc = "INSERT INTO Odunc (UyeID, KitapID, OduncTarihi, TahminiIadeTarihi, Durum, UzatildiMi) VALUES (@p1, @p2, @p3, @p4, 'Devam Ediyor', 0)";
                SqlCommand komutOdunc = new SqlCommand(sorguOdunc, baglan, trans);
                komutOdunc.Parameters.AddWithValue("@p1", secilenUyeID);
                komutOdunc.Parameters.AddWithValue("@p2", secilenKitapID);
                komutOdunc.Parameters.AddWithValue("@p3", DateTime.Now);
                komutOdunc.Parameters.AddWithValue("@p4", iadeTarihi);
                komutOdunc.ExecuteNonQuery();

                // C) Stok Sayısını Düş (-1)
                SqlCommand komutDus = new SqlCommand("UPDATE Kitap SET Stok = Stok - 1 WHERE KitapID = @k1", baglan, trans);
                komutDus.Parameters.AddWithValue("@k1", secilenKitapID);
                komutDus.ExecuteNonQuery();

                trans.Commit();
                MessageBox.Show("Kitap başarıyla verildi.");

                KutulariDoldur();   // Listeyi yenile (Stok değişti çünkü)
                EmanetleriListele();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // ----------------------------------------------------------------
        // 4. İADE AL BUTONU (CEZA HESAPLAMALI)
        // ----------------------------------------------------------------
        private void btnIadeAl_Click(object sender, EventArgs e)
        {
            // Grid ismini kontrol et, eğer grid kullanmıyorsan bu metodu kullanma.
            // Tasarımında "IADE AL" butonu varsa ve tabloya tıklayıp iade alacaksan bu lazım.
            // Bu kısım Grid üzerindeki seçime bağlıdır.

            // Eğer Admin panelinde Grid (dgwEmanetler) varsa:
            var grid = (DataGridView)this.Controls.Find("dgwEmanetler", true)[0];

            if (grid.CurrentRow == null)
            {
                MessageBox.Show("Lütfen tablodan iade edilecek işlemi seçiniz.");
                return;
            }

            int oduncID = Convert.ToInt32(grid.CurrentRow.Cells["OduncID"].Value);
            int kitapID = Convert.ToInt32(grid.CurrentRow.Cells["KitapID"].Value);
            DateTime sonTarih = Convert.ToDateTime(grid.CurrentRow.Cells["Son İade Tarihi"].Value);

            // Gecikme Hesapla
            TimeSpan fark = DateTime.Now - sonTarih;
            double ceza = 0;
            if (fark.Days > 0) ceza = fark.Days * 5.0; // Günlük 5 TL

            DialogResult cevap = MessageBox.Show($"Gecikme: {(fark.Days > 0 ? fark.Days : 0)} Gün\nCeza: {ceza} TL\nOnaylıyor musunuz?", "İade", MessageBoxButtons.YesNo);

            if (cevap == DialogResult.Yes)
            {
                SqlConnection baglan = bgl.baglanti();
                if (baglan.State == ConnectionState.Closed) baglan.Open();
                SqlTransaction trans = baglan.BeginTransaction();

                try
                {
                    // 1. Odunc Durumu -> İade Edildi
                    SqlCommand cmd1 = new SqlCommand("UPDATE Odunc SET Durum='İade Edildi' WHERE OduncID=@p1", baglan, trans);
                    cmd1.Parameters.AddWithValue("@p1", oduncID);
                    cmd1.ExecuteNonQuery();

                    // 2. Stok Artır (+1)
                    SqlCommand cmd2 = new SqlCommand("UPDATE Kitap SET Stok = Stok + 1 WHERE KitapID=@p1", baglan, trans);
                    cmd2.Parameters.AddWithValue("@p1", kitapID);
                    cmd2.ExecuteNonQuery();

                    // 3. İade Kaydı
                    SqlCommand cmd3 = new SqlCommand("INSERT INTO Iade (OduncID, IadeTarihi) VALUES (@p1, @p2); SELECT SCOPE_IDENTITY();", baglan, trans);
                    cmd3.Parameters.AddWithValue("@p1", oduncID);
                    cmd3.Parameters.AddWithValue("@p2", DateTime.Now);
                    int iadeID = Convert.ToInt32(cmd3.ExecuteScalar());

                    // 4. Ceza Varsa Ekle
                    if (ceza > 0)
                    {
                        SqlCommand cmd4 = new SqlCommand("INSERT INTO Ceza (IadeID, CezaTutari) VALUES (@p1, @p2)", baglan, trans);
                        cmd4.Parameters.AddWithValue("@p1", iadeID);
                        cmd4.Parameters.AddWithValue("@p2", ceza);
                        cmd4.ExecuteNonQuery();
                    }

                    trans.Commit();
                    MessageBox.Show("İade alındı.");
                    EmanetleriListele();
                    KutulariDoldur();
                }
                catch (Exception ex) { trans.Rollback(); MessageBox.Show(ex.Message); }
            }
        }
    }
}