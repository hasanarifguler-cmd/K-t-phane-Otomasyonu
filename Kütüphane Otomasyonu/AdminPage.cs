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
using System.IO;
using System.Text.Json;

namespace Kütüphane_Otomasyonu
{

    public partial class AdminPage : Form
    {

        List<Persons> persons1;
        List<Kitap> kitaplarım;



        public AdminPage(List<Persons> persons, List<Kitap> kitaplarım)
        {
            InitializeComponent();
            this.persons1 = persons;
            this.kitaplarım = kitaplarım;
        }
        private void AdminPage_Load(object sender, EventArgs e)
        {
            foreach (Persons persons in persons1)
            {
                dataGridView1.Rows.Add(persons.getId(), persons.getName(), persons.getSurname(), persons.GetDateTime(), persons.getUserName(), persons.getPassWord(), persons.getAuthority());

            }
            foreach (Kitap kitaplar in kitaplarım)
            {
                dataGridView2.Rows.Add(kitaplar.getKitapId(), kitaplar.getKitapİsim(), kitaplar.getKitapYazar(), kitaplar.getKitapDili(), kitaplar.getYayinEvi(), kitaplar.getTur(), kitaplar.getKitapAdet(), kitaplar.getSayfaSayisi(), kitaplar.getBasimYili());
            }

        }
        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {



        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            TextleriDoldur();

        }
        public void TextleriDoldur()
        {
            txt_id.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txt_name.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txt_surname.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            txt_DateTime.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            txt_username.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            txt_password.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
        }

        private void txt_surname_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox1_Enter_1(object sender, EventArgs e)
        {

        }

        private void btn_add_Click(object sender, EventArgs e)
        {

            
            dataGridView1.Rows.Add(txt_id.Text, txt_name.Text, txt_surname.Text, txt_DateTime.Text, txt_username.Text, txt_password.Text);
            
        }

        private void btn_Remove_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
            }
           catch(Exception exc)
            {
                MessageBox.Show("Hatalı İşlem!","Uyarı",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }

        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txt_id.Text);
            string name = txt_name.Text;
            string surname = txt_surname.Text;
            string datetime = txt_DateTime.Text;
            string username = txt_username.Text;
            string password = txt_password.Text;
            string authority = txt_authority.Text;

            dataGridView1.Rows.Remove(dataGridView1.CurrentRow);

