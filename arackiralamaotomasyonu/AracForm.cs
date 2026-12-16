using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace AracKiralamaOtomasyonu
{
    public class AracForm : Form
    {
        private int _seciliAracId = 0;

        private readonly TextBox txtPlaka;
        private readonly TextBox txtMarka;
        private readonly TextBox txtModel;
        private readonly NumericUpDown numYil;
        private readonly TextBox txtGunlukUcret;
        private readonly ComboBox cmbDurum;
        private readonly DataGridView dgvAraclar;

        public AracForm()
        {
            Text = "Araç Yönetimi";
            Size = new Size(760, 480);
            StartPosition = FormStartPosition.CenterScreen;

            Label l1 = new Label { Text = "Plaka:", Location = new Point(20, 22), AutoSize = true };
            txtPlaka = new TextBox { Location = new Point(110, 18), Width = 140 };

            Label l2 = new Label { Text = "Marka:", Location = new Point(270, 22), AutoSize = true };
            txtMarka = new TextBox { Location = new Point(340, 18), Width = 140 };

            Label l3 = new Label { Text = "Model:", Location = new Point(500, 22), AutoSize = true };
            txtModel = new TextBox { Location = new Point(560, 18), Width = 150 };

            Label l4 = new Label { Text = "Yıl:", Location = new Point(20, 62), AutoSize = true };
            numYil = new NumericUpDown { Location = new Point(110, 58), Width = 140, Minimum = 1990, Maximum = DateTime.Now.Year + 1, Value = DateTime.Now.Year };

            Label l5 = new Label { Text = "Günlük Ücret:", Location = new Point(270, 62), AutoSize = true };
            txtGunlukUcret = new TextBox { Location = new Point(360, 58), Width = 120 };

            Label l6 = new Label { Text = "Durum:", Location = new Point(500, 62), AutoSize = true };
            cmbDurum = new ComboBox { Location = new Point(560, 58), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDurum.Items.AddRange(new object[] { "Müsait", "Kirada", "Bakımda" });
            cmbDurum.SelectedIndex = 0;

            Button btnEkle = new Button { Text = "Araç Ekle", Location = new Point(110, 100), Width = 120, Height = 32 };
            Button btnGuncelle = new Button { Text = "Güncelle", Location = new Point(245, 100), Width = 120, Height = 32 };
            btnEkle.Click += BtnEkle_Click;
            btnGuncelle.Click += BtnGuncelle_Click;

            dgvAraclar = new DataGridView
            {
                Location = new Point(20, 145),
                Size = new Size(700, 275),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvAraclar.CellClick += DgvAraclar_CellClick;

            Controls.AddRange(new Control[]
            {
                l1, txtPlaka, l2, txtMarka, l3, txtModel,
                l4, numYil, l5, txtGunlukUcret, l6, cmbDurum,
                btnEkle, btnGuncelle, dgvAraclar
            });

            Load += (_, _) => AraclariListele();
        }

        private void AraclariListele()
        {
            using SqlConnection conn = DbHelper.GetConnection();
            string sql = "SELECT AracID, Plaka, Marka, Model, Yil, GunlukUcret, Durum FROM Araclar ORDER BY AracID DESC";
            using SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvAraclar.DataSource = dt;
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlaka.Text) ||
                string.IsNullOrWhiteSpace(txtMarka.Text) ||
                string.IsNullOrWhiteSpace(txtModel.Text))
            {
                MessageBox.Show("Plaka, marka ve model alanları zorunludur.");
                return;
            }

            if (!decimal.TryParse(txtGunlukUcret.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal ucret) || ucret <= 0)
            {
                MessageBox.Show("Geçerli bir günlük ücret girin.");
                return;
            }

            using SqlConnection conn = DbHelper.GetConnection();
            string sql = @"INSERT INTO Araclar (Plaka, Marka, Model, Yil, GunlukUcret, Durum)
                         VALUES (@Plaka, @Marka, @Model, @Yil, @GunlukUcret, @Durum)";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Plaka", txtPlaka.Text.Trim().ToUpper());
            cmd.Parameters.AddWithValue("@Marka", txtMarka.Text.Trim());
            cmd.Parameters.AddWithValue("@Model", txtModel.Text.Trim());
            cmd.Parameters.AddWithValue("@Yil", (int)numYil.Value);
            cmd.Parameters.AddWithValue("@GunlukUcret", ucret);
            cmd.Parameters.AddWithValue("@Durum", cmbDurum.Text);

            conn.Open();
            cmd.ExecuteNonQuery();

            MessageBox.Show("Araç eklendi.");
            AlanlariTemizle();
            AraclariListele();
        }

        private void BtnGuncelle_Click(object? sender, EventArgs e)
        {
            if (_seciliAracId == 0)
            {
                MessageBox.Show("Güncellemek için tablodan bir araç seçin.");
                return;
            }

            if (!decimal.TryParse(txtGunlukUcret.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal ucret) || ucret <= 0)
            {
                MessageBox.Show("Geçerli bir günlük ücret girin.");
                return;
            }

            using SqlConnection conn = DbHelper.GetConnection();
            string sql = @"UPDATE Araclar
                         SET Plaka = @Plaka, Marka = @Marka, Model = @Model,
                             Yil = @Yil, GunlukUcret = @GunlukUcret, Durum = @Durum
                         WHERE AracID = @AracID";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@AracID", _seciliAracId);
            cmd.Parameters.AddWithValue("@Plaka", txtPlaka.Text.Trim().ToUpper());
            cmd.Parameters.AddWithValue("@Marka", txtMarka.Text.Trim());
            cmd.Parameters.AddWithValue("@Model", txtModel.Text.Trim());
            cmd.Parameters.AddWithValue("@Yil", (int)numYil.Value);
            cmd.Parameters.AddWithValue("@GunlukUcret", ucret);
            cmd.Parameters.AddWithValue("@Durum", cmbDurum.Text);

            conn.Open();
            cmd.ExecuteNonQuery();

            MessageBox.Show("Araç güncellendi.");
            AlanlariTemizle();
            AraclariListele();
        }

        private void DgvAraclar_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAraclar.Rows[e.RowIndex];
                _seciliAracId = Convert.ToInt32(row.Cells["AracID"].Value);
                txtPlaka.Text = row.Cells["Plaka"].Value?.ToString() ?? "";
                txtMarka.Text = row.Cells["Marka"].Value?.ToString() ?? "";
                txtModel.Text = row.Cells["Model"].Value?.ToString() ?? "";
                numYil.Value = Convert.ToInt32(row.Cells["Yil"].Value);
                txtGunlukUcret.Text = row.Cells["GunlukUcret"].Value?.ToString() ?? "";
                cmbDurum.Text = row.Cells["Durum"].Value?.ToString() ?? "Müsait";
            }
        }

        private void AlanlariTemizle()
        {
            _seciliAracId = 0;
            txtPlaka.Clear();
            txtMarka.Clear();
            txtModel.Clear();
            txtGunlukUcret.Clear();
            cmbDurum.SelectedIndex = 0;
        }
    }
}