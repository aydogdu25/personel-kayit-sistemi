using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Personel_Kayit_Uygulamasi
{
    public partial class FrmGiris : Form
    {
        public FrmGiris()
        {
            InitializeComponent();
        }

        SqlConnection conn = new SqlConnection("Data Source=DESKTOP-M3M2D4I\\SQLEXPRESS;Initial Catalog=PersonelVeriTabani;Integrated Security=True;");

        private void button1_Click(object sender, EventArgs e)
        {
            conn.Open();

            SqlCommand cmd = new SqlCommand("select * from Tbl_Users where user_nickname=@p1 and user_password=@p2", conn);
            cmd.Parameters.AddWithValue("@p1", txtKullanici.Text.ToString());  
            cmd.Parameters.AddWithValue("@p2", txtSifre.Text.ToString());
            SqlDataReader rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
               this.DialogResult = DialogResult.OK;
               this.Close();    
                
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtKullanici.Text = "";
                txtSifre.Text = "";
            }
            rdr.Close();
            conn.Close();
        }

        
    }
}
