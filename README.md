# 💇‍♀️ Güzellik Merkezi Yönetim Sistemi

C# Windows Forms ve Microsoft SQL Server kullanılarak geliştirilmiş masaüstü tabanlı bir Güzellik Merkezi Yönetim Sistemi projesidir. Bu proje, güzellik merkezlerinin günlük operasyonlarını kolaylaştırmak amacıyla müşteri kayıtlarının, randevuların, hizmetlerin ve personel bilgilerinin tek bir uygulama üzerinden yönetilmesini sağlamaktadır.

## 📌 Proje Hakkında

Güzellik Merkezi Yönetim Sistemi, güzellik salonlarının operasyonel süreçlerini daha düzenli ve verimli bir şekilde yönetebilmesi için tasarlanmıştır.

Kullanıcı dostu Windows Forms arayüzü sayesinde müşteri bilgileri görüntülenebilir, yeni müşteriler kaydedilebilir, randevu işlemleri gerçekleştirilebilir, sunulan hizmetler yönetilebilir ve personel kayıtları üzerinde işlemler yapılabilir.

Uygulama, Microsoft SQL Server veritabanı ile haberleşerek veri kayıt, güncelleme, silme ve listeleme işlemlerini gerçekleştirmektedir.

## ✨ Özellikler

- **Veritabanı Bağlantı Kontrolü:** Uygulamaya giriş yapılmadan önce SQL Server bağlantısının kontrol edilmesi.
- **Kullanıcı Girişi:** Personel bazlı kullanıcı adı ve şifre doğrulama sistemi.
- **Müşteri Yönetimi:** Müşteri kayıtlarının eklenmesi, listelenmesi, güncellenmesi ve silinmesi.
- **Randevu Yönetimi:** Müşteri, seçilen hizmet, görevli personel, hizmet ücreti ve randevu tarihinin kaydedilmesi.
- **Hizmet Yönetimi:** Güzellik merkezinde sunulan hizmetlerin ve fiyatlarının yönetilmesi.
- **Personel Yönetimi:** Personel bilgilerinin eklenmesi, listelenmesi, güncellenmesi ve silinmesi.
- **Veri Görüntüleme:** Veritabanındaki kayıtların DataGridView bileşenleri aracılığıyla görüntülenmesi.
- **Stored Procedure Kullanımı:** Veritabanı işlemlerinin SQL Server saklı yordamları üzerinden gerçekleştirilmesi.

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Kullanım Amacı |
|---|---|
| C# | Uygulama geliştirme dili |
| .NET Framework 4.8 | Uygulama altyapısı |
| Windows Forms | Masaüstü kullanıcı arayüzü |
| Microsoft SQL Server | Veritabanı yönetimi |
| ADO.NET | Veritabanı bağlantısı |
| SQL Stored Procedures | Veritabanı işlemleri |
| Visual Studio | Geliştirme ortamı |

## 🗂️ Uygulama Modülleri

### 1. Veritabanı Bağlantısı

Uygulamaya giriş yapılmadan önce SQL Server veritabanına erişilebilir olup olmadığı kontrol edilir.

### 2. Kullanıcı Giriş Sistemi

Personellerin kullanıcı adı ve şifre bilgileriyle sisteme giriş yapmasını sağlayan bir giriş ekranı bulunmaktadır.

### 3. Müşteri ve Randevu Yönetimi

Müşterilere ait kişisel bilgiler, seçilen hizmet, görevli personel, hizmet ücreti ve randevu tarihi gibi bilgiler kaydedilebilir.

### 4. Hizmet Yönetimi

Güzellik merkezinde sunulan hizmetlerin eklenmesi, listelenmesi, güncellenmesi ve silinmesi işlemleri gerçekleştirilebilir.

### 5. Personel Yönetimi

Personel bilgilerinin ve sisteme giriş için kullanılan kullanıcı bilgilerinin yönetilmesini sağlar.

## 🗄️ Veritabanı Yapısı

Proje, Microsoft SQL Server kullanılarak geliştirilmiştir. Veritabanı işlemleri ADO.NET aracılığıyla gerçekleştirilmektedir.

Uygulamada aşağıdaki veritabanı tablolarına başvurulmaktadır:

- `Tbl_Personeller`
- `Tbl_Islemler`

Müşteri ve randevu işlemleri SQL Server Stored Procedure yapısı üzerinden yürütülmektedir.

Kullanılan saklı yordamlar:

- `MusteriListesi`
- `MusteriEkle`
- `MusteriGuncelle`
- `PersonelListesi`
- `PersonelEkle`
- `PersonelGuncelle`
- `PersonelSil`
- `IslemListesi`
- `IslemEkle`
- `IslemGuncelle`
- `IslemSil`

**Not:** Uygulamanın ilgili işlemlerinin çalışabilmesi için gerekli veritabanı tablolarının ve saklı yordamların SQL Server üzerinde oluşturulmuş olması gerekmektedir.

## ⚙️ Kurulum ve Çalıştırma

1. Projeyi bilgisayarınıza klonlayın:

   ```bash
   git clone https://github.com/KULLANICI_ADI/GuzellikMerkeziDb.git
   ```

2. `GuzellikMerkeziDb.sln` dosyasını Visual Studio ile açın.

3. Bilgisayarınızda Microsoft SQL Server'ın kurulu ve çalışır durumda olduğundan emin olun.

4. Gerekli `GuzellikMerkeziDb` veritabanını oluşturun veya yedeğini geri yükleyin.

5. `App.config` dosyasındaki bağlantı dizesini kendi SQL Server sunucunuza göre düzenleyin:

   ```xml
   <connectionStrings>
       <add name="GuzellikMerkeziBaglantisi"
            connectionString="Data Source=SUNUCU_ADI;Initial Catalog=GuzellikMerkeziDb;Integrated Security=True;TrustServerCertificate=True"
            providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```

6. Gerekli tabloların ve Stored Procedure'lerin veritabanında bulunduğundan emin olun.

7. Projeyi Visual Studio üzerinden derleyerek çalıştırın.

## 🎯 Projenin Amacı

Bu proje; masaüstü uygulama geliştirme, ilişkisel veritabanı yönetimi, SQL Server entegrasyonu, CRUD işlemleri, Stored Procedure kullanımı ve Windows Forms arayüz tasarımı konularında pratik deneyim kazanmak amacıyla geliştirilmiştir.

Ayrıca masaüstü uygulamalarının ilişkisel veritabanlarıyla entegre edilerek gerçek işletme süreçlerinin yönetiminde nasıl kullanılabileceğini göstermektedir.

## 👩‍💻 Geliştirici

C#, Windows Forms ve Microsoft SQL Server teknolojileri kullanılarak geliştirilmiştir.
