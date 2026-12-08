namespace hafta_3;



public interface IAyarlanabilir
{
    public void Ayarla();
    public string getKimlik();
}

public  abstract class Cihaz
{
    public string kimlik {get; private set;}
    public string ad {get; private set;}

    public bool AcikMi {get; private set;}
    public bool ayarlanabilirlik {get;init;}

    public Cihaz(string kimlik, string ad)
    {
        this.kimlik = kimlik;
        this.ad = ad;
        this.AcikMi = false;
        this.ayarlanabilirlik = false;
    }


    public void Ac() => AcikMi = true;
    public void Kapat() => AcikMi = false;


    public virtual string BilgileriGoster()
    {
        string durum = this.AcikMi ? "Açık": "Kapalı";
        string konsol_ekranı = "Cihaz Bilgileri :\n\n" +
                                $"Kmlik : {kimlik}\n" +
                                $"Ad : {ad}\n" + 
                                $"Durum : {durum}\n";


        return konsol_ekranı;

    }
    public virtual void ayarGecisi()
    {
        
    }
}

public class Lamba : Cihaz, IAyarlanabilir
{
    public int Parlaklık {get; private set;}
    public Lamba(string kimlik, string ad) : base(kimlik, ad)
    {
        Parlaklık = 50;
        ayarlanabilirlik = true;
    }


    public void Ayarla()
    {
        int deger;
        Console.WriteLine("Parlaklık giriniz");
        int.TryParse(Console.ReadLine(),out deger);
        if(deger < 1 || deger > 100) throw new ArgumentException("1-100 aralığında değer girilmeli");
        Parlaklık = deger;
    }

    public override string  BilgileriGoster(){
        return base.BilgileriGoster() + $"Parlaklık: {Parlaklık}\n";

        Console.WriteLine();
    }
    public string getKimlik()
    {
        return kimlik;
    } 

    public override void ayarGecisi() => this.Ayarla();

}

public class Klima : Cihaz, IAyarlanabilir
{
    public int HedefSicaklik {get; private set;}
    public Klima(string kimlik, string ad) : base(kimlik, ad)
    {
        HedefSicaklik = 24;
        ayarlanabilirlik = true;
    }
    public void Ayarla()
    {
        int deger;
        Console.WriteLine("Hedef sıcaklık giriniz");
        int.TryParse(Console.ReadLine(),out deger);
        if(deger < 16 || deger > 30) throw new ArgumentException("1-100 aralığında değer girilmeli");
        HedefSicaklik = deger;
    }
    public override string BilgileriGoster(){
        return base.BilgileriGoster() + $"Hedef sıcaklık: {HedefSicaklik}\n";


    }

    public string getKimlik()
    {
        return kimlik;
    }

    public override void ayarGecisi() => this.Ayarla();
}

public class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(string kimlik, string ad) : base(kimlik, ad)
    {
        
    }

}




public interface IBildirimServisi
{
    public void BildirimGonder(string context);
}

public class KonsolBildirimServisi:IBildirimServisi
{
    public KonsolBildirimServisi()
    {
        
    }
    public void BildirimGonder(string context)
    {
        Console.WriteLine("Consol bildirimi:");

        Console.WriteLine("\n" + context + "\n");
    }
}

public class CihazYoneticisi
{
    public List<Cihaz> cihaz_listesi {get; private set;}
    public IBildirimServisi bildirimServisi {get; private set;}

    public CihazYoneticisi( IBildirimServisi bildirimServis)
    {
        bildirimServisi = bildirimServis;
        cihaz_listesi = [];

    }

    public void CihazEkle(string kimlik, string ad, int cihazTuru)
    {
        if(CihazListedeMi(kimlik))throw new ArgumentException("Farklı bir kimlik numarası girilmeli");

        if(string.IsNullOrWhiteSpace(kimlik) || string.IsNullOrWhiteSpace(ad))
        {
            throw new ArgumentException("Geçerli bilgi girmelisiniz");

        }
        if(cihazTuru == 1)
        {
            Lamba yeni_lamba = new Lamba(kimlik,ad);
            cihaz_listesi.Add(yeni_lamba);

        } 
        else if(cihazTuru == 2)
        {
            Klima yeni_klima = new Klima(kimlik,ad);
            cihaz_listesi.Add(yeni_klima);

        }

        else if(cihazTuru == 3) cihaz_listesi.Add(new GuvenlikSistemi(kimlik,ad));

        

        Console.WriteLine("Cihaz eklendi");
    }

    public bool CihazListedeMi(string kimlik)
    {
        foreach(Cihaz C in cihaz_listesi)
        {
            if(kimlik == C.kimlik) return true;
        }
        return false;
    }

    public void CihazListesiGoster()
    {
        if(cihaz_listesi.Count == 0)
        {
            Console.WriteLine("Liste boş");
            return;
        }
        foreach(Cihaz c in cihaz_listesi) {  bildirimServisi.BildirimGonder(c.BilgileriGoster());}
    }

        public Cihaz cihazBul(string kimlik)
    {
        foreach(Cihaz C in cihaz_listesi)
        {
            if(kimlik == C.kimlik) return C;
        }

        throw new ArgumentException("Cihaz bulunamadı");
        



    }

