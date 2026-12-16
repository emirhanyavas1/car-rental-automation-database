using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace AracKiralamaOtomasyonu
{
    public class KiralamaForm : Form
    {
        private readonly int _aktifPersonelId;

        private readonly ComboBox cmbMusteri;
        private readonly ComboBox cmbArac;
        private readonly DateTimePicker dtpAlis;
        private readonly DateTimePicker dtpTeslim;
        private readonly Label lblToplamTutar;
        private readonly DataGridView dgvKiralamalar;

        public KiralamaForm(int aktifPersonelId)
        {
            _aktifPersonelId = aktifPersonelId;

            Text = "Kiralama ve Teslim Alma";
            Size = new Size(780, 500);
            StartPosition = FormStartPosition.CenterScreen;

            Label l1 = new Label { Text = "Müşteri:", Location = new Point(20, 22), AutoSize = true };
            cmbMusteri = new ComboBox { Location = new Point(100, 18), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };

            Label l2 = new Label { Text = "Müsait Araç:", Location = new Point(380, 22), AutoSize = true };
            cmbArac = new ComboBox { Location = new Point(470, 18), Width = 270, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbArac.SelectedIndexChanged += (_, _) => TutariHesapla();

            Label l3 = new Label { Text = "Alış Tarihi:", Location = new Point(20, 62), AutoSize = true };
            dtpAlis = new DateTimePicker { Location = new Point(100, 58), Width = 150, Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            dtpAlis.ValueChanged += (_, _) => TutariHesapla();

            Label l4 = new Label { Text = "Teslim Tarihi:", Location = new Point(270, 62), AutoSize = true };
            dtpTeslim = new DateTimePicker { Location = new Point(360, 58), Width = 150, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(1) };
            dtpTeslim.ValueChanged += (_, _) => TutariHesapla();

            lblToplamTutar = new Label { Text = "0,00 TL", Location = new Point(530, 62), AutoSize = true, Font = new Font(Font.FontFamily, 10, FontStyle.Bold) };

            Button btnKirala = new Button { Text = "Kiralamayı Onayla", Location = new Point(100, 100), Width = 160, Height = 34 };
            Button btnTeslimAl = new Button { Text = "Seçili Aracı Teslim Al", Location = new Point(280, 100), Width = 180, Height = 34 };
            btnKirala.Click += BtnKirala_Click;
            btnTeslimAl.Click += BtnTeslimAl_Click;

            dgvKiralamalar = new DataGridView
            {
                Location = new Point(20, 148),
                Size = new Size(725, 295),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            Controls.AddRange(new Control[]
            {
                l1, cmbMusteri, l2, cmbArac, l3, dtpAlis, l4, dtpTeslim,
                lblToplamTutar, btnKirala, btnTeslimAl, dgvKiralamalar
            });

            Load += (_, _) =>
            {
                MusaitAraclariYukle();
                MusterileriYukle();
                KiralamalariListele();
                TutariHesapla();
            };
        }

        private void MusaitAraclariYukle()
        {
            using SqlConnection conn = DbHelper.GetConnection();
            string sql = @"SELECT AracID,
                                  Plaka + ' - ' + Marka + ' ' + Model + ' (' + CAST(GunlukUcret AS VARCHAR(20)) + ' TL/gün)' AS GorunenAd,
                                  GunlukUcret
                           FROM Araclar WHERE Durum = N'Müsait'";
            using SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbArac.DisplayMember = "GorunenAd";
            cmbArac.ValueMember = "AracID";
            cmbArac.DataSource = dt;
        }

        private void MusterileriYukle()
        {
            using SqlConnection conn = DbHelper.GetConnection();
            string sql = "SELECT MusteriID, TCKimlikNo + ' - ' + AdSoyad AS MusteriBilgi FROM Musteriler";
            using SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbMusteri.DisplayMember = "MusteriBilgi";
            cmbMusteri.ValueMember = "MusteriID";
            cmbMusteri.DataSource = dt;
        }

        private void TutariHesapla()
        {
            if (cmbArac.SelectedItem is DataRowView row)
            {
                int gun = (dtpTeslim.Value.Date - dtpAlis.Value.Date).Days;
                if (gun < 1) gun = 1;

                decimal gunlukUcret = Convert.ToDecimal(row["GunlukUcret"]);
                decimal toplam = gun * gunlukUcret;
                lblToplamTutar.Text = $"{toplam:N2} TL ({gun} gün)";
            }
            else
            {
                lblToplamTutar.Text = "Müsait araç yok";
            }
        }

        private void BtnKirala_Click(object? sender, EventArgs e)
        {
            if (cmbArac.SelectedValue == null || cmbMusteri.SelectedValue == null)
            {
                MessageBox.Show("Lütfen müşteri ve müsait araç seçin.");
                return;
            }

            if (dtpTeslim.Value.Date < dtpAlis.Value.Date)
            {
                MessageBox.Show("Teslim tarihi alış tarihinden önce olamaz.");
                return;
            }

            int gun = (dtpTeslim.Value.Date - dtpAlis.Value.Date).Days;
            if (gun < 1) gun = 1;

            DataRowView row = (DataRowView)cmbArac.SelectedItem;
            decimal gunlukUcret = Convert.ToDecimal(row["GunlukUcret"]);
            decimal toplamTutar = gun * gunlukUcret;

            using SqlConnection conn = DbHelper.GetConnection();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();

            try
            {
                string insertSql = @"INSERT INTO Kiralamalar
                    (MusteriID, AracID, PersonelID, AlisTarihi, TeslimTarihi, ToplamTutar, TeslimEdildiMi)
                    VALUES (@MusteriID, @AracID, @PersonelID, @AlisTarihi, @TeslimTarihi, @ToplamTutar, 0)";

                using (SqlCommand cmd = new SqlCommand(insertSql, conn, tx))
                {
                    cmd.Parameters.AddWithValue("@MusteriID", Convert.ToInt32(cmbMusteri.SelectedValue));
                    cmd.Parameters.AddWithValue("@AracID", Convert.ToInt32(cmbArac.SelectedValue));
                    cmd.Parameters.AddWithValue("@PersonelID", _aktifPersonelId);
                    cmd.Parameters.AddWithValue("@AlisTarihi", dtpAlis.Value.Date);
                    cmd.Parameters.AddWithValue("@TeslimTarihi", dtpTeslim.Value.Date);
                    cmd.Parameters.AddWithValue("@ToplamTutar", toplamTutar);
                    cmd.ExecuteNonQuery();
                }

                string updateAracSql = "UPDATE Araclar SET Durum = N'Kirada' WHERE AracID = @AracID";
                using (SqlCommand cmdArac = new SqlCommand(updateAracSql, conn, tx))
                {
                    cmdArac.Parameters.AddWithValue("@AracID", Convert.ToInt32(cmbArac.SelectedValue));
                    cmdArac.ExecuteNonQuery();
                }

                tx.Commit();
                MessageBox.Show("Kiralama kaydı oluşturuldu ve araç durumu 'Kirada' yapıldı.");

                MusaitAraclariYukle();
                KiralamalariListele();
                TutariHesapla();
            }
            catch (Exception ex)
            {
                tx.Rollback();
                MessageBox.Show("Kayıt sırasında hata oluştu: " + ex.Message);
            }
        }

        private void BtnTeslimAl_Click(object? sender, EventArgs e)
        {
            if (dgvKiralamalar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen teslim alınacak kiralamayı seçin.");
                return;
            }

            int kiralamaId = Convert.ToInt32(dgvKiralamalar.CurrentRow.Cells["KiralamaID"].Value);

            using SqlConnection conn = DbHelper.GetConnection();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();

            try
            {
                int aracId;
                using (SqlCommand cmdGet = new SqlCommand("SELECT AracID FROM Kiralamalar WHERE KiralamaID = @KiralamaID", conn, tx))
                {
                    cmdGet.Parameters.AddWithValue("@KiralamaID", kiralamaId);
                    object? result = cmdGet.ExecuteScalar();
                    if (result == null)
                    {
                        tx.Rollback();
                        return;
                    }
                    aracId = Convert.ToInt32(result);
                }

                using (SqlCommand cmdKira = new SqlCommand("UPDATE Kiralamalar SET TeslimEdildiMi = 1 WHERE KiralamaID = @KiralamaID", conn, tx))
                {
                    cmdKira.Parameters.AddWithValue("@KiralamaID", kiralamaId);
                    cmdKira.ExecuteNonQuery();
                }

                using (SqlCommand cmdArac = new SqlCommand("UPDATE Araclar SET Durum = N'Müsait' WHERE AracID = @AracID", conn, tx))
                {
                    cmdArac.Parameters.AddWithValue("@AracID", aracId);
                    cmdArac.ExecuteNonQuery();
                }

                tx.Commit();
                MessageBox.Show("Araç teslim alındı ve durumu 'Müsait' yapıldı.");

                MusaitAraclariYukle();
                KiralamalariListele();
                TutariHesapla();
            }
            catch (Exception ex)
            {
                tx.Rollback();
                MessageBox.Show("Teslim alma sırasında hata oluştu: " + ex.Message);
            }
        }

        private void KiralamalariListele()
        {
            using SqlConnection conn = DbHelper.GetConnection();
            string sql = @"SELECT k.KiralamaID, m.AdSoyad AS Musteri, a.Plaka, k.AlisTarihi,
                                  k.TeslimTarihi, k.ToplamTutar, k.TeslimEdildiMi
                           FROM Kiralamalar k
                           INNER JOIN Musteriler m ON k.MusteriID = m.MusteriID
                           INNER JOIN Araclar a ON k.AracID = a.AracID
                           ORDER BY k.KiralamaID DESC";
            using SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvKiralamalar.DataSource = dt;
        }
    }
}