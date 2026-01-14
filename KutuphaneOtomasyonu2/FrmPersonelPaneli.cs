using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace KutuphaneOtomasyonu2
{
    public partial class FrmPersonelPaneli : Form
    {
        public FrmPersonelPaneli()
        {
            InitializeComponent();
        }

        SQLBaglantisi bgl = new SQLBaglantisi();

        // -------------------------------------------------------------
        // BU DEĞİŞKEN SAYESİNDE GİRİŞ YAPANIN KİM OLDUĞUNU BİLİYORUZ
        public string mail;
        // -------------------------------------------------------------

        // FORM YÜKLENİRKEN (LOAD)
        private void FrmPersonelPaneli_Load(object sender, EventArgs e)
        {
            // 1. İsim ve Görev Bilgisini Getir
            KisiselBilgileriGetir();

            // 2. Kitap Listesini Doldur
            Listele("Tumu");
        }

        // İSİM VE GÖREV GETİRME (ADMİN PANELİNDEKİ GİBİ)
        void KisiselBilgileriGetir()
        {
            // Eğer mail boşsa (Test amaçlı direk F5 ile açtıysan)
            if (string.IsNullOrEmpty(mail))
            {
                lblAdSoyad.Text = "Personel Modu";
                return;
            }

            SqlConnection baglan = bgl.baglanti();
            if (baglan.State == ConnectionState.Closed) baglan.Open();

            // Giriş yapan mailin sahibini bul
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
                // İsim Soyisim Yazdır
                lblAdSoyad.Text = "Hoş Geldiniz, " + dr["Ad"].ToString() + " " + dr["Soyad"].ToString();

                // Görev Yazdır
                if (dr["Gorev"] != DBNull.Value)
                    lblUnvan.Text = dr["Gorev"].ToString();
                else
                    lblUnvan.Text = "Personel";
            }
            baglan.Close();
        }

        // -------------------------------------------------------------
        // TEK VE GÜÇLÜ LİSTELEME METODU (ANA MOTOR)
        // (Eski ve hatalı olanı sildik, sadece bu kaldı)
        // -------------------------------------------------------------
        void Listele(string tur)
        {
            SqlConnection baglan = bgl.baglanti();
            if (baglan.State == ConnectionState.Closed) baglan.Open();

            // Odunc tablosunda 'KitapID' var, direkt oradan 'Kitap' tablosuna gidiyoruz.
            string sql = @"
                SELECT 
                    O.OduncID,
                    U.Ad + ' ' + U.Soyad AS [Üye],
                    K.KitapAdi AS [Kitap Adı],
                    O.OduncTarihi AS [Veriliş Trh],
                    O.TahminiIadeTarihi AS [Son Teslim],
                    I.IadeTarihi AS [Gerçek İade],
                    O.Durum AS [Durum],
                    DATEDIFF(day, O.TahminiIadeTarihi, ISNULL(I.IadeTarihi, GETDATE())) AS [Gecikme (Gün)],
                    C.CezaTutari AS [Ceza (TL)]
                FROM Odunc O
                INNER JOIN Uye U ON O.UyeID = U.UyeID
                INNER JOIN Kitap K ON O.KitapID = K.KitapID 
                LEFT JOIN Iade I ON O.OduncID = I.OduncID 
                LEFT JOIN Ceza C ON I.IadeID = C.IadeID
                WHERE 1=1 ";

            // Filtreleme Mantığı
            if (tur == "Gecikenler")
            {
                sql += " AND O.Durum = 'Devam Ediyor' AND O.TahminiIadeTarihi < CAST(GETDATE() AS DATE)";
            }
            // "Tumu" seçilirse ekstra filtre yok, hepsi gelir.

            sql += " ORDER BY O.OduncTarihi DESC"; // En son işlem en üstte

            SqlDataAdapter da = new SqlDataAdapter(sql, baglan);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            // ID'leri gizle
            if (dataGridView1.Columns.Contains("OduncID")) dataGridView1.Columns["OduncID"].Visible = false;

            baglan.Close();
        }

        // -------------------------------------------------------------
        // BUTON İŞLEMLERİ
        // -------------------------------------------------------------

        // Geciken Kitaplar Butonu
        private void btnGecikenKitaplar_Click(object sender, EventArgs e)
        {
            Listele("Gecikenler");
        }

        // Tüm Kayıtlar Butonu
        private void btnGecikenler_Click(object sender, EventArgs e)
        {
            Listele("Tumu");
        }

        // İade Al Butonu
        private void btnIadeAl_Click(object sender, EventArgs e)
        {
            FrmIadeIslemi fr = new FrmIadeIslemi();
            fr.ShowDialog();
            Listele("Tumu"); // İşlem bitince listeyi yenile
        }

        // Ödünç Ver Butonu
        private void btnOduncVer_Click(object sender, EventArgs e)
        {
            FrmOduncVer fr = new FrmOduncVer();
            fr.ShowDialog();
            Listele("Tumu"); // İşlem bitince listeyi yenile
        }

        // Ceza İşlemleri Butonu
        private void btnCeza_Click(object sender, EventArgs e)
        {
            SqlConnection baglan = bgl.baglanti();
            if (baglan.State == ConnectionState.Closed) baglan.Open();

            string sql = @"SELECT 
                    U.Ad + ' ' + U.Soyad AS [Üye], 
                    K.KitapAdi, 
                    C.CezaTutari, 
                    I.IadeTarihi 
                   FROM Ceza C 
                   INNER JOIN Iade I ON C.IadeID=I.IadeID 
                   INNER JOIN Odunc O ON I.OduncID=O.OduncID
                   INNER JOIN Uye U ON O.UyeID=U.UyeID
                   INNER JOIN Kitap K ON O.KitapID=K.KitapID";

            SqlDataAdapter da = new SqlDataAdapter(sql, baglan);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        // Üye ve Kitap Yönetimi Butonları (Rapora uygunluk için)
        private void btnUyeYonetimi_Click(object sender, EventArgs e)
        {
            FrmUyeIslemleri fr = new FrmUyeIslemleri();
            fr.ShowDialog();
        }

        private void btnKitapYonetimi_Click(object sender, EventArgs e)
        {
            FrmKitapIslemleri fr = new FrmKitapIslemleri();
            fr.ShowDialog();
        }

        // Tablo yüklendikten sonra satırları boyayan sihirli kod (Renklendirme)
        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (!dataGridView1.Columns.Contains("Gecikme (Gün)") || !dataGridView1.Columns.Contains("Durum"))
            {
                return;
            }

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                var gecikmeHucre = row.Cells["Gecikme (Gün)"].Value;
                var durumHucre = row.Cells["Durum"].Value;

                if (gecikmeHucre != null && durumHucre != null)
                {
                    string durum = durumHucre.ToString();
                    int gun = 0;
                    int.TryParse(gecikmeHucre.ToString(), out gun);

                    if (durum == "Devam Ediyor")
                    {
                        if (gun > 0) // Gecikmiş
                        {
                            row.DefaultCellStyle.BackColor = Color.Red;
                            row.DefaultCellStyle.ForeColor = Color.White;
                        }
                        else // Zamanı var
                        {
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                            row.DefaultCellStyle.ForeColor = Color.Black;
                        }
                    }
                    else if (durum == "İade Edildi")
                    {
                        row.DefaultCellStyle.BackColor = Color.LightGray;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                    }
                }
            }
            dataGridView1.ClearSelection();
        }
    }
}