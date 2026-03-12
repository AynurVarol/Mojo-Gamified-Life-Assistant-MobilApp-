# Mojo Gamified Life Assistant (MobilApp)
A gamification-focused mobile assistant application that integrates daily task management with RPG mechanics.
Günlük görev yönetimini RPG mekanizmalarıyla entergre eden, oyunlaştırma odaklı bir mobil asistan uygulamasıdır.
Uygulama, kullanıcıların günlük görevlerini tamamlayarak deneyim puanı(XP) kazandığı ve karakterini geliştirdiği bir sistem sunar. Bu proje Unity ve C# kullanılarak Android platformu için geliştirilmiş olup oyun mekanikleri ile üretkenlik araçlarını birleştirmeyi hedeflemektedir.
 # Uygulama Özellikleri 
* Günlük görev oluşturma ve yönetme sistemi
* Görev tamamlandığında XP kazanma mekanizması
* Seviyeye dayalı karakter gelişimi
* Kullanıcı verilerini koruyan kalıcı kayıt sistemi
* Android platformu için optimize edilmiş performans
 # Temel Sistemler
 * Görev Yönetim Sistemi
   Kullanıcılar günlük görevler oluşturabilir ve görevleri tamamladıkça deneyim puanı kazanır.
 * XP ve Seviye Sistemi
   Görev tamamlandığında kullanıcı XP kazanır ve belirli eşiklere ulaşıldığında karakter seviyesi yükselir.
 * Karakter Gelişimi
   Kullanıcı seviyesi arttıkça karakter gelişimi sağlanır ve  uygulama içi ilerleme hissi oluşur.
# Sistem Mimarisi
Uygulamda görev tamamlama sistemi ile seviye sistemi arasında iletişim kurabilmek için C# Event / Action tabanlı bir mimari kullanılmıştır.
Bu yaklaşım ile:
* Sistemlerin birbirinden bağımsız çalışması sağlanır.
* Modiler ve ölçeklenebilir bir yapı oluşturulur.
* Yeni özelliklerin kolay eklenmesine imkan tanır.
# Veri Yönetimi
Kullanıcı verilerinin korunabilmesi için veri kaydetme sistemi tasarlanmıştır.
Kaydedilen veriler:
* Kullanıcı seviyesi
* XP miktarı
* Görev listeleri
  Bu sayede uygukama kapatılsa dahi ilerleme korunmaktadır.
# Platform
* Unity
* C#
* Android
# Yayınlama
Uygulama Unity Android build pipeline kullanılarak derlenmiş ve itch.io platformunda yayınlanmıştır.
# Projenin Amacı
Bu proje, oyunlaştırma tekniklerinin üretkenlik uygulamarında nasıl kullanılabileceğini göstermek ve aynı zamanda geliştirilen sistemlerin teknik bir portfolyo çalışması olarak sunulmasını hedeflemektedir.
Bu proje ile
* Modüler sistem mimarisi
* Event-Driven programlama
* Oyunlaştırma mekanikleri
* Kullanıcı etkileşimini arttıran UI/UX tasarımlarının gösterimi amaçlanmıştır.
# Kurulum
* Bu depoyu bilgisayarınıza klonlayın.
* UnityHub üzerinden projeyi açın
* Scenes/Main üzerinden "Play" butonuna basın
* Itch.io adresinden de android cihazınıza indirerek kullanmaya başlayabilirsiniz.
