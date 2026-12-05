    using System;
    using System.Data;
    using System.Data.SqlClient;
    using System.Windows.Forms;
    using System.Configuration;

    namespace GuzellikMerkeziDb
    {
        public partial class Form1 : Form
        {
            private string connectionString;
            int secilenMusteriID = 0;
            public Form1()
            {
                InitializeComponent();
                connectionString = ConfigurationManager.ConnectionStrings["GuzellikMerkeziBaglantisi"].ConnectionString;
            }
            private void Form1_Load(object sender, EventArgs e)
            {
                KategorileriYukle();
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; 
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect; 
            }
            private void KategorileriYukle()
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        SqlDataAdapter daIslem = new SqlDataAdapter("SELECT * FROM Tbl_Islemler", connection);
                        DataTable dtIslem = new DataTable();
                        daIslem.Fill(dtIslem);

                        cmbIslem.DisplayMember = "IslemAd";
                        cmbIslem.ValueMember = "IslemID";
                        cmbIslem.DataSource = dtIslem;
                        cmbIslem.SelectedIndex = -1;

                        SqlDataAdapter daPersonel = new SqlDataAdapter("SELECT * FROM Tbl_Personeller", connection);
                        DataTable dtPersonel = new DataTable();
                        daPersonel.Fill(dtPersonel);

                        cmbPersonel.DisplayMember = "PersonelAdSoyad";
                        cmbPersonel.ValueMember = "PersonelID";
                        cmbPersonel.DataSource = dtPersonel;
                        cmbPersonel.SelectedIndex = -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veriler yüklenirken hata oluştu: " + ex.Message);
                }
            }
            private void Listele()
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("EXEC MusteriListesi", connection))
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
                    MessageBox.Show("Listeleme hatası: " + ex.Message);
                }
            }
            private void cmbIslem_SelectedIndexChanged(object sender, EventArgs e)
            {
                if (cmbIslem.SelectedIndex == -1 || cmbIslem.SelectedValue == null) return;

                int islemID;
                bool sayiMi = int.TryParse(cmbIslem.SelectedValue.ToString(), out islemID);
                if (!sayiMi) return;

                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("SELECT Fiyat FROM Tbl_Islemler WHERE IslemID=@p1", connection))
                        {
                            cmd.Parameters.AddWithValue("@p1", islemID);
                            connection.Open();
                            SqlDataReader dr = cmd.ExecuteReader();
                            if (dr.Read())
                            {
                                txtUcret.Text = dr["Fiyat"] != DBNull.Value ? dr["Fiyat"].ToString() : "0";
                            }
                            dr.Close();
                        }
                    }
                }
                catch { }
            }

            private void btnListele_Click(object sender, EventArgs e)
            {
                Listele();
            }

            private void btnKaydet_Click(object sender, EventArgs e)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("EXEC MusteriEkle @p1, @p2, @p3, @p4, @p5, @p6, @p7", connection))
                        {
                            cmd.Parameters.AddWithValue("@p1", txtAd.Text);
                            cmd.Parameters.AddWithValue("@p2", txtSoyad.Text);
                            cmd.Parameters.AddWithValue("@p3", mskTelefon.Text);
                            cmd.Parameters.AddWithValue("@p4", cmbIslem.SelectedValue);
                            cmd.Parameters.AddWithValue("@p5", cmbPersonel.SelectedValue);
                            cmd.Parameters.AddWithValue("@p6", decimal.Parse(txtUcret.Text));

                            cmd.Parameters.AddWithValue("@p7", dtpTarih.Value);

                            connection.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Müşteri Başarıyla Kaydedildi!");
                            Listele();
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            }
            private void btnGuncellemeBaslat_Click(object sender, EventArgs e)
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen güncellemek için listeden bir kayıt seçiniz.");
                    return;
                }

                try
                {
                    DataGridViewRow satir = dataGridView1.SelectedRows[0];

                    secilenMusteriID = Convert.ToInt32(satir.Cells[0].Value);


                    txtAd.Text = satir.Cells[1].Value.ToString();
                    txtSoyad.Text = satir.Cells[2].Value.ToString();
                    mskTelefon.Text = satir.Cells[3].Value.ToString();

                    cmbIslem.Text = satir.Cells[4].Value.ToString();    

                    txtUcret.Text = satir.Cells[5].Value.ToString();    

                    cmbPersonel.Text = satir.Cells[6].Value.ToString(); 

                    if (satir.Cells[7].Value != DBNull.Value)
                    {
                        dtpTarih.Value = Convert.ToDateTime(satir.Cells[7].Value);
                    }

                    MessageBox.Show("Bilgiler getirildi.");
                }
                catch (Exception hata)
                {
                    MessageBox.Show("Veri getirilirken hata: " + hata.Message);
                }
            }

            private void btnGuncelle_Click(object sender, EventArgs e)
            {
                if (dataGridView1.SelectedRows.Count == 0) { MessageBox.Show("Seçim yapınız."); return; }

                int selected_ID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);

                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("EXEC MusteriGuncelle @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8", connection))
                        {
                            cmd.Parameters.AddWithValue("@p1", selected_ID);
                            cmd.Parameters.AddWithValue("@p2", txtAd.Text);
                            cmd.Parameters.AddWithValue("@p3", txtSoyad.Text);
                            cmd.Parameters.AddWithValue("@p4", mskTelefon.Text);
                            cmd.Parameters.AddWithValue("@p5", cmbIslem.SelectedValue);
                            cmd.Parameters.AddWithValue("@p6", cmbPersonel.SelectedValue);
                            cmd.Parameters.AddWithValue("@p7", decimal.Parse(txtUcret.Text));

                            cmd.Parameters.AddWithValue("@p8", dtpTarih.Value);

                            connection.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Güncelleme Başarılı.");
                            Listele();
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            }
            private void btnSil_Click(object sender, EventArgs e)
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    int selectedRowID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);

                    DialogResult result = MessageBox.Show("Bu kaydı silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            using (SqlConnection connection = new SqlConnection(connectionString))
                            {
                                using (SqlCommand cmd = new SqlCommand("EXEC MusteriSil @p1", connection))
                                {
                                    cmd.Parameters.AddWithValue("@p1", selectedRowID);
                                    connection.Open();
                                    cmd.ExecuteNonQuery();
                                    MessageBox.Show("Kayıt Silindi.");
                                    Listele();
                                }
                            }
                        }
                        catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
                    }
                }
                else
                {
                    MessageBox.Show("Silinecek kaydı seçiniz.");
                }
            }


            private void btnGeriDon_Click(object sender, EventArgs e)
            {
                FrmAnasayfa fr = new FrmAnasayfa();
                this.Hide();
                fr.ShowDialog();

            }

            private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex == -1) return;

                try
                {
                    DataGridViewRow satir = dataGridView1.Rows[e.RowIndex];

                    secilenMusteriID = Convert.ToInt32(satir.Cells[0].Value);

                    txtAd.Text = satir.Cells[1].Value.ToString();
                    txtSoyad.Text = satir.Cells[2].Value.ToString();
                    mskTelefon.Text = satir.Cells[3].Value.ToString();
                    cmbIslem.Text = satir.Cells[4].Value.ToString();
                    txtUcret.Text = satir.Cells[5].Value.ToString();
                    cmbPersonel.Text = satir.Cells[6].Value.ToString();

                    if (satir.Cells[7].Value != DBNull.Value)
                    {
                        dtpTarih.Value = Convert.ToDateTime(satir.Cells[7].Value);
                    }
                    else
                    {
                        dtpTarih.Value = DateTime.Now;
                    }
                }
                catch (Exception hata)
                {
                    MessageBox.Show("Seçim hatası: " + hata.Message);
                }
            }
        }
    }