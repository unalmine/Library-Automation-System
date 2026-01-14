using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace KutuphaneOtomasyonu2
{
    public partial class FrmIadeIslemi : Form
    {
        public FrmIadeIslemi()
        {
            InitializeComponent();
        }

        SQLBaglantisi bgl = new SQLBaglantisi();

        // Variables to hold the selected transaction details
        int secilenOduncID = -1;
        int secilenKitapID = -1;
        int gecikmeGun = 0;

        private void FrmIadeIslemi_Load(object sender, EventArgs e)
        {
            // Load the list immediately when form opens
            Listele("");
        }

        // --- CORE LISTING METHOD (STOCK COMPATIBLE) ---
        void Listele(string arama)
        {
            SqlConnection baglan = bgl.baglanti();

            // This query joins Odunc -> Uye -> Kitap directly (No Kopya table)
            // It calculates 'Delay' (Gecikme) using DATEDIFF
            string sql = @"
                SELECT 
                    O.OduncID,
                    O.KitapID,
                    U.Ad + ' ' + U.Soyad AS [Member Name],
                    K.KitapAdi AS [Book Title],
                    O.TahminiIadeTarihi AS [Due Date],
                    DATEDIFF(day, O.TahminiIadeTarihi, GETDATE()) AS [Delay (Days)]
                FROM Odunc O
                INNER JOIN Uye U ON O.UyeID = U.UyeID
                INNER JOIN Kitap K ON O.KitapID = K.KitapID
                WHERE O.Durum = 'Devam Ediyor' 
                AND (U.Ad LIKE @p1 OR U.Soyad LIKE @p1 OR K.KitapAdi LIKE @p1)";

            SqlDataAdapter da = new SqlDataAdapter(sql, baglan);
            da.SelectCommand.Parameters.AddWithValue("@p1", "%" + arama + "%");
            DataTable dt = new DataTable();
            da.Fill(dt);
            gridAktifOduncler.DataSource = dt;

            // Hide IDs to keep the UI clean
            if (gridAktifOduncler.Columns.Contains("OduncID")) gridAktifOduncler.Columns["OduncID"].Visible = false;
            if (gridAktifOduncler.Columns.Contains("KitapID")) gridAktifOduncler.Columns["KitapID"].Visible = false;
        }

        // Search box logic
        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            Listele(txtArama.Text);
            secilenOduncID = -1; // Reset selection on search
        }

        // --- GRID SELECTION LOGIC ---
        private void gridAktifOduncler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Capture the IDs needed for the return transaction
                secilenOduncID = Convert.ToInt32(gridAktifOduncler.Rows[e.RowIndex].Cells["OduncID"].Value);
                secilenKitapID = Convert.ToInt32(gridAktifOduncler.Rows[e.RowIndex].Cells["KitapID"].Value);

                // Get delay days (The SQL query calculated this for us)
                gecikmeGun = Convert.ToInt32(gridAktifOduncler.Rows[e.RowIndex].Cells["Delay (Days)"].Value);

                // Visual Feedback: Highlight the selected row Yellow
                foreach (DataGridViewRow row in gridAktifOduncler.Rows) row.DefaultCellStyle.BackColor = Color.White;
                gridAktifOduncler.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Yellow;
            }
        }

        // --- RETURN BUTTON LOGIC (TRANSACTION) ---
        private void btnIadeEt_Click(object sender, EventArgs e)
        {
            if (secilenOduncID == -1)
            {
                MessageBox.Show("Please select a book from the list to return.");
                return;
            }

            decimal cezaTutari = 0;

            // 1. Calculate Penalty if applicable
            if (gecikmeGun > 0)
            {
                cezaTutari = gecikmeGun * 5.0m; // 5 TL per day
                DialogResult cevap = MessageBox.Show(
                    $"This book is {gecikmeGun} days late.\nPenalty: {cezaTutari} TL.\n\nConfirm return and penalty?",
                    "Penalty Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (cevap == DialogResult.No) return;
            }
            else
            {
                DialogResult cevap = MessageBox.Show("Confirm book return?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (cevap == DialogResult.No) return;
            }

            // 2. Start Database Transaction
            SqlConnection baglan = bgl.baglanti();
            if (baglan.State == ConnectionState.Closed) baglan.Open();
            SqlTransaction trans = baglan.BeginTransaction();

            try
            {
                // A) Update Odunc status to 'Returned'
                SqlCommand cmdUpdateOdunc = new SqlCommand("UPDATE Odunc SET Durum='İade Edildi' WHERE OduncID=@p1", baglan, trans);
                cmdUpdateOdunc.Parameters.AddWithValue("@p1", secilenOduncID);
                cmdUpdateOdunc.ExecuteNonQuery();

                // B) Increase Book Stock (+1)
                SqlCommand cmdUpdateStok = new SqlCommand("UPDATE Kitap SET Stok = Stok + 1 WHERE KitapID=@p1", baglan, trans);
                cmdUpdateStok.Parameters.AddWithValue("@p1", secilenKitapID);
                cmdUpdateStok.ExecuteNonQuery();

                // C) Insert into Iade table
                SqlCommand cmdInsertIade = new SqlCommand("INSERT INTO Iade (OduncID, IadeTarihi) VALUES (@p1, @p2); SELECT SCOPE_IDENTITY();", baglan, trans);
                cmdInsertIade.Parameters.AddWithValue("@p1", secilenOduncID);
                cmdInsertIade.Parameters.AddWithValue("@p2", DateTime.Now);

                // Get the new IadeID for the penalty record
                int yeniIadeID = Convert.ToInt32(cmdInsertIade.ExecuteScalar());

                // D) Insert into Ceza table (Only if late)
                if (cezaTutari > 0)
                {
                    SqlCommand cmdInsertCeza = new SqlCommand("INSERT INTO Ceza (IadeID, CezaTutari) VALUES (@p1, @p2)", baglan, trans);
                    cmdInsertCeza.Parameters.AddWithValue("@p1", yeniIadeID);
                    cmdInsertCeza.Parameters.AddWithValue("@p2", cezaTutari);
                    cmdInsertCeza.ExecuteNonQuery();
                }

                // Commit Transaction
                trans.Commit();
                MessageBox.Show("Book returned successfully.");
                this.Close(); // Close form to return to main panel
            }
            catch (Exception ex)
            {
                trans.Rollback();
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}