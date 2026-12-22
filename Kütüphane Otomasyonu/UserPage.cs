using Kütüphane_Otomasyonu.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kütüphane_Otomasyonu
{
    public partial class UserPage : Form
    {
        List<Kitap> kitaps;
        public UserPage(List<Kitap> kitaplarım)
        {
            InitializeComponent();
            this.kitaps = kitaplarım;
        }

        private void label1_Click(object sender, EventArgs e)
        {


        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void UserPage_Load(object sender, EventArgs e)
        {
            foreach (Kitap kitap in kitaps)
            {
                dataGridView1.Rows.Add(kitap.getKitapId(), kitap.getKitapİsim(), kitap.getKitapYazar(), kitap.getKitapDili(), kitap.getYayinEvi(), kitap.getTur(), kitap.getKitapAdet(), kitap.getSayfaSayisi(), kitap.getBasimYili());
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Kitap secilenkitap = null;
                if (txt_secilenKitapId.Text == string.Empty)
                {
                    throw new NoNullAllowedException();
                }
                if (int.TryParse(txt_secilenKitapId.Text, out int secilenkitapid)) ;
                if (!int.TryParse(txt_secilenKitapId.Text, out int error))
                {
                    throw new NotFiniteNumberException();
                }
                if(Convert.ToInt32(txt_secilenKitapId.Text)<1 || Convert.ToInt32(txt_secilenKitapId.Text)>kitaps.Count)
                {
                    throw new ArithmeticException();
                }
                foreach (Kitap kitap in kitaps)
                {
                    if (kitap.getKitapId() == secilenkitapid)
                    {
                        secilenkitap = kitap;
                    }
                }
                dataGridView1.Rows.Clear();
                dataGridView1.Rows.Add(secilenkitap.getKitapId(), secilenkitap.getKitapİsim(), secilenkitap.getKitapYazar(), secilenkitap.getKitapDili(), secilenkitap.getYayinEvi(), secilenkitap.getTur(), secilenkitap.getKitapAdet(), secilenkitap.getSayfaSayisi(), secilenkitap.getBasimYili());
            }
            catch (NoNullAllowedException exc)
            {
                MessageBox.Show("Arama Kutucuğu Boş Bırakılmaz! Hiçliği arayıp bulamazsın!" +
                  "\nTuru : " + exc.GetType() +
                  "\nSistem Mesajı :" + exc.Message,
                   "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (NotFiniteNumberException exc)
            {
                txt_secilenKitapId.Text = string.Empty;
                MessageBox.Show("Lütfen Kitap Numarası  Giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch(ArithmeticException exc)
            {
                MessageBox.Show("Lütfen Geçerli Bir Sayı Giriniz!" +
                  "\nTürü : " + exc.GetType() +
                  "\nSistem Mesajı : " + exc.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);


            }

        }

        private void btn_dataYenile_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            txt_secilenKitapId.Text = string.Empty;
            foreach (Kitap kitap in kitaps)
            {
                dataGridView1.Rows.Add(kitap.getKitapId(), kitap.getKitapİsim(), kitap.getKitapYazar(), kitap.getKitapDili(), kitap.getYayinEvi(), kitap.getTur(), kitap.getKitapAdet(), kitap.getSayfaSayisi(), kitap.getBasimYili());
            }
        }

        private void btn_CikisYap_Click(object sender, EventArgs e)
        {
            Form1 loginSayfası = new Form1();
            DialogResult secim = MessageBox.Show("Çıkış yapmak istiyor musunuz ?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (secim == DialogResult.Yes)
            {
                this.Close();
                loginSayfası.Show();
            }
        }

        private void txt_secilenKitapId_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
