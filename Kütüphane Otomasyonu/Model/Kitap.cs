using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kütüphane_Otomasyonu.Model
{
    public class Kitap
    {
        public int kitapid { get; set; }
        public string kitapİsim { get; set; }
        public string kitapYazar { get; set; }
        public string kitapDili { get; set; }
        public string yayinEvi { get; set; }
        public string tur { get; set; }
        public int adet { get; set; }
        public int sayfaSayisi { get; set; }
        public int basimYil { get; set; }

        public Kitap()
        {
            
        }
        public Kitap(int kitapid,string kitapisim,string kitapyazar,string kitapdili,string yayinevi,string tur,int adet,int sayfasayisi,int basimyil)
        {
            this.kitapid = kitapid;
            this.kitapİsim = kitapisim;
            this.kitapYazar = kitapyazar;
            this.kitapDili = kitapdili;
            this.yayinEvi = yayinevi;
            this.tur = tur;
            this.adet = adet;
            this.sayfaSayisi = sayfasayisi;
            this.basimYil = basimyil;
        }

        public int getKitapId()
        {
            return kitapid;
        }
        public string getKitapİsim()
        {
            return kitapİsim;
        }
        public string getKitapYazar()
        {
            return kitapYazar;
        }
        public string getKitapDili()
        {
            return kitapDili;
        }
        public string getYayinEvi()
        {
            return yayinEvi;
        }
        public string getTur()
        {
            return tur;
        }
        public int getKitapAdet()
        {
            return adet;
        }
        public int getSayfaSayisi()
        {
            return sayfaSayisi;
        }
        public int getBasimYili()
        {
            return basimYil;
        }




    }
}
