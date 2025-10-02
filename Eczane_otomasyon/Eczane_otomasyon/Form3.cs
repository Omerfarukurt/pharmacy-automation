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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }
        
        SqlConnection baglantı = new SqlConnection("Data Source=DESKTOP-MJVNDAG;Initial Catalog=Eczane_1;Integrated Security=True;");
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {
          
        }

        private void button1_Click(object sender, EventArgs e)
        {
            baglantı.Open();

            if (hasta_ad_txt.Text == "" || soyad_txt.Text == "" || tc_txt.Text == "" || gvnc_txt.Text == "") //DOLDURULMASI GEREKEN ALANLARI AYARLADIM
            {
                MessageBox.Show("Yıldızlı alanlar boş bırakılamaz");
            }
            else
            {
                try
                {
                    SqlCommand ekle = new SqlCommand("INSERT INTO HastaKayıt (Hasta_ad,Hasta_soyad,Hasta_tc,Hasta_tel,Güvence) values(@Ad,@Soyad,@Tc,@Tel,@Gvnc);", baglantı); //EKLENEN HASTALARI VERİTABANINA YÖNLENDİRDİM.
                    ekle.Parameters.AddWithValue("@Ad", hasta_ad_txt.Text);
                    ekle.Parameters.AddWithValue("@Soyad", soyad_txt.Text);                             //EĞER TC VERİ TABANINDA KAYITLI DEĞİLSE TRY BOLUGU ÇALIŞIYOR KAYITLI İSE CATCHE GEÇİP GEREKLİ HATA MESAJINI GÖNDERİR.
                    ekle.Parameters.AddWithValue("@Tc", tc_txt.Text);
                    ekle.Parameters.AddWithValue("@Tel", tel_txt.Text);
                    ekle.Parameters.AddWithValue("@Gvnc", gvnc_txt.Text);
                    ekle.ExecuteNonQuery();
                    MessageBox.Show("Ekleme başarılı");


                }

                catch
                {

                    MessageBox.Show("Hasta zaten kayıtlı"); 
                }

            }


            baglantı.Close();
           
        }

        private void tc_txt_TextChanged(object sender, EventArgs e)
        {
            int maxLength = 11;
            if (tc_txt.Text.Length > maxLength)
            {
                tc_txt.Text = tc_txt.Text.Substring(0, maxLength);
                tc_txt.SelectionStart = tc_txt.Text.Length; //BURADA TC KİMLİK NO 11 HANELİ OLDUGU İCİN SINIRLAMA GETİRDİM
            }
        }

        private void tel_txt_TextChanged(object sender, EventArgs e)
        {
            int maxLength = 10;
            if (tel_txt.Text.Length > maxLength)
            {
                tel_txt.Text = tel_txt.Text.Substring(0, maxLength);
                tel_txt.SelectionStart = tel_txt.Text.Length; //TELEFON NUMARASINI 10 HANE İLE KISITLADIM
            }
        }
    }
}
