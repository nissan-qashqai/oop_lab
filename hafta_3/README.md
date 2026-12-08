CihazYoneticisi neden oluşturuldu?

-> Tekrarlı kullanılan fonksiyonlar program sınının içine yazılmaktansa bir objede tutularak daha temiz bir kod görünümü ve değiştirme kolaylığı sağlandı.

Bildirim servisi neden constructor üzerinden verilmektedir?

-> Bildirim servisi ihtiyaçlara göre değiştirilebilir olmalıdır (SMS bildirimi de yapabileceğimiz uygulamalar göz önüne alınmalı). Bundan ötürü dışarıdan interface objesi verilebilir hale getirilmiştir.

Kullanılan Soled prenseplere nelerder? Kullanım amaçlarını yazınız.

-> Single Responsibility Principle: Her sınıf, interface kendi sorumluluğunu alır, koddaki hatalar tek bir sınıfı interface'i ilgilendirir, birden fazla yerde değiştirme gerekmez

-> Open/Closed Principle: Program esnek bir yapı kazanmıştır, sonradan farklı bildirim türlerinin eklenebilemsi buna örnektir

-> Liskov Substitution Principle: Cihaz sınıfında türetilen klima, lamba, güvenlik sistemi sınıfları cihaz sınıfının yerine geçebilmektedir.

-> Interface Segregation Principle: Arayüz yapıları kullanım amaçlarına göre ayrılmıştır, bildirim için IBildirimServisi, ayarlanabilirlik için IAyarlanabilir gibi örnekler mevcut.

-> Dependency Inversion Principle: Main fonksiyonunda kullanılan cihaz yönetici objesi konsol bildirim gönderici obje ile sıkı sıkıya bağ içermez, IBildirimServisi arayüzü üzerinden referans verir.