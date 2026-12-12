# 🐱 ai-projects-masaustu-kedi

**Simit**, [Taşınma Günleri](https://hqpe.github.io/ai-projects-tasinma-gunleri/) oyunundaki turuncu kedi, artık masaüstünde. Görev çubuğunun ve açık pencerelerin üstünde dolaşıyor, pencerelere zıplıyor, uyuyor, sevince mırlıyor ve uzun süre ekran başında kalınca mola vermeni hatırlatıyor.

Kurulum gerektirmez: Windows'ta hazır gelen PowerShell ve .NET ile çalışır. Bahçe arkadaşı: [Saksı](https://github.com/HQPE/ai-projects-masaustu-bitki).

![Simit](docs/simit.png)

<sub>Görsel temsilidir: Simit'in hâlleri, gerçek çizimleriyle tek karede.</sub>

## ⚡ Kullanım

**`Simit.vbs`** dosyasına çift tıkla. Simit görev çubuğunun üstünde belirir, sağ altta da küçük bir kedi simgesi çıkar.

- Kapatmak için simgeye sağ tıklayıp **Çıkış**'ı seç.
- `Simit.vbs`'yi tekrar açarsan açık olan Simit kapanır, yenisi başlar.

> `Simit.bat` de aynı işi yapar ama bir an konsol penceresi açar. Windows Terminal varsayılan konsolsa boş pencere kalabildiği için `Simit.vbs` önerilir.

## 🐾 Neler yapar?

| | |
|---|---|
| **Gezinir** | Görev çubuğunun ve pencerelerin üst kenarında yürür, oturur, patisini yalar, göz kırpar |
| **Zıplar** | Yakındaki pencerelerin üstüne zıplar. Pencereyi taşırsan onunla gider, kapatırsan aşağı düşer |
| **Kovalar** | Ara sıra fare imlecinin peşine takılır |
| **Uyur** | Bilgisayarı kullanmadığında ya da gece geç saatte kıvrılıp uyur |
| **Konuşur** | Arada bir konuşma balonuyla laf atar; gece 1'den sonra hâlâ bilgisayardaysan uyumanı söyler |
| **Sevilir** | Tıklayınca mırlar, üstünde kalpler çıkar. Sürükleyip istediğin yere bırakabilirsin |
| **Mola hatırlatır** | Belirlediğin süre boyunca (varsayılan 50 dk) aralıksız ekran başındaysan miyavlayıp mola vermeni söyler. 5 dakika uzaklaşırsan mola vermiş sayılırsın |
| **Oyunda kaybolur** | Tam ekran bir oyun veya video açılınca gizlenir, çıkınca geri gelir |

## ⚙️ Menü (sağ alttaki simge)

- Simit'i yanına çağır (simgeye sol tık da çağırır), uyut
- Mola hatırlatıcı: aç/kapat, aralık (30 / 45 / 50 / 60 / 90 dk)
- Boyut: küçük, orta, büyük, çok büyük
- Konuşma ve sesleri aç/kapat
- Windows açılınca otomatik başlat

Ayarlar `%APPDATA%\SimitMasaustu\ayarlar.txt` dosyasında saklanır.

## 🧠 Nasıl çalışır?

- `Simit.cs`, Windows'ta hazır gelen C# derleyicisiyle `simit.ps1` tarafından açılışta derlenir.
- Kedi, arka planı şeffaf, her zaman üstte duran ve odak çalmayan küçük bir penceredir. Sadece kedinin pikselleri tıklanabilir.
- Açık pencereler saniyede birkaç kez taranır. Görünür üst kenarlar zemin sayılır; büyütülmüş, tam ekran ve görünmez pencereler yok sayılır.
- Çizimler ve sesler (mırlama, miyavlama) dosya kullanmadan kodla üretilir.
- Bir sorun olursa ayrıntılar `simit-hata.log` dosyasına yazılır.

## Lisans

MIT
