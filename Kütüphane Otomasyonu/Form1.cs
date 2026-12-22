using Kütüphane_Otomasyonu.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Kütüphane_Otomasyonu
{
    public partial class Form1 : Form
    {
        List<Persons> persons = new List<Persons>();
        List<Kitap> kitaplarım = new List<Kitap>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            persons.Add(new Persons(1, "Hasan Arif", "Güler", DateTime.Now, "hasan", "1234", "Admin"));
            persons.Add(new Persons(2, "Hakan", "Reçber", DateTime.Now, "hakan", "2345", "User"));
            persons.Add(new Persons(3, "Ahmet", "Kaya", DateTime.Now, "ahmet", "3456", "User"));
            persons.Add(new Persons(4, "Nazım", "Hikmet", DateTime.Now, "nazım", "4567", "User"));


            kitaplarım.Add(new Kitap(1, "Devlet Ana", "Kemal Tahir", "Türkçe", "Yapıkredi Yayınları", "Roman", 1500, 350, 2002));
            kitaplarım.Add(new Kitap(2, "Tutunamayanlar", "Oğuz Atay", "Türkçe", "İndigo Yayınevi", "Roman", 1000, 230, 2016));

        }

        private void btn_Login_Click(object sender, EventArgs e)
        {
            string username, password = string.Empty;
            username = txt_userName.Text;
            password = txt_password.Text;
            int count = 0;
            foreach (Persons person in persons)
            {
                count++;
                if (username.ToLower().TrimEnd().TrimStart() == person.getUserName().ToLower() && password.ToLower().TrimEnd().TrimStart() == person.getPassWord().ToLower() && person.getAuthority() == "Admin")
                {
                    AdminPage adminPage = new AdminPage(persons, kitaplarım);
                    adminPage.Show();
                    this.Hide();
                    break;
                }
                else if (username.ToLower().TrimEnd().TrimStart() == person.getUserName().ToLower() && password.ToLower().TrimEnd().TrimStart() == person.getPassWord().ToLower() && person.getAuthority() == "User")
                {
                    UserPage userPage = new UserPage(kitaplarım);
                    userPage.Show();
                    this.Hide();
                    break;
                }

                else if (username.ToLower().TrimEnd().TrimStart() != person.getUserName().ToLower() && password.ToLower().TrimEnd().TrimStart() != person.getPassWord().ToLower())
                {
                    if (count == persons.Count)
                    {
                        MessageBox.Show("Hatalı Şifre ve Kullanıcı Adı !", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        for (int i = 0; i < groupBox1.Controls.Count; i++)
                        {
                            if (groupBox1.Controls[i] is TextBox)
                            {
                                groupBox1.Controls[i].Text = string.Empty;
                            }
                        }
                    }

                    continue;

                }


            }

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
