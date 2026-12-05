using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Windows.Forms;

namespace GuzellikMerkeziDb
{
    public partial class FrmBaglanti : Form
    {
        public FrmBaglanti()
        {
            InitializeComponent();
        }

        private void btnBaglantı_Click(object sender, EventArgs e)
        {
            {
               
                string gelenAdres = ConfigurationManager.ConnectionStrings["GuzellikMerkeziBaglantisi"].ConnectionString;

                try
                {
                    using (SqlConnection connection = new SqlConnection(gelenAdres))
                    {
                        connection.Open();
                        MessageBox.Show("Bağlantı Başarılı!");
                    }

                    FrmGiris anaForm = new FrmGiris();
                    anaForm.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata Detayı:\n" + ex.Message);
                }
            }
        }
    }
}