    public bool AyarlamabilirMi(string kimlik)
    {
        foreach(Cihaz c in cihaz_listesi)
        {
            if(kimlik == c.kimlik) return c.ayarlanabilirlik;
        }
        return false;
    }

    public void cihazAcKapatAyarla(bool durum, Cihaz c)
    {
        if (durum)
        {
            if(c.AcikMi) bildirimServisi.BildirimGonder("Açık olan bir cihazı açamazsınız");
            else
            {
                c.Ac();
                bildirimServisi.BildirimGonder("Cihaz kapatıldı");

            }   
        }
        else
        {
            if(!c.AcikMi) bildirimServisi.BildirimGonder("Kapalı olan bir cihazı kapatamazsınız");
            else
            {
                c.Kapat();
                bildirimServisi.BildirimGonder("Cihaz kapatıldı");

            } 
        }
    }

    public void CihazDurumuAyarla(bool durum, string kimlik)
    {
        if(CihazListedeMi(kimlik) == false) throw new ArgumentException("Cihaz listede değil");
        Cihaz acKapaAyarlanacakCihaz = cihazBul(kimlik);
        cihazAcKapatAyarla(durum, acKapaAyarlanacakCihaz);

        
    }

    public void cihazAyarla(string kimlik)
    {
        
        Cihaz ayarlanacakCihaz = cihazBul(kimlik);
        ayarlanacakCihaz.ayarGecisi();

        bildirimServisi.BildirimGonder("Cihaz ayarlandı");
    }


}


class Program
{
    static List<Cihaz> cihaz_listesi = new List<Cihaz>();

    static void MenuDisplay()
    {
        Console.WriteLine("");
        Console.WriteLine("1 - Cihazları listele");
        Console.WriteLine("2 - Cihaz ekle");
        Console.WriteLine("3 - Cihaz bul");
        Console.WriteLine("4 - Cihaz aç");
        Console.WriteLine("5 - Cihaz kapat");
        Console.WriteLine("6 - Cihaz Ayarla");
        Console.WriteLine("7 - Menüden çık");
        Console.WriteLine("");
    }
    

    

    





  






    
        
    
    static void Main(string[] args)
    {        
        IBildirimServisi conNotifiy = new KonsolBildirimServisi();
        CihazYoneticisi cihazYonetici = new CihazYoneticisi(conNotifiy);
        while (true)
            {
                try
                {
                    Program.MenuDisplay();
                    int num;
                    int.TryParse(Console.ReadLine(),out num);
                    if(num >= 1 && num <=  7)
                    {
                        if(num == 1) cihazYonetici.CihazListesiGoster();
                        else if(num == 2)
                        {
                            Console.WriteLine("");
                            Console.WriteLine("Tür giriniz");
                            Console.WriteLine("1- Lamba");
                            Console.WriteLine("2- Klima");
                            Console.WriteLine("3- Güvenlik Sistemi");
                            Console.WriteLine("");

                            int typeNum;
                            int.TryParse(Console.ReadLine(),out typeNum);
                            if(typeNum >0 && typeNum < 4)
                            {
                                int cihazTuru = typeNum;
                                
       
                                Console.WriteLine("Kimlik: ");
                                string? kimlik = Console.ReadLine();
                                Console.WriteLine("Ad: ");
                                string? ad = Console.ReadLine();

                                
                                // Cihaz ekleme fonksiyonu çağrılıyor
                                cihazYonetici.CihazEkle(kimlik,ad,cihazTuru);
                            }
                            else throw new ArgumentException("Geçerli tür numarası girmelisiniz");
                            
                        }

                        else if(num == 3 ||num == 4 || num == 5)
                        {
                            Console.WriteLine("Kimlik: ");
                            string? kimlik = Console.ReadLine();

                            if(string.IsNullOrWhiteSpace(kimlik)) throw new ArgumentException("Geçerli kimlik giriniz");

                            if(num == 3)cihazYonetici.bildirimServisi.BildirimGonder(cihazYonetici.cihazBul(kimlik).BilgileriGoster());
                            

                            else if(num == 4) cihazYonetici.CihazDurumuAyarla(true,kimlik);
                            else cihazYonetici.CihazDurumuAyarla(false,kimlik);
                        }
                        else if(num== 6)
                        {



                            Console.WriteLine("Kimlik: ");
                            string? kimlik = Console.ReadLine(); 
                            if(cihazYonetici.CihazListedeMi(kimlik) == false) throw new ArgumentException("Cihaz listede değil");
                            if(cihazYonetici.AyarlamabilirMi(kimlik) == false) throw new ArgumentException("Cihaz ayarlanabilir değil");

                            cihazYonetici.cihazAyarla(kimlik);

                            
                            // Cihaz ayarlama fonksiyonu çağrılıyor

                        }

                        else if(num== 7)
                        {
                            Console.WriteLine("Programdan çıkılıyor....");
                            break;
                        }
                    }
                    else
                    {
                        throw new ArgumentException("Geçerli bir değer giriniz"); 
                    }
                                       
                }
                catch(ArgumentException e)
                {
                    Console.WriteLine(e.Message);
                }

            }
    }
}
