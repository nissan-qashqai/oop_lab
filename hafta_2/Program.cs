namespace hafta_2;

// Cihaz ayarlamada tür değil kimlik girilmeli
// Cihazın listede olup olamdığı kontrol edilemli
// Ayarlanabilir olup olmadığı kontrol edilmeli
// Nesnelerin ayarla fonkiyonunun içerisinde girdileri alabilirim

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

    public Cihaz(string kimlik, string ad)
    {
        this.kimlik = kimlik;
        this.ad = ad;
        this.AcikMi = false;
    }
    public void Ac()
    {
        if(this.AcikMi == false)
        {
            AcikMi = true;
            Console.WriteLine("Cihaz açıldı");
        }
        else
        {
            Console.WriteLine("Açık olan bir cihazı açamazsınız");
        }
    }

    public void Kapat()
    {
        
        if(this.AcikMi == true)
        {
            AcikMi = false;
            Console.WriteLine("Cihaz kapatıldı");
        }
        else
        {
            Console.WriteLine("kapalı olan bir cihazı kapatamazsınız");
        }
    }

    public virtual void BilgileriGoster()
    {
        Console.WriteLine("Cihaz Bilgileri :\n\n");
        Console.WriteLine($"Kmlik : {kimlik}");
        Console.WriteLine($"Ad : {ad}");

        string durum = this.AcikMi ? "Açık": "Kapalı";
        Console.WriteLine($"Durum : {durum}");

    }
}

public class Lamba : Cihaz, IAyarlanabilir
{
    public int Parlaklık {get; private set;}
    public Lamba(string kimlik, string ad) : base(kimlik, ad)
    {
        Parlaklık = 50;
    }


    public void Ayarla()
    {
        int deger;
        Console.WriteLine("Parlaklık giriniz");
        int.TryParse(Console.ReadLine(),out deger);
        if(deger < 1 || deger > 100) throw new ArgumentException("1-100 aralığında değer girilmeli");
        Parlaklık = deger;
    }

    public override void BilgileriGoster(){
        base.BilgileriGoster();

        Console.WriteLine($"Parlaklık: {Parlaklık}");
    }
    public string getKimlik()
    {
        return kimlik;
    } 
}

public class Klima : Cihaz, IAyarlanabilir
{
    public int HedefSicaklik {get; private set;}
    public Klima(string kimlik, string ad) : base(kimlik, ad)
    {
        HedefSicaklik = 24;
    }
    public void Ayarla()
    {
        int deger;
        Console.WriteLine("Hedef sıcaklık giriniz");
        int.TryParse(Console.ReadLine(),out deger);
        if(deger < 16 || deger > 30) throw new ArgumentException("1-100 aralığında değer girilmeli");
        HedefSicaklik = deger;
    }
    public override void BilgileriGoster(){
        base.BilgileriGoster();

        Console.WriteLine($"Hedef sıcaklık: {HedefSicaklik}");
    }

    public string getKimlik()
    {
        return kimlik;
    }
}

public class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(string kimlik, string ad) : base(kimlik, ad)
    {
        
    }

}


class Program
{
    static List<Cihaz> cihaz_listesi = new List<Cihaz>();
    static List<IAyarlanabilir> ayarlanabilir_listesi = new List<IAyarlanabilir>();
    static void MenuDisplay()
    {
        Console.WriteLine("");
        Console.WriteLine("1 - Cihazları listele");
        Console.WriteLine("2 - Cihaz ekle");
        Console.WriteLine("3 - Cihaz aç");
        Console.WriteLine("4 - Cihaz kapat");
        Console.WriteLine("5 - Cihaz Ayarla");
        Console.WriteLine("6 - Menüden çık");
        Console.WriteLine("");
    }


