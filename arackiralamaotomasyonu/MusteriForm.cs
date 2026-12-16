using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace AracKiralamaOtomasyonu
{
    public class MusteriForm : Form
    {
        private readonly TextBox txtTC;
        private readonly TextBox txtAdSoyad;
        private readonly TextBox txtTelefon;
        private readonly TextBox txtEhliyet;
        private readonly TextBox txtEmail;
        private readonly DataGridView dgvMusteriler;

        public MusteriForm()
        {
            Text = "Müşteri Yönetimi";
            Size = new Size(760, 460);
            StartPosition = FormStartPosition.CenterScreen;

            Label l1 = new Label { Text = "TC No:", Location = new Point(20, 22), AutoSize = true };
            txtTC = new TextBox { Location = new Point(100, 18), Width = 140, MaxLength = 11 };

            Label l2 = new Label { Text = "Ad Soyad:", Location = new Point(260, 22), AutoSize = true };
            txtAdSoyad = new TextBox { Location = new Point(340, 18), Width = 160 };

            Label l3 = new Label { Text = "Telefon:", Location = new Point(520, 22), AutoSize = true };
            txtTelefon = new TextBox { Location = new Point(580, 18), Width = 140 };

            Label l4 = new Label { Text = "Ehliyet No:", Location = new Point(20, 62), AutoSize = true };
            txtEhliyet = new TextBox { Location = new Point(100, 58), Width = 140 };

            Label l5 = new Label { Text = "E-posta:", Location = new Point(260, 62), AutoSize = true };
            txtEmail = new TextBox { Location = new Point(340, 58), Width = 160 };

            Button btnKaydet = new Button { Text = "Müşteri Kaydet", Location = new Point(520, 56), Width = 200, Height = 30 };
            btnKaydet.Click += BtnKaydet_Click;

            dgvMusteriler = new DataGridView
            {
                Location = new Point(20, 110),
                Size = new Size(700, 290),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            Controls.AddRange(new Control[]
            {
                l1, txtTC, l2, txtAdSoyad, l3, txtTelefon,
                l4, txtEhliyet, l5, txtEmail, btnKaydet, dgvMusteriler
            });

            Load += (_, _) => MusterileriListele();
        }

        private void MusterileriListele()
        {
            using SqlConnection conn = DbHelper.GetConnection();
            string sql = "SELECT MusteriID, TCKimlikNo, AdSoyad, Telefon, EhliyetNo, Email FROM Musteriler ORDER BY MusteriID DESC";
            using SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvMusteriler.DataSource = dt;
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            string tc = txtTC.Text.Trim();
            string adSoyad = txtAdSoyad.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            string ehliyet = txtEhliyet.Text.Trim();
            string? email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim();

            if (tc.Length != 11 || string.IsNullOrEmpty(adSoyad) || string.IsNullOrEmpty(telefon) || string.IsNullOrEmpty(ehliyet))
            {
                MessageBox.Show("11 haneli TC Kimlik No, Ad Soyad, Telefon ve Ehliyet No alanlarını kontrol edin.");
                return;
            }

            using SqlConnection conn = DbHelper.GetConnection();
            string sql = @"INSERT INTO Musteriler (TCKimlikNo, AdSoyad, Telefon, EhliyetNo, Email)
                         VALUES (@TC, @AdSoyad, @Telefon, @Ehliyet, @Email)";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@TC", tc);
            cmd.Parameters.AddWithValue("@AdSoyad", adSoyad);
            cmd.Parameters.AddWithValue("@Telefon", telefon);
            cmd.Parameters.AddWithValue("@Ehliyet", ehliyet);
            cmd.Parameters.AddWithValue("@Email", (object?)email ?? DBNull.Value);

            conn.Open();
            cmd.ExecuteNonQuery();

            MessageBox.Show("Müşteri kaydedildi.");
            txtTC.Clear();
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtEhliyet.Clear();
            txtEmail.Clear();
            MusterileriListele();
        }
    }
}