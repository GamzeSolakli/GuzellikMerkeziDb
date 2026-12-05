using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;

namespace GuzellikMerkeziDb
{
    public partial class FrmIslemler : Form
    {
        
        private string connectionString;

        int secilenID = 0;

        public FrmIslemler()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["GuzellikMerkeziBaglantisi"].ConnectionString;
        }

        private void FrmIslemler_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; 
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect; 


        }

 
        private void Listele()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string sorgu = "SELECT * FROM Tbl_Islemler";

                    using (SqlCommand cmd = new SqlCommand(sorgu, connection))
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
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme Hatası: " + ex.Message);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("EXEC IslemEkle @p1, @p2", connection))
                    {
                        cmd.Parameters.AddWithValue("@p1", txtAd.Text);

                        decimal fiyat = 0;
                        decimal.TryParse(txtFiyat.Text, out fiyat);
                        cmd.Parameters.AddWithValue("@p2", fiyat);

                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Hizmet Eklendi.");

                        txtAd.Clear(); txtFiyat.Clear();
                        Listele();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenID == 0)
            {
                MessageBox.Show("Lütfen tablodan güncellenecek hizmeti seçin.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("EXEC IslemGuncelle @p1, @p2, @p3", connection))
                    {
                        cmd.Parameters.AddWithValue("@p1", secilenID);
                        cmd.Parameters.AddWithValue("@p2", txtAd.Text);

                        decimal fiyat = 0;
                        decimal.TryParse(txtFiyat.Text, out fiyat);
                        cmd.Parameters.AddWithValue("@p3", fiyat);

                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Hizmet Güncellendi.");

                        Listele();
                        secilenID = 0;
                        txtAd.Clear(); txtFiyat.Clear();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenID == 0)
            {
                MessageBox.Show("Lütfen silinecek hizmeti seçin.");
                return;
            }

            if (MessageBox.Show("Silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("EXEC IslemSil @p1", connection))
                        {
                            cmd.Parameters.AddWithValue("@p1", secilenID);
                            connection.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Silindi.");

                            Listele();
                            secilenID = 0;
                            txtAd.Clear(); txtFiyat.Clear();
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
            MessageBox.Show("Güncellemeye Başlayabilirsin.");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;

            try
            {
                DataGridViewRow satir = dataGridView1.Rows[e.RowIndex];

                secilenID = Convert.ToInt32(satir.Cells[0].Value);
                txtAd.Text = satir.Cells[1].Value.ToString();
                if (satir.Cells.Count > 2)
                {
                    txtFiyat.Text = satir.Cells[2].Value.ToString();
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Seçim hatası: " + hata.Message);
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }
    }
}
