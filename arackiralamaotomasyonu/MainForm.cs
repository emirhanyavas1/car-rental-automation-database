using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace AracKiralamaOtomasyonu
{
    public class MainForm : Form
    {
        private readonly int _personelId;
        private readonly string _personelAdSoyad;
        private readonly string _rol;

        private readonly Label lblHosgeldin;
        private readonly Label lblToplamArac;
        private readonly Label lblMusaitArac;
        private readonly Label lblKiradaArac;

        public MainForm(int personelId, string personelAdSoyad, string rol)
        {
            _personelId = personelId;
            _personelAdSoyad = personelAdSoyad;
            _rol = rol;

            Text = "Ana Menü - Araç Kiralama Otomasyonu";
            Size = new Size(520, 320);
            StartPosition = FormStartPosition.CenterScreen;

            lblHosgeldin = new Label { Location = new Point(25, 20), AutoSize = true, Font = new Font(Font.FontFamily, 11, FontStyle.Bold) };
            lblToplamArac = new Label { Location = new Point(25, 65), AutoSize = true };
            lblMusaitArac = new Label { Location = new Point(195, 65), AutoSize = true };
            lblKiradaArac = new Label { Location = new Point(360, 65), AutoSize = true };

            Button btnAraclar = new Button { Text = "Araç Yönetimi", Location = new Point(25, 120), Width = 140, Height = 50 };
            Button btnMusteriler = new Button { Text = "Müşteri Yönetimi", Location = new Point(185, 120), Width = 140, Height = 50 };
            Button btnKiralamalar = new Button { Text = "Kiralama / Teslim", Location = new Point(345, 120), Width = 140, Height = 50 };

            btnAraclar.Click += (_, _) => { using AracForm f = new AracForm(); f.ShowDialog(); OzetIstatistikleriYukle(); };
            btnMusteriler.Click += (_, _) => { using MusteriForm f = new MusteriForm(); f.ShowDialog(); };
            btnKiralamalar.Click += (_, _) => { using KiralamaForm f = new KiralamaForm(_personelId); f.ShowDialog(); OzetIstatistikleriYukle(); };

            Controls.AddRange(new Control[]
            {
                lblHosgeldin, lblToplamArac, lblMusaitArac, lblKiradaArac,
                btnAraclar, btnMusteriler, btnKiralamalar
            });

            Load += (_, _) =>
            {
                lblHosgeldin.Text = $"Hoş geldiniz: {_personelAdSoyad} ({_rol})";
                OzetIstatistikleriYukle();
            };
        }

        private void OzetIstatistikleriYukle()
        {
            using SqlConnection conn = DbHelper.GetConnection();
            conn.Open();

            using SqlCommand cmdToplam = new SqlCommand("SELECT COUNT(*) FROM Araclar", conn);
            lblToplamArac.Text = "Toplam Araç: " + cmdToplam.ExecuteScalar();

            using SqlCommand cmdMusait = new SqlCommand("SELECT COUNT(*) FROM Araclar WHERE Durum = N'Müsait'", conn);
            lblMusaitArac.Text = "Müsait Araç: " + cmdMusait.ExecuteScalar();

            using SqlCommand cmdKirada = new SqlCommand("SELECT COUNT(*) FROM Araclar WHERE Durum = N'Kirada'", conn);
            lblKiradaArac.Text = "Kiradaki Araç: " + cmdKirada.ExecuteScalar();
        }
    }
}