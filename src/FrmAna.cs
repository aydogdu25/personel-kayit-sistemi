using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Personel_Kayit_Uygulamasi
{
    public partial class FrmAna : Form
    {
        public FrmAna()
        {
            InitializeComponent();
        }

        SqlConnection conn = new SqlConnection("Data Source=DESKTOP-M3M2D4I\\SQLEXPRESS;Initial Catalog=PersonelVeriTabani;Integrated Security=True;");

        void temizle()
        {
            txtAd.Text = "";
            txtSoyad.Text = "";
            cmbSehir.Text = "";
            txtMaas.Text = "";
            rdBekar.Checked = false;
            rdEvli.Checked  = false;
            txtMeslek.Text = "";
            txtAd.Focus();
        }


        private void btnListele_Click(object sender, EventArgs e)
        {
            this.tbl_PersonelTableAdapter.Fill(this.personelVeriTabaniDataSet.Tbl_Personel);
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            bool durum = false;

            if (rdEvli.Checked) 
                durum = true;

            conn.Open();
            SqlCommand cmd = new SqlCommand("insert into Tbl_Personel (personel_ad, personel_soyad, personel_sehir, personel_maas, personel_durum, personel_meslek) values (@p1, @p2, @p3, @p4, @p5, @p6)", conn);
            cmd.Parameters.AddWithValue("@p1", txtAd.Text);
            cmd.Parameters.AddWithValue("@p2", txtSoyad.Text);
            cmd.Parameters.AddWithValue("@p3", cmbSehir.Text);
            cmd.Parameters.AddWithValue("@p4", txtMaas.Text);
            cmd.Parameters.AddWithValue("@p5", durum);
            cmd.Parameters.AddWithValue("@p6", txtMeslek.Text);
            cmd.ExecuteNonQuery();
            conn.Close();
            MessageBox.Show("Personel ekleme başarılı", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            temizle();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            txtAd.Text = row.Cells[1].Value?.ToString();
            txtSoyad.Text = row.Cells[2].Value?.ToString();
            cmbSehir.Text = row.Cells[3].Value?.ToString();
            txtMaas.Text = row.Cells[4].Value?.ToString();
            txtMeslek.Text = row.Cells[6].Value?.ToString();

            bool durum = Convert.ToBoolean(row.Cells[5].Value);
            rdEvli.Checked = durum;
            rdBekar.Checked = !durum;
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            DialogResult result = MessageBox.Show("Kaydı silmek istediğinizden emin misiniz?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("delete from Tbl_Personel where personel_id=@p1", conn);
                cmd.Parameters.AddWithValue("@p1", id);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Kayıt başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.tbl_PersonelTableAdapter.Fill(this.personelVeriTabaniDataSet.Tbl_Personel);
            }
        }

        private void btnGüncelle_Click(object sender, EventArgs e)
        {
            bool durum = false;
            if (rdEvli.Checked)
                durum = true;

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            DialogResult result = MessageBox.Show("Güncellemek istediğinizden emin misiniz", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("update Tbl_Personel set personel_ad=@p1, personel_soyad=@p2, personel_sehir=@p3, personel_maas=@p4, personel_durum=@p5, personel_meslek=@p6 where personel_id=@p7", conn);
                cmd.Parameters.AddWithValue("@p1", txtAd.Text);
                cmd.Parameters.AddWithValue("@p2", txtSoyad.Text);
                cmd.Parameters.AddWithValue("@p3", cmbSehir.Text);
                cmd.Parameters.AddWithValue("@p4", txtMaas.Text);
                cmd.Parameters.AddWithValue("@p5", durum);
                cmd.Parameters.AddWithValue("@p6", txtMeslek.Text);
                cmd.Parameters.AddWithValue("@p7", id);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Kayıt başarıyla güncellendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.tbl_PersonelTableAdapter.Fill(this.personelVeriTabaniDataSet.Tbl_Personel);
            }
        }

        private void btnistatistik_Click(object sender, EventArgs e)
        {
            FrmIstatistik form2 = new FrmIstatistik();
            form2.Show();
        }

        private void btnGrafikler_Click(object sender, EventArgs e)
        {
            FrmGrafik frmGrafik = new FrmGrafik();
            frmGrafik.Show();
        }
        
    }
}
