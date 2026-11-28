# YMH219 - Flappy Bird

Nesne Tabanlı Programlama (YMH 219) dersi için C# ve Windows Forms ile geliştirilmiş Flappy Bird benzeri bir masaüstü oyunudur. Oyuncu kuşu klavye ile zıplatarak borulara ve zemine çarpmadan ilerlemeye çalışır.

## Kullanılan Teknolojiler
- C# / .NET 10
- Windows Forms
- Visual Studio
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma
1. Depoyu klonlayın: `git clone https://github.com/nisaeltekin/YMH219-FlappyBird.git`
2. `YMH219-FlappyBird.slnx` dosyasını Visual Studio ile açın.
3. Üst menüden **Derle > Çözümü Derle** seçin.
4. **F5** tuşuna basarak (veya yeşil ▶ düğmesiyle) oyunu başlatın.

## Kontroller
- **SPACE** veya **Yukarı Ok**: Kuşu zıplatır (ana menüde oyunu başlatır)
- **OYNA / YENİ OYUN / ANA MENÜ**: Fare ile tıklanabilen düğmeler

## Temel Özellikler
- Timer ile çalışan oyun döngüsü ve yer çekimi etkisi
- Sağdan sola hareket eden iki boru çifti; ekrandan çıkan borular rastgele yükseklikte yeniden konumlandırılır
- Boru, zemin ve tavan için çarpışma kontrolü
- Geçilen her boru için skor artışı; her 5 puanda seviye ve hız artışı
- En yüksek skorun (rekor) `highscore.txt` dosyasında saklanması
- Ana menü, Game Over skor tablosu, Yeni Oyun ve Ana Menü düğmeleri
- Kuşun hızına göre eğilmesi ve ana menüde süzülme animasyonu
- Kayan zemin ve kodla çizilen borular
- Resim dosyası bulunamazsa veya okunamazsa uygulamanın çökmeden kullanıcıyı uyarması

## Sınıf Yapısı
| Sınıf | Görevi |
|---|---|
| `Bird` | Kuşun hızı, zıplaması, yer çekimi ve çizimi |
| `Pipe` | Bir boru çiftinin hareketi, yeniden konumlanması, çarpışması ve çizimi |
| `GameState` | Skor, seviye, hız, rekor ve oyun durumu (kapsülleme ile) |
| `Ground` | Kayan zeminin çizimi |
| `OutlineLabel` | `Label` sınıfından türetilmiş kenarlıklı yazı kontrolü (kalıtım) |
| `GameAssets` | Resim dosyalarının hata kontrolüyle yüklenmesi |
| `Form1` | Arayüz, olaylar (KeyDown, Timer.Tick, Click) ve oyun döngüsü |

## Ekran Görüntüleri

### Ana Menü
![Ana Menü](screenshots/ana-menu.png)

### Oyun
![Oyun](screenshots/oyun.png)

### Game Over
![Game Over](screenshots/game-over.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Ses efekti bulunmamaktadır.
- Çarpışma kontrolü dikdörtgen alanlarla yapılmaktadır.
- Windows Forms'ta saydamlık tam desteklenmediği için kuş boruya çarptığı anda kenarlarında küçük görüntü hataları oluşabilir.
- Görsel kaynakları: Arka plan ve kuş görselleri internetten alınmıştır.

## Öğrenci Bilgileri
- **Ad Soyad:** Nisanur Eltekin
- **Öğrenci No:** 250541100