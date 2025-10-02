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

namespace Eczane_otomasyon
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }
        SqlConnection baglantı = new SqlConnection("Data Source=DESKTOP-MJVNDAG;Initial Catalog=Eczane_1;Integrated Security=True;");
        private void button1_Click(object sender, EventArgs e)
        {
            if (ilaç_txt.Text == "" || doz_txt.Text == "" || adet_txt.Text == "")       //DOLDURULMASI GEREKEN ALANLAR
            {
                MessageBox.Show("Lütfen tüm alanları doldurun");
                

            }
            else
            {
                baglantı.Open();

                SqlCommand ekle = new SqlCommand("up_ilacekleguncelle", baglantı);
                ekle.CommandType = CommandType.StoredProcedure;

                ekle.Parameters.AddWithValue("@Ilaç", ilaç_txt.Text);               // İLK SP BURADA KULLANILDI İLAÇ EKLERKEN EĞER DOZ VE İSİM BİRBİRİNİ TUTUOYRSA UPDATE YAPILIR TERSİ DURUMDA YENİ BİLGİ EKLENDİR.
                ekle.Parameters.AddWithValue("@Doz", doz_txt.Text);
                ekle.Parameters.AddWithValue("@Adet", adet_txt.Text);
                ekle.Parameters.AddWithValue("@Fiyat",fiyat_txt.Text);

                ekle.ExecuteNonQuery();
                baglantı.Close();
                MessageBox.Show("Ekleme başarılı");

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            baglantı.Open();
            SqlCommand sil = new SqlCommand("delete İlaç_ekle where İlaç_ad=@İlaç", baglantı);  //İKİNCİ TRİGGERİ BURADA KULLANDIM KAYIT SİLİNİNCE TETİKLENİYOR.
            sil.Parameters.AddWithValue("@İlaç", ilaç_txt.Text);
            sil.ExecuteNonQuery();

            baglantı.Close();
            MessageBox.Show("kayıt silindi");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ilaç_txt.Text = "";
            doz_txt.Text = "";
            adet_txt.Text = "";
            fiyat_txt.Text = "";
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;

            ilaç_txt.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            doz_txt.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            adet_txt.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            fiyat_txt.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();

        }

        private void Form4_Load(object sender, EventArgs e)
        {
           


        }

        private void button4_Click(object sender, EventArgs e)
        {
            // TODO: Bu kod satırı 'eczane_1DataSet1.İlaç_ekle' tablosuna veri yükler. 
            this.İlaç_ekleTableAdapter.Fill(this.eczane_1DataSet2.İlaç_ekle);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;

            ilaç_txt.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            doz_txt.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            adet_txt.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            fiyat_txt.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
        }
    }
}
