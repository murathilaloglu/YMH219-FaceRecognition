# YMH219 - OpenCV ile Yüz Algılama ve Tanıma

Bu proje, **YMH 219 Nesne Tabanlı Programlama** dersi kapsamında geliştirilmiş, görüntü işleme ve yapay görme tekniklerini içeren bir Windows Forms uygulamasıdır. `OpenCvSharp4` kütüphanesi kullanılarak bilgisayar kamerasından veya harici resim dosyalarından yüz tespiti (Face Detection) yapılmakta ve yerel örnek sınıflar üzerinden yüz tanıma (Face Recognition) ile güven skoru hesaplanmaktadır.

---

## 🛡️ Kapsam ve Güvenlik Sınırı (Ethics & Privacy Policy)

> **ÖNEMLİ:** Bu çalışma yalnızca ders ve eğitim kapsamında yerel ve gönüllü örneklerle gerçekleştirilmiştir.
> * Kamuya açık alanlarda izinsiz kimlik takibi, gizli görüntü toplama veya kişileri uzaktan izlemeye yönelik hiçbir kötü amaçlı kod içermez.
> * Kamera görüntüsü yalnızca yerel RAM bellekte işlenir, ağ üzerinden hiçbir veri aktarılmaz.

---

## 👤 Öğrenci Bilgileri

* **Adı Soyadı:** Mustafa Murat Hilaloğlu
* **Öğrenci Numarası:** 240541025
* **Ders:** Nesne Tabanlı Programlama (YMH 219)

---

## 🛠️ Kullanılan Teknolojiler ve Kütüphaneler

* **Programlama Dili:** C# 12 / .NET 10.0 (Windows Forms)
* **Açık Kaynak Görüntü İşleme:** `OpenCvSharp4` (Sürüm 4.14+)
  * `OpenCvSharp4.Windows` (Yerel C++ OpenCV çalışma zamanı kütüphaneleri)
  * `OpenCvSharp4.Extensions` (`BitmapConverter` ile GDI+ ve OpenCV Mat entegrasyonu)
* **Yüz Algılama Modeli:** Haar Feature-based Cascade Classifier (`haarcascade_frontalface_default.xml`)

---

## 🌟 Uygulamanın Temel Özellikleri

1. **Haar Cascade ile Gerçek Zamanlı Yüz Tespiti:**
   * Önceden eğitilmiş XML modeli ile görüntüdeki yüz bölgeleri ölçekten bağımsız (`DetectMultiScale`) olarak tespit edilir.
   * Algılanan tüm yüzler dinamik yeşil sınırlayıcı kutu (Bounding Box) ile işaretlenir.

2. **Yerel Örnek Küme ile LBPH Yüz Tanıma:**
   * Yüz kırpmaları gri tonlamaya ve standart boyuta normalize edilir; LBPH histrogramları kayıtlı etiketli örneklerle karşılaştırılır.
   * Araç çubuğundaki **Yüz Örneği Ekle** düğmesi seçili (seçim yoksa ilk) algılanmış yüzü işler. Örnek için yerel/gönüllü bir etiket girilir.
   * Föydeki iki sınıf koşulunu karşılamak için en az iki farklı gönüllü/yerel kişi için ayrı etiketlerle örnek ekleyin. Aynı kişiden farklı ışık ve pozlarda birkaç örnek toplamak sınıfı güçlendirir.
   * Eşleşme uzaklığı kalibre edilmiş sabit bir güven değeri gibi sunulmaz; benzerlikten türetilen yaklaşık bir skor gösterilir. Eşiğin üzerindeki yüzler **Bilinmeyen** kalır.
   * Etiketli eğitim örnekleri ve `labels.csv`, uygulama çıktı klasöründeki `FaceSamples/` içinde tutulur ve sonraki açılışta yüklenir. Bu kişisel veriler `.gitignore` ile Git dışında tutulur.

3. **Çoklu Kaynak Desteği:**
   * **Kamera Akışı:** `VideoCapture` sınıfı ile 30 FPS akıcı canlı web kamerası akışı.
   * **Görüntü Dosyası Yükleme:** Bilgisayardan `.jpg`, `.png`, `.bmp` formatlarında resim seçilerek tekli veya çoklu yüz analizi yapılabilir.

4. **Yüz Kırpmalarını Kaydetme (Face Gallery Export):**
   * İsteğe bağlı **Yüzleri Kaydet** servisi algılanan kırpmaları `DetectedFaces/` içine kaydedebilir; örnek ekleme akışı eğitim örneğini ayrıca `FaceSamples/` içine yazar.

5. **Hata Yönetimi ve Güvenilirlik:**
   * Kamera aygıtı bulunamadığında veya meşgul olduğunda, ya da Haar Cascade model dosyası eksik olduğunda uygulama çökmez; kullanıcıya açıklayıcı bildirim gösterir.

---

## 📸 Ekran Görüntüleri

### 1. Canlı Kamera Akışında Yüz Tespiti ve Tanıma
![Kamera Akışı](screenshots/screenshot1_camera_detection.png)

### 2. Yüklenen Resim Dosyasında Çoklu Yüz Analizi
![Resim Analizi](screenshots/screenshot2_image_analysis.png)

---

## 🚀 Kurulum ve Çalıştırma Adımları

### Gereksinimler:
* Windows 10/11
* .NET SDK (8.0, 9.0 veya 10.0) ya da Visual Studio 2022+
* Web kamerası (Canlı akış testi için) veya herhangi bir insan yüzü içeren fotoğraf

### Terminalden Çalıştırma:
```bash
# Proje dizinine gidin
cd YMH219-FaceRecognition

# Projeyi derleyin ve çalıştırın
dotnet run
```

### Visual Studio ile Çalıştırma:
1. `YMH219-FaceRecognition.csproj` dosyasını Visual Studio ile açın.
2. `F5` tuşuna basarak başlatın.
3. **"Kamera Başlat"** butonuna basarak kameranızı açabilir veya **"Görüntü Dosyası Seç"** butonuyla bir fotoğraf seçerek yüz tespiti yaptırabilirsiniz.
4. İlk tanıma kümesini oluşturmak için algılanan yüzü listeden seçin ve **Yüz Örneği Ekle** düğmesine basıp gönüllünün etiketini girin. Farklı gönüllüler için tekrarlayın; uygulama örnekleri yerel `FaceSamples/` klasöründe saklar.
5. Föyde istenen iki sınıf için en az iki farklı gönüllü/yerel kişiden, ayrı etiketlerle örnek ekleyin. Aynı kişiden farklı ışık ve pozlarda birden fazla görüntü toplamak eşleşmeyi geliştirir.

---

## 📝 Bilinen Sınırlamalar

* Haar Cascade algoritması doğrudan ön yüze (frontal face) duyarlıdır; aşırı profilden veya karanlık ortamlarda yüz tespit başarımı düşebilir.
* LBPH küçük, kontrollü ve benzer koşullarda çekilmiş yerel örnekler için temel bir sınıf içi demodur. Bir etiketten çeşitli ışık/poz koşullarında birden fazla örnek ekleyin; gerçek kimlik doğrulama veya güvenlik kullanımı için tasarlanmamıştır.
* Kamera çözünürlüğü varsayılan olarak 640x480 piksel ayarlanmıştır.
