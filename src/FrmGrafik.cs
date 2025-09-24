using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Personel_Kayit_Uygulamasi
{
    public partial class FrmGrafik : Form
    {
        public FrmGrafik()
        {
            InitializeComponent();
        }

        SqlConnection conn = new SqlConnection("Data Source=DESKTOP-M3M2D4I\\SQLEXPRESS;Initial Catalog=PersonelVeriTabani;Integrated Security=True;");

        private void FrmGrafik_Load(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("select personel_sehir, count (*) from Tbl_Personel group by personel_sehir", conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                chart1.Series["Şehirler"].Points.AddXY(rdr[0], rdr[1]);
            }
            rdr.Close();

            SqlCommand cmd1 = new SqlCommand("select personel_meslek, avg(personel_maas) from Tbl_Personel group by personel_meslek", conn);
            SqlDataReader rdr1 = cmd1.ExecuteReader();
            while (rdr1.Read())
            {
                chart2.Series["Meslek - Maaş"].Points.AddXY(rdr1[0], rdr1[1]);
            }
            rdr1.Close();

            conn.Close();
        }
    }
}
