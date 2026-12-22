using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kütüphane_Otomasyonu.Model
{
    public class Persons
    {
        public int id { get; set; }
        public string name { get; set; }
        public string surName { get; set; }
        public DateTime dateTime { get; set; }
        public string userName { get; set; }
        public string password { get; set; }
        public string authority { get; set; }

        public Persons()
        {

        }
        public Persons(int id, string name, string surname, DateTime dateTime, string username, string password, string authority)
        {
            this.id = id;
            this.name = name;
            this.surName = surname;
            this.dateTime = dateTime;
            this.userName = username;
            this.password = password;
            this.authority = authority;
        
        }

        public void setId(int id)
        {
            this.id = id;
        }
        public int getId()
        {
            return this.id;
        }

        public void setName(string name)
        {
            this.name = name;
        }
        public string getName()
        {
            return this.name;
        }

        public void setSurname(string surname)
        {
            this.surName = surname;
        }
        public string getSurname()
        {
            return this.surName;
        }

        public void setDatetime(DateTime dateTime)
        {
            this.dateTime = dateTime;
        }
        public DateTime GetDateTime()
        {
            return this.dateTime;
        }

        public void setUserName(string username)
        {
            this.userName = username;
        }
        public string getUserName()
        {
            return this.userName;
        }

        public void setPassWord(string password)
        {
            this.password = password;
        }
        public string getPassWord()
        {
            return this.password;
        }

        public void setAuthority(string authority)
        {
            this.authority = authority;
        }
        public string getAuthority()
        {
            return this.authority;
        }

        public override string ToString()
        {
            return "İsim - Soyisim " + this.name + " " + this.surName;
        }
    }
}
