using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace GuzellikMerkeziDb
{
    public partial class FrmAnasayfa : Form
    {
        private string connectionString;
        public FrmAnasayfa()
        {
            InitializeComponent();

            connectionString = ConfigurationManager.ConnectionStrings["GuzellikMerkeziBaglantisi"].ConnectionString;
        }

        private void btnMusteriler_Click(object sender, EventArgs e)
        {

            Form1 fr = new Form1();
            fr.ShowDialog();
        }

        private void btnHizmet_Click(object sender, EventArgs e)
        {
            FrmIslemler fr = new FrmIslemler();
            fr.ShowDialog();
        }

        private void btnPersonel_Click(object sender, EventArgs e)
        {
            FrmPersonel fr = new FrmPersonel();
            fr.ShowDialog();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FrmAnasayfa_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
