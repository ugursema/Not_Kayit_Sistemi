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


namespace Not_Kayit_Sistemi
{
    public partial class FrmOgretmenDetay : Form
    {
        public FrmOgretmenDetay()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-OD8JBL6\SQLEXPRESS;Initial Catalog=SU_Project;Integrated Security=True");

        private void FrmOgretmenDetay_Load(object sender, EventArgs e)
        {
            // TODO: Bu kod satırı 'sU_ProjectDataSet.Tbl_Ders' tablosuna veri yükler. Bunu gerektiği şekilde taşıyabilir, veya kaldırabilirsiniz.
            this.tbl_DersTableAdapter.Fill(this.sU_ProjectDataSet.Tbl_Ders);

        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("INSERT INTO Tbl_Ders (OgrNumara, OgrAd, OgrSoyad) values (@p1,@p2,@p3)", baglanti);
            komut.Parameters.AddWithValue("@p1", MskNo.Text);
            komut.Parameters.AddWithValue("@p2", TxtAd.Text);
            komut.Parameters.AddWithValue("@p3", TxtSyd.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Kayıt Eklendi");
            this.tbl_DersTableAdapter.Fill(this.sU_ProjectDataSet.Tbl_Ders);

        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            int sayac= 0;
            double ortalama, s1, s2, s3;
            string durum;
            s1 = Convert.ToDouble(TxtS1.Text);
            s2 = Convert.ToDouble(TxtS2.Text);
            s3 = Convert.ToDouble(TxtS3.Text);

            ortalama = (s1 + s2 + s3) / 3;
            LblOrt.Text = ortalama.ToString();

            if(ortalama >=50)
            {
                durum = "True";
            }
            else
            {
                durum = "False";
            }

            //for (int i = 0; i < dataGridView1.Rows.Count; i++)
            //{
            //    if (dataGridView1.Rows[i].Cells[durum].Value ! = null)
            //    {

            //    }
            //}
         

            baglanti.Open();
            SqlCommand komut = new SqlCommand("UPDATE Tbl_Ders set OgrSinav1=@P1, OgrSinav2=@P2, OgrSinav3=@P3, Ortalama=@P4, DURUM=@P5  WHERE OgrNumara=@P6", baglanti);
            komut.Parameters.AddWithValue("@P1", TxtS1.Text);
            komut.Parameters.AddWithValue("@P2", TxtS2.Text);
            komut.Parameters.AddWithValue("@P3", TxtS3.Text);
            komut.Parameters.AddWithValue("@P4", Decimal.Parse ((LblOrt.Text)));
            komut.Parameters.AddWithValue("@P5", durum);
            komut.Parameters.AddWithValue("@P6", MskNo.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Notlar Güncellendi");
            this.tbl_DersTableAdapter.Fill(this.sU_ProjectDataSet.Tbl_Ders);


        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // cift tıklanan değeri göstermea 
            int secilen = dataGridView1.SelectedCells[0].RowIndex;

            MskNo.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();

            TxtAd.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            TxtSyd.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();

            TxtS1.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
            TxtS2.Text = dataGridView1.Rows[secilen].Cells[5].Value.ToString();
            TxtS3.Text = dataGridView1.Rows[secilen].Cells[6].Value.ToString();

        }
    }
}
