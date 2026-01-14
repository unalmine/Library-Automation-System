using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace KutuphaneOtomasyonu2
{
    public partial class FrmOduncVer : Form
    {
        public FrmOduncVer()
        {
            InitializeComponent();
        }

        SQLBaglantisi bgl = new SQLBaglantisi();

        // Seçilen satırların ID'lerini tutacak değişkenler
        int secilenUyeID = -1;
        int secilenKitapID = -1;

        private void FrmOduncVer_Load(object sender, EventArgs e)
        {
            // Form açılırken listeleri boş parametreyle çağır (Hepsi gelsin)
            UyeListele("");
            KitapListele("");

            // Tarih kutusunu 15 gün sonrasına ayarla
            dtpTarih.Value = DateTime.Now.AddDays(15);
        }

        // --- 1. ÜYE LİSTELEME FONKSİYONU (SQL İLE FİLTRELEME) ---
        // --- 1. ÜYE LİSTELEME FONKSİYONU ---
        void UyeListele(string arama)
        {
            SqlConnection baglan = bgl.baglanti();
            if (baglan.State == ConnectionState.Closed) baglan.Open();

            // DÜZELTME: "Email" kısmını sildik çünkü veritabanında bu isimle yokmuş.
            // Sadece var olanları çekiyoruz: UyeID, Ad, Soyad, Tel
            string sql = "SELECT UyeID, Ad, Soyad, Tel FROM Uye WHERE Ad LIKE @p1 OR Soyad LIKE @p1";

            SqlDataAdapter da = new SqlDataAdapter(sql, baglan);
            da.SelectCommand.Parameters.AddWithValue("@p1", "%" + arama + "%");

            DataTable dt = new DataTable();
            da.Fill(dt);
            gridUyeler.DataSource = dt;

            // ID'yi gizle
            if (gridUyeler.Columns.Contains("UyeID")) gridUyeler.Columns["UyeID"].Visible = false;

            baglan.Close();
        }

        // --- 2. KİTAP LİSTELEME FONKSİYONU (SQL İLE FİLTRELEME) ---
        void KitapListele(string arama)
        {
            SqlConnection baglan = bgl.baglanti();
            if (baglan.State == ConnectionState.Closed) baglan.Open();

            // Sadece Stoku olanları ve arama kelimesine uyanları getir
            string sql = "SELECT KitapID, KitapAdi, ISBN, Stok FROM Kitap WHERE Stok > 0 AND (KitapAdi LIKE @p1 OR ISBN LIKE @p1)";

            SqlDataAdapter da = new SqlDataAdapter(sql, baglan);
            da.SelectCommand.Parameters.AddWithValue("@p1", "%" + arama + "%");

            DataTable dt = new DataTable();
            da.Fill(dt);
            gridKitaplar.DataSource = dt; // Senin DataGrid adın gridKitaplar olmalı

            if (gridKitaplar.Columns.Contains("KitapID")) gridKitaplar.Columns["KitapID"].Visible = false;

            baglan.Close();
        }

        // --- 3. ARAMA KUTULARI ---

        // Üye Arama Kutusu değiştikçe veritabanından yeniden çek
        private void txtUyeAra_TextChanged(object sender, EventArgs e)
        {
            
            UyeListele(txtUyeAra.Text);
            secilenUyeID = -1; // Liste değişince seçimi sıfırla
        }

        // Kitap Arama Kutusu değiştikçe veritabanından yeniden çek
        private void txtKitapAra_TextChanged(object sender, EventArgs e)
        {
            KitapListele(txtKitapAra.Text);
            secilenKitapID = -1; // Liste değişince seçimi sıfırla
        }

        // --- 4. SEÇİM İŞLEMLERİ (Satıra Tıklayınca) ---

        private void gridUyeler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                secilenUyeID = Convert.ToInt32(gridUyeler.Rows[e.RowIndex].Cells["UyeID"].Value);

                // Görsel olarak sarıya boya
                foreach (DataGridViewRow row in gridUyeler.Rows) row.DefaultCellStyle.BackColor = Color.White;
                gridUyeler.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Yellow;
            }
        }

        private void gridKitaplar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                secilenKitapID = Convert.ToInt32(gridKitaplar.Rows[e.RowIndex].Cells["KitapID"].Value);

                // Görsel olarak sarıya boya
                foreach (DataGridViewRow row in gridKitaplar.Rows) row.DefaultCellStyle.BackColor = Color.White;
                gridKitaplar.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Yellow;
            }
        }

        // --- 5. ÖDÜNÇ VER BUTONU ---
        private void btnOduncVer_Click(object sender, EventArgs e)
        {
            if (secilenUyeID == -1 || secilenKitapID == -1)
            {
                MessageBox.Show("Lütfen listeden bir ÜYE ve bir KİTAP seçiniz.");
                return;
            }

            SqlConnection baglan = bgl.baglanti();
            if (baglan.State == ConnectionState.Closed) baglan.Open();
            SqlTransaction trans = baglan.BeginTransaction();

            try
            {
                // A) ODUNC TABLOSUNA EKLE
                SqlCommand cmdOdunc = new SqlCommand("INSERT INTO Odunc (UyeID, KitapID, OduncTarihi, TahminiIadeTarihi, Durum, UzatildiMi) VALUES (@p1, @p2, @p3, @p4, 'Devam Ediyor', 0)", baglan, trans);
                cmdOdunc.Parameters.AddWithValue("@p1", secilenUyeID);
                cmdOdunc.Parameters.AddWithValue("@p2", secilenKitapID);
                cmdOdunc.Parameters.AddWithValue("@p3", DateTime.Now);
                cmdOdunc.Parameters.AddWithValue("@p4", dtpTarih.Value);
                cmdOdunc.ExecuteNonQuery();

                // B) STOK DÜŞ
                SqlCommand cmdStok = new SqlCommand("UPDATE Kitap SET Stok = Stok - 1 WHERE KitapID=@p1", baglan, trans);
                cmdStok.Parameters.AddWithValue("@p1", secilenKitapID);
                cmdStok.ExecuteNonQuery();

                trans.Commit();
                MessageBox.Show("Kitap başarıyla verildi.");

                // Listeleri yenile
                KitapListele(txtKitapAra.Text);
                this.Close();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                baglan.Close();
            }
        }
    }
}