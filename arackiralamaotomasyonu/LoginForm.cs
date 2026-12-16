using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace AracKiralamaOtomasyonu
{
    public class LoginForm : Form
    {
        private readonly TextBox txtKullaniciAdi;
        private readonly TextBox txtSifre;
        private readonly Button btnGiris;

        public LoginForm()
        {
            Text = "Personel Girişi - Araç Kiralama";
            Size = new Size(360, 230);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            Label lblUser = new Label { Text = "Kullanıcı Adı:", Location = new Point(30, 30), AutoSize = true };
            txtKullaniciAdi = new TextBox { Location = new Point(130, 27), Width = 180, Text = "admin" };

            Label lblPass = new Label { Text = "Şifre:", Location = new Point(30, 70), AutoSize = true };
            txtSifre = new TextBox { Location = new Point(130, 67), Width = 180, UseSystemPasswordChar = true, Text = "1234" };

            btnGiris = new Button { Text = "Giriş Yap", Location = new Point(130, 115), Width = 180, Height = 36 };
            btnGiris.Click += BtnGiris_Click;

            Controls.AddRange(new Control[] { lblUser, txtKullaniciAdi, lblPass, txtSifre, btnGiris });
        }

        private void BtnGiris_Click(object? sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre girin.");
                return;
            }

            try
            {
                using SqlConnection conn = DbHelper.GetConnection();
                string sql = @"SELECT PersonelID, AdSoyad, Rol
                             FROM Personeller
                             WHERE KullaniciAdi = @KullaniciAdi AND Sifre = @Sifre";

                using SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
                cmd.Parameters.AddWithValue("@Sifre", sifre);

                conn.Open();
                using SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    int personelId = reader.GetInt32(0);
                    string adSoyad = reader.GetString(1);
                    string rol = reader.GetString(2);

                    Hide();
                    using MainForm anaMenu = new MainForm(personelId, adSoyad, rol);
                    anaMenu.ShowDialog();
                    Close();
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantı hatası: " + ex.Message);
            }
        }
    }
}