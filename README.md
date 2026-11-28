# YMH219 - Not Defteri Uygulaması

Notları bilgisayarda kalıcı olarak saklayan, C# ve Windows Forms ile geliştirilmiş bir not defteri uygulamasıdır. Uygulama kapatılıp açılsa bile notlar korunur.

## Kullanılan Teknolojiler

- C# ve .NET 10 (net10.0-windows)
- Windows Forms
- System.Text.Json (notların JSON olarak serileştirilmesi)
- System.IO (dosya okuma ve yazma)

## Kurulum ve Çalıştırma

1. Repoyu klonla:
   ```bash
   git clone https://github.com/esmanuryilmaz3012/YMH219-NotepadApp.git
   ```
2. `YMH219-NotepadApp.sln` dosyasını Visual Studio 2022 (veya .NET 10 SDK destekli bir sürüm) ile aç.
3. **Ctrl + Shift + B** ile projeyi derle.
4. **F5** ile uygulamayı çalıştır.

Not: Notlar `notlar.json` dosyasında, uygulamanın çalıştığı klasörde saklanır.

## Temel Özellikler

- **Ekle:** Başlık ve içerik girerek yeni not oluşturur. Başlık boş bırakılamaz.
- **Listeleme:** Notlar sol taraftaki listede görünür.
- **Düzenleme:** Listeden bir nota tıklanınca içerik kutularına yüklenir. Değişiklikler **Güncelle** ile kaydedilir.
- **Silme:** Seçili notu listeden ve kayıttan siler.
- **Metin Aktar:** Seçili notu `.txt` dosyası olarak dışa aktarır.
- **Otomatik kaydetme:** Ekle, Güncelle ve Sil işlemlerinden sonra notlar dosyaya yazılır.
- **Hızlı açılış:** Uygulama açıldığında önceki notlar otomatik yüklenir.
- **Hata yönetimi:** Notlar dosyası bozuksa veya okunamazsa kullanıcıya hata mesajı gösterilir, program çökmez.

## Ekran Görüntüleri

![Ana ekran](screenshots/01-güncelle.png)

![Not seçimi](screenshots/02-notlarım-ekle.png)

![Metin olarak dışa aktarma](screenshots/03-metin-aktar.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Aynı başlıkla birden fazla not eklenebiliyor.
- Metin Aktar işlevi tek yönlüdür, `.txt` dosyası uygulamaya geri yüklenmez.
- Tarih bilgisi (oluşturma ve düzenleme) kayıtta tutuluyor ancak arayüzde gösterilmiyor.
- Arama, filtreleme ve kategori desteği bulunmuyor (isteğe bağlı geliştirmeler).
- Zengin metin (RichTextBox) desteği bulunmuyor.

---------

- **Öğrenci:** Esmanur Yılmaz - 250541033
