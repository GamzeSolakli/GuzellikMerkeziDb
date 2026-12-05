using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;

namespace GuzellikMerkeziDb
{
    public partial class FrmGiris : Form
    {
        public FrmGiris()
        {
            InitializeComponent();
            
        }

        SqlConnection baglanti = new SqlConnection(ConfigurationManager.ConnectionStrings["GuzellikMerkeziBaglantisi"].ConnectionString);

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["GuzellikMerkeziBaglantisi"].ConnectionString;

            try
            {
                using (SqlConnection baglan = new SqlConnection(connectionString))
                {
                    baglan.Open();
                    string sorgu = "SELECT * FROM Tbl_Personeller WHERE PersonelAdSoyad=@p1 AND Sifre=@p2";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglan))
                    {
                        komut.Parameters.AddWithValue("@p1", txtKullanici.Text.Trim());
                        komut.Parameters.AddWithValue("@p2", txtSifre.Text.Trim());

                        SqlDataReader dr = komut.ExecuteReader();

                        if (dr.Read())
                        {
                            
                            try
                            {
                                
                                FrmAnasayfa anaSayfa = new FrmAnasayfa();
                                anaSayfa.Show();

                                this.Hide(); 
                            }
                            catch (Exception acilisHatasi)
                            {
                                MessageBox.Show("Giriş Başarılı ama Ana Sayfa (Form1) açılırken hata oluştu:\n\n" + acilisHatasi.Message, "Kritik Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Hatalı Kullanıcı Adı veya Şifre!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Veritabanı Bağlantı Hatası: \n" + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}