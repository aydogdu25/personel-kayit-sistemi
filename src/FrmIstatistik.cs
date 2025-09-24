using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Personel_Kayit_Uygulamasi
{
    public partial class FrmIstatistik : Form
    {
        public FrmIstatistik()
        {
            InitializeComponent();
        }

        SqlConnection conn = new SqlConnection("Data Source=DESKTOP-M3M2D4I\\SQLEXPRESS;Initial Catalog=PersonelVeriTabani;Integrated Security=True;");
        private void Form2_Load(object sender, EventArgs e)
        {
            conn.Open();

            SqlCommand cmd = new SqlCommand("select count (*) from Tbl_Personel", conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                lblToplamPersonel.Text = rdr[0].ToString();
            }
            rdr.Close();

            SqlCommand cmd1 = new SqlCommand("select count (*) from Tbl_Personel where personel_durum=1", conn);
            SqlDataReader rdr1 = cmd1.ExecuteReader();
            while (rdr1.Read())
            {
                lblEvliPersonel.Text = rdr1[0].ToString();
            }
            rdr1.Close();

            SqlCommand cmd2 = new SqlCommand("select count (*) from Tbl_Personel where personel_durum=0", conn);
            SqlDataReader rdr2 = cmd2.ExecuteReader();
            while (rdr2.Read())
            {
                lblBekarPersonel.Text = rdr2[0].ToString();
            }
            rdr2.Close();

            SqlCommand cmd3 = new SqlCommand("select count (distinct(personel_sehir)) from Tbl_Personel", conn);
            SqlDataReader rdr3 = cmd3.ExecuteReader();
            while (rdr3.Read())
            {
                lblSehirSayisi.Text = rdr3[0].ToString(); 
            }
            rdr3.Close();

            SqlCommand cmd4 = new SqlCommand("select sum (personel_maas) from Tbl_Personel", conn);
            SqlDataReader rdr4 = cmd4.ExecuteReader();
            while (rdr4.Read())
            {
                lblToplamMaas.Text = rdr4[0].ToString() + " ₺";
            }
            rdr4.Close();

            SqlCommand cmd5 = new SqlCommand("select avg (personel_maas) from Tbl_Personel", conn);
            SqlDataReader rdr5 = cmd5.ExecuteReader();
            while (rdr5.Read())
            {
                lblOrtMaas.Text = rdr5[0].ToString() + " ₺";
            }
            rdr5.Close();

            conn.Close();
        }
    }
}
