using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;

namespace GuzellikMerkeziDb
{
    public partial class FrmPersonel : Form
    {
        private string connectionString;

        int secilenPersonelID = 0;

        public FrmPersonel()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["GuzellikMerkeziBaglantisi"].ConnectionString;
        }

        private void FrmPersonel_Load(object sender, EventArgs e)
        {            

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; 
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect; 

            txtSifre.PasswordChar = '*';
        }

        private void Listele()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("EXEC PersonelListesi", connection))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();

                        connection.Open();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;

                        if (dataGridView1.Columns.Count > 0)
                        {
                            dataGridView1.Columns[0].Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void btnListele_Click(object sender, EventArgs e) { Listele(); }
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("EXEC PersonelEkle @p1, @p2", connection))
                    {
                        cmd.Parameters.AddWithValue("@p1", txtAd.Text);
                        cmd.Parameters.AddWithValue("@p2", txtSifre.Text); 

                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Personel ve Şifresi Eklendi.");

                        txtAd.Clear();
                        txtSifre.Clear();
                        Listele();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenPersonelID == 0) { MessageBox.Show("Lütfen tablodan güncellenecek personeli seçin."); return; }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("EXEC PersonelGuncelle @p1, @p2, @p3", connection))
                    {
                        cmd.Parameters.AddWithValue("@p1", secilenPersonelID);
                        cmd.Parameters.AddWithValue("@p2", txtAd.Text);
                        cmd.Parameters.AddWithValue("@p3", txtSifre.Text);

                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Personel Bilgileri Güncellendi.");

                        Listele();
                        secilenPersonelID = 0;
                        txtAd.Clear();
                        txtSifre.Clear();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenPersonelID == 0) { MessageBox.Show("Lütfen silinecek personeli seçin."); return; }

            if (MessageBox.Show("Bu personel silinsin mi?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("EXEC PersonelSil @p1", connection))
                        {
                            cmd.Parameters.AddWithValue("@p1", secilenPersonelID);
                            connection.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Silindi.");

                            Listele();
                            secilenPersonelID = 0;
                            txtAd.Clear();
                            txtSifre.Clear();
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            }
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            FrmAnasayfa fr = new FrmAnasayfa();
            this.Hide();
            fr.ShowDialog();
            this.Close();
        }

        private void btnGuncellemeBaslat_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Güncellemeye Başlayın.");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;

            try
            {
                DataGridViewRow satir = dataGridView1.Rows[e.RowIndex];

                secilenPersonelID = Convert.ToInt32(satir.Cells[0].Value);
                txtAd.Text = satir.Cells[1].Value.ToString();
                if (satir.Cells.Count > 2 && satir.Cells[2].Value != null)
                {
                    txtSifre.Text = satir.Cells[2].Value.ToString();
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Seçim hatası: " + hata.Message);
            }
        }
    }
}