    static void CihazEkle(string kimlik, string ad, int cihazTuru)
    {
        if(CihazListedeMi(kimlik))throw new ArgumentException("Farklı bir kimlik numarası girilmeli");

        if(string.IsNullOrWhiteSpace(kimlik) || string.IsNullOrWhiteSpace(ad))
        {
            throw new ArgumentException("Geçerli bilgi girmelisiniz");

        }
        if(cihazTuru == 1)
        {
            Lamba yeni_lamba = new Lamba(kimlik,ad);
            Program.cihaz_listesi.Add(yeni_lamba);
            Program.ayarlanabilir_listesi.Add(yeni_lamba);
        } 
        else if(cihazTuru == 2)
        {
            Klima yeni_klima = new Klima(kimlik,ad);
            Program.cihaz_listesi.Add(yeni_klima);
            Program.ayarlanabilir_listesi.Add(yeni_klima);
        }

        else if(cihazTuru == 3) Program.cihaz_listesi.Add(new GuvenlikSistemi(kimlik,ad));

        

        Console.WriteLine("Cihaz eklendi");
    }

    static void CihazListesiGoster()
    {
        if(Program.cihaz_listesi.Count == 0)
        {
            Console.WriteLine("Liste boş");
            return;
        }
        foreach(Cihaz c in Program.cihaz_listesi) { c.BilgileriGoster();}
    }

    static bool CihazListedeMi(string kimlik)
    {
        foreach(Cihaz C in Program.cihaz_listesi)
        {
            if(kimlik == C.kimlik) return true;
        }
        return false;
    }

    static Cihaz cihazBul(string kimlik)
    {
        foreach(Cihaz C in Program.cihaz_listesi)
        {
            if(kimlik == C.kimlik) return C;
        }
        // Bir cihaz nesneni göndermek zorunda kaldığı için tanımladım
        // return new Lamba("","");
        throw new ArgumentException("Cihaz bulunamadı");

    }

    static IAyarlanabilir ayarlanabilirBul(string kimlik){
        foreach(IAyarlanabilir C in Program.ayarlanabilir_listesi)
        {
            if(kimlik == C.getKimlik()) return C;
        }

        throw new ArgumentException("Cihaz bulunamadı");
    }

    static bool AyarlamabilirMi(string kimlik)
    {
        foreach(IAyarlanabilir a in Program.ayarlanabilir_listesi)
        {
            if(kimlik == a.getKimlik()) return true;
        }
        return false;
    }

    static void CihazDurumuAyarla(bool durum, string kimlik)
    {
        if(CihazListedeMi(kimlik) == false) throw new ArgumentException("Cihaz listede değil");
        Cihaz eklenecekCihaz = cihazBul(kimlik);
        if (durum)eklenecekCihaz.Ac();
        else eklenecekCihaz.Kapat();
        
    }

    static void cihazAyarla(string kimlik)
    {
        
        IAyarlanabilir ayarlanacakCihaz = ayarlanabilirBul(kimlik);
        ayarlanacakCihaz.Ayarla();
        Console.WriteLine("Cihaz ayarlandı");
    }
    
        
    
    static void Main(string[] args)
    {        
        while (true)
            {
                try
                {
                    Program.MenuDisplay();
                    int num;
                    int.TryParse(Console.ReadLine(),out num);
                    if(num >= 1 && num <=  6)
                    {
                        if(num == 1) CihazListesiGoster();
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
                                CihazEkle(kimlik,ad,cihazTuru);
                            }
                            else throw new ArgumentException("Geçerli tür numarası girmelisiniz");
                            
                        }
                        else if(num == 3 || num == 4)
                        {
                            Console.WriteLine("Kimlik: ");
                            string? kimlik = Console.ReadLine();

                            if(string.IsNullOrWhiteSpace(kimlik)) throw new ArgumentException("Geçerli kimlik giriniz");

                            if(num == 3) CihazDurumuAyarla(true,kimlik);
                            else CihazDurumuAyarla(false,kimlik);
                        }
                        else if(num== 5)
                        {



                            Console.WriteLine("Kimlik: ");
                            string? kimlik = Console.ReadLine(); 
                            if(CihazListedeMi(kimlik) == false) throw new ArgumentException("Cihaz listede değil");
                            if(AyarlamabilirMi(kimlik) == false) throw new ArgumentException("Cihaz ayarlanabilir değil");

                            cihazAyarla(kimlik);

                            
                            // Cihaz ayarlama fonksiyonu çağrılıyor

                        }

                        else if(num== 6)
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
