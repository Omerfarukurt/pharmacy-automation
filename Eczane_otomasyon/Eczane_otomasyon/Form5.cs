using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data.SqlTypes;
namespace Eczane_otomasyon
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }
        SqlConnection baglantı = new SqlConnection("Data Source=DESKTOP-MJVNDAG;Initial Catalog=Eczane_1;Integrated Security=True;");
        SqlDataAdapter da;
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form5_Load(object sender, EventArgs e)
        {
            // TODO: Bu kod satırı 'eczane_1DataSet2.İlaç_ekle' tablosuna veri yükler. 
            this.İlaç_ekleTableAdapter.Fill(this.eczane_1DataSet2.İlaç_ekle);


        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int adet;
            int fiyat;
            int secilen = dataGridView1.SelectedCells[0].RowIndex;

            ilaç_txt.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            doz_txt.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            fiyat = Convert.ToInt32(dataGridView1.Rows[secilen].Cells[3].Value.ToString()); 
            adet = Convert.ToInt32(adet_txt.Text);
            fiyat_txt.Text = Convert.ToString(adet * fiyat);    // BURADA İLAÇTAN KAÇ TANE ALINDIYSA FİYATINI ALIP TOPLAM ŞEKİLDE TEXT BOXA ATTIM.
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

            da = new SqlDataAdapter("select * from İlaç_ekle where İlaç_ad like '" + textBox5.Text + "%' ", baglantı);
            DataTable tablo = new DataTable();
            da.Fill(tablo);
            dataGridView1.DataSource = tablo;           //İLAÇLARI ARAMA YERİ TEXTBOXA YAZILAN İLAÇLAR LİSTELENİR

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (hastatc_txt.Text == "")
            {
                MessageBox.Show("Lütfen geçerli bir TC giriniz");       // TC ZORUNLULUĞU
                return;
            }

            try
            {
                baglantı.Open();

                // Hasta kayıt kontrolü
                string hastaQuery = "SELECT COUNT(*) FROM HastaKayıt WHERE Hasta_tc = @tc";
                SqlCommand hastaKontrol = new SqlCommand(hastaQuery, baglantı);                 // HASTANIN SİSTEMDE KAYITLI OLUP OLMADIĞINI KONTROL ETTİĞİM BLOK
                hastaKontrol.Parameters.AddWithValue("@tc", hastatc_txt.Text);

                int hastaCount = (int)hastaKontrol.ExecuteScalar();
                                                                                                   // HASTAKAYIT ADLI TABLOYA ERİŞİP HASTA TC NO OLUP OLMADIĞINI KONTROL ETTİM
                if (hastaCount == 0)
                {
                    MessageBox.Show("Bu hasta sistemde kayıtlı değil! Lütfen önce hasta kaydını yapın.");
                    return; // Daha ileri işlem yapmadan metodu sonlandır                           
                }

                // Son 30 gün içinde aynı ilacı kontrol et          // EĞER HASTAYA SON 30 GÜN İÇİNDE AYNI İSİM VE DOZDA İLAÇ VERİLMİŞŞE TEKRAR VERİLMESİNİ ENGELLEDİM
                string query = @"SELECT COUNT(*)  
                         FROM Toplam_Satış 
                         WHERE İlaç_ad = @İlaç
                         AND Hasta_tc = @tc                                        
                         AND İlaç_doz = @Doz 
                         AND tarih >= DATEADD(day, -30, GETDATE());";

                SqlCommand kontrol = new SqlCommand(query, baglantı);
                kontrol.Parameters.AddWithValue("@İlaç", ilaç_txt.Text);
                kontrol.Parameters.AddWithValue("@Doz", doz_txt.Text);
                kontrol.Parameters.AddWithValue("@tc", hastatc_txt.Text);

                int count = (int)kontrol.ExecuteScalar();                       // BURADA ONUN KONTROLÜNÜ YAPIYORUM
                            
                if (count > 0)
                {                   
                    MessageBox.Show("Hasta son 30 gün içinde bu ilaçtan bir kez daha alamaz!");
                    return; // Daha ileri işlem yapmadan metodu sonlandır
                }

                // Yeni satış kaydı ekle
                SqlCommand stok = new SqlCommand("INSERT INTO Toplam_Satış (İlaç_ad, İlaç_doz, İlaç_adet, Hasta_tc) VALUES (@İlaç, @Doz, @Adet, @Tc)", baglantı);
                stok.Parameters.AddWithValue("@İlaç", ilaç_txt.Text);
                stok.Parameters.AddWithValue("@Doz", doz_txt.Text);
                stok.Parameters.AddWithValue("@Adet", adet_txt.Text);
                stok.Parameters.AddWithValue("@Tc", hastatc_txt.Text);

                stok.ExecuteNonQuery();

                // Ek bilgileri listeye ekle
                string İlaç = ilaç_txt.Text;
                İlaçToplam_txt.Items.Add(İlaç);
                string Fiyat = fiyat_txt.Text;
                fiyatToplam_txt.Items.Add(Fiyat);

                MessageBox.Show("Kaydetme başarılı");
            }
            catch (Exception ex)
            {
                // Hata durumunda mesaj göster
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
            finally
            {
                // Her durumda bağlantıyı kapat
                if (baglantı.State == ConnectionState.Open)
                {
                    baglantı.Close();
                }
            }
        }






        private void hastatc_txt_TextChanged(object sender, EventArgs e)
        {

            int maxLength = 11;
            if (hastatc_txt.Text.Length > maxLength)
            {
                hastatc_txt.Text = hastatc_txt.Text.Substring(0, maxLength);
                hastatc_txt.SelectionStart = hastatc_txt.Text.Length; //BURADA TC KİMLİK NO 11 HANELİ OLDUGU İCİN SINIRLAMA GETİRDİM
            }
        }

        private void fiyat_txt_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