            dataGridView1.Rows.Add(id, name, surname, datetime, username, password);

        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < groupBox1.Controls.Count; i++)
            {
                if (groupBox1.Controls[i] is TextBox || groupBox1.Controls[i] is MaskedTextBox)
                {
                    groupBox1.Controls[i].Text = string.Empty;
                }
            }
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView2_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_ekle_Click(object sender, EventArgs e)
        {
            string ıd = txt_kitapId.Text;
            string kitapisim = txt_kitapIsim.Text;
            string yazar = txt_kitapYazar.Text;
            string dil = txt_kitapDil.Text;
            string yayinevi = txt_kitapYayinevi.Text;
            string tur = txt_kitapTur.Text;
            string adet = txt_kitapAdet.Text;
            string sayfasayisi = txt_kitapSayfa.Text;
            string basimyili = txt_kitapBasimYil.Text;

            dataGridView2.Rows.Add(ıd, kitapisim, yazar, dil, yayinevi, tur, adet, sayfasayisi, basimyili);


        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridView2.Rows.Remove(dataGridView2.CurrentRow);
            }

            catch(Exception exc)
            {
                MessageBox.Show("Hatalı İşlem!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btn_guncelle_Click(object sender, EventArgs e)
        {
            dataGridView2.Rows.Remove(dataGridView2.CurrentRow);
            dataGridView2.Rows.Add(txt_kitapId.Text, txt_kitapIsim.Text, txt_kitapYazar.Text, txt_kitapDil.Text, txt_kitapYayinevi.Text, txt_kitapTur.Text, txt_kitapAdet.Text, txt_kitapSayfa.Text, txt_kitapBasimYil.Text);
           
        }

        private void btn_temizle_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < groupBox2.Controls.Count; i++)
            {
                if (groupBox2.Controls[i] is TextBox || groupBox2.Controls[i] is MaskedTextBox)
                {
                    groupBox2.Controls[i].Text = string.Empty;
                }
            }
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            kitapTextleriDoldur();
        }
        private void kitapTextleriDoldur()
        {
            txt_kitapId.Text = dataGridView2.CurrentRow.Cells[0].Value.ToString();
            txt_kitapIsim.Text = dataGridView2.CurrentRow.Cells[1].Value.ToString();
            txt_kitapYazar.Text = dataGridView2.CurrentRow.Cells[2].Value.ToString();
            txt_kitapDil.Text = dataGridView2.CurrentRow.Cells[3].Value.ToString();
            txt_kitapYayinevi.Text = dataGridView2.CurrentRow.Cells[4].Value.ToString();
            txt_kitapTur.Text = dataGridView2.CurrentRow.Cells[5].Value.ToString();
            txt_kitapAdet.Text = dataGridView2.CurrentRow.Cells[6].Value.ToString();
            txt_kitapSayfa.Text = dataGridView2.CurrentRow.Cells[7].Value.ToString();
            txt_kitapBasimYil.Text = dataGridView2.CurrentRow.Cells[8].Value.ToString();

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void btn_kitapAra_Click(object sender, EventArgs e)
        {
            tabPage2.Show();
            Kitap secilenKitap = null;
            try
            {


                if (txt_secilenKitapId.Text == string.Empty)
                {
                    throw new NoNullAllowedException();
                }
                if (int.TryParse(txt_secilenKitapId.Text, out int secilenkitapId))
                {

                }
                if (!int.TryParse(txt_secilenKitapId.Text, out int g))
                {
                    txt_secilenKitapId.Text = string.Empty;
                    throw new NotFiniteNumberException();
                }
                if (Convert.ToInt32(txt_secilenKitapId.Text) < 1 || Convert.ToInt32(txt_secilenKitapId.Text) > kitaplarım.Count)
                {
                    throw new ArithmeticException();
                }

                foreach (Kitap kitap in kitaplarım)
                {
                    if (secilenkitapId == kitap.getKitapId())
                    {
                        secilenKitap = kitap;
                        break;
                    }
                }
                dataGridView2.Rows.Clear();
                dataGridView2.Rows.Add(secilenKitap.getKitapId(), secilenKitap.getKitapİsim(), secilenKitap.getKitapYazar(), secilenKitap.getKitapDili(), secilenKitap.getYayinEvi(), secilenKitap.getTur(), secilenKitap.getKitapAdet(), secilenKitap.getSayfaSayisi(), secilenKitap.getBasimYili());
                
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
                MessageBox.Show("Lütfen Kitap Numarası  Giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArithmeticException exc)
            {
                txt_secilenKitapId.Text = string.Empty;
                MessageBox.Show("Lütfen Geçerli Bir Sayı Giriniz!" +
                  "\nTürü : " + exc.GetType() +
                  "\nSistem Mesajı : " + exc.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);


            }

        }

        private void btn_KitapYenile_Click(object sender, EventArgs e)
        {
            tabPage2.Show();
            dataGridView2.Rows.Clear();
            txt_secilenKitapId.Text = string.Empty;
            foreach (Kitap kitap in kitaplarım)
            {
                dataGridView2.Rows.Add(kitap.getKitapId(), kitap.getKitapİsim(), kitap.getKitapYazar(), kitap.getKitapDili(), kitap.getYayinEvi(), kitap.getTur(), kitap.getKitapAdet(), kitap.getSayfaSayisi(), kitap.getBasimYili());
            }

        }

        private void btn_kisiAra_Click(object sender, EventArgs e)
        {
            tabPage1.Show();
            Persons secilenKisi = null;
            try
            {
                if (txt_secilenKisiId.Text == string.Empty)
                {
                    throw new NoNullAllowedException();
                }
                if (int.TryParse(txt_secilenKisiId.Text, out int secilenkisiid)) ;
                if (!int.TryParse(txt_secilenKisiId.Text, out int error))
                {

                    throw new NotFiniteNumberException();
                }
                if (Convert.ToInt32(txt_secilenKisiId.Text) < 1 || Convert.ToInt32(txt_secilenKisiId.Text) > persons1.Count)
                {
                    throw new ArithmeticException();
                }

                foreach (Persons kisi in persons1)
                {
                    if (secilenkisiid == kisi.getId())
                    {
                        secilenKisi = kisi;
                        break;
                    }
                }
                dataGridView1.Rows.Clear();
                dataGridView1.Rows.Add(secilenKisi.getId(), secilenKisi.getName(), secilenKisi.getSurname(), secilenKisi.GetDateTime(), secilenKisi.getUserName(), secilenKisi.getPassWord());
                ;
            }
            catch (NotFiniteNumberException exc)
            {
                txt_secilenKisiId.Text = string.Empty;
                MessageBox.Show("Lütfen Kitap Numarası  Giriniz!" +
                    "\nTürü : " + exc.GetType() +
                    "\nSistem Mesajı :" + exc.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            catch (NoNullAllowedException exc)
            {
                MessageBox.Show("Arama Kutucuğu Boş Bırakılmaz! Hiçliği arayıp bulamazsın!" +
                   "\nTuru : " + exc.GetType() +
                   "\nSistem Mesajı :" + exc.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            catch (ArithmeticException exc)
            {
                txt_secilenKisiId.Text = string.Empty;
                MessageBox.Show("Lütfen Geçerli Bir Sayı Giriniz!" +
                 "\nTürü : " + exc.GetType() +
                 "\nSistem Mesajı : " + exc.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);


            }
        }

        private void btn_kisiYenile_Click(object sender, EventArgs e)
        {
            tabPage1.Show();
            dataGridView1.Rows.Clear();
            txt_secilenKisiId.Text = string.Empty;
            foreach (Persons kisiler in persons1)
            {
                dataGridView1.Rows.Add(kisiler.getId(), kisiler.getName(), kisiler.getSurname(), kisiler.GetDateTime(), kisiler.getUserName(), kisiler.getPassWord());
            }
        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void btn_adminCikis_Click(object sender, EventArgs e)
        {
            Form1 loginSayfasi = new Form1();
            DialogResult secim = MessageBox.Show("Çıkış Yapmak İstiyor musunuz ?", "Bilgilendirme", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (secim == DialogResult.Yes)
            {
                this.Close();
                loginSayfasi.Show();
            }

        }
    }
}
