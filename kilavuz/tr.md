# Technoscope Tools · Kullanım kılavuzu {#baslangic}

Windows 10 ve 11 · by Kamil Özgen · Technoscope

Yayın ve IP ağ mühendisleri için saha araçları. iPhone uygulaması **Technoscope Tools** ile aynı hesapları yapar. Hesaplayıcılar internetsiz çalışır; ağ araçları bilgisayarın bağlı olduğu ağı kullanır.

- Araçlar soldaki listededir. Program, en son açık bıraktığınız araçla açılır.
- Başlıktaki **?** düğmesi ya da **F1** bu kılavuzu açık olan aracın bölümünde açar.
- Sonuç kutusundaki değeri fareyle seçip **Ctrl+C** ile kopyalayabilirsiniz.
- Girdiğiniz değerler hatırlanır; programı kapatıp açınca kaldığınız yerden devam edersiniz.

## Kurulum {#kurulum}

1. GitHub'daki **Releases** sayfasından ya da technoscopetv.com'dan son `Technoscope_Tools_vX.Y.zip` dosyasını indirin.
2. Zip'i bir klasöre açın ve exe'ye çift tıklayın. Kurulum ve yönetici izni gerekmez.
3. Program imzasız olduğu için Windows "bilinmeyen yayıncı" uyarısı verebilir: **Ek bilgi → Yine de çalıştır**.

> Ayarlar ve girdiğiniz değerler `%AppData%\Technoscope\TechnoscopeTools.txt` dosyasında saklanır.

## Alt Ağ / IP {#subnet}

Bir IP adresi ve alt ağdan ağ bilgilerini hesaplar.

1. **IP adresini** yazın (ör. `192.168.10.25`).
2. **Alt ağ** listesinden öneki seçin. Listede her seçenek maskesi ve host sayısıyla yazılıdır: `/24 · 255.255.255.0 · 254 host`.
3. Kısa yol: IP alanına `10.0.0.5/16` ya da `10.0.0.5 255.255.0.0` yazarsanız önek kendiliğinden seçilir.

**Sonuçlar:** ağ adresi, maske, wildcard (ACL'ler için), broadcast, ilk ve son host, kullanılabilir host sayısı ve adres türü (özel, genel, link-local, CGNAT, multicast).

- **/31** iki uçlu bağlantılar içindir; iki adres de kullanılır. **/32** tek bir cihazdır.
- **Multicast adreslerde** (224.0.0.0–239.255.255.255) adresin **Ethernet MAC karşılığı** da gösterilir (`01:00:5E:…`). IP'nin sadece son 23 biti MAC'e geçtiği için `239.1.1.1` ile `239.129.1.1` aynı MAC'i kullanır; switch'te IGMP snooping varken bu çakışmalara dikkat edin.
- 239.x.x.x yerel kapsam (admin-scoped), 232.x.x.x SSM aralığıdır.

Sık kullanılan önekler:

| Önek | Maske | Host |
|---|---|---|
| /16 | 255.255.0.0 | 65.534 |
| /22 | 255.255.252.0 | 1.022 |
| /23 | 255.255.254.0 | 510 |
| /24 | 255.255.255.0 | 254 |
| /25 | 255.255.255.128 | 126 |
| /26 | 255.255.255.192 | 62 |
| /27 | 255.255.255.224 | 30 |
| /28 | 255.255.255.240 | 14 |
| /30 | 255.255.255.252 | 2 |

## ST 2110-20 Video {#video}

Sıkıştırmasız ST 2110-20 video akışının bant genişliğini hesaplar.

1. **Çözünürlük**, **kare hızı** ve **örnekleme** seçin (ör. 1920×1080, 50p, 4:2:2 10-bit).
2. Sonuçlar dört katmanda verilir: aktif video (yük), IP katmanı, Ethernet (L2) ve hat üzerinde (preamble ve IFG dahil).
3. **Paket/kare** ve **paket/s** switch ve NIC yükü için fikir verir.
4. **Bağlantıya sığan akış**, 10/25/100 GbE bir bağlantıya kaç akışın sığacağını hat hızına göre gösterir.

- ST 2110-20 sadece **aktif görüntüyü** taşır; SDI'daki blanking taşınmaz.
- Geçmeli formatlarda (50i, 59.94i) bant genişliği aynı çözünürlüğün yarım kare hızlı progresifine eşittir.
- Paket başına yaklaşık 1200 bayt yük ve IP/UDP/RTP/RFC 4175 başlıkları varsayılır. Gerçek değer cihazın paketleme ayarına göre birkaç yüzde değişebilir.

Örnek: 1080p50 4:2:2 10-bit → aktif video 2,074 Gb/s, hat üzerinde ≈ 2,22 Gb/s; 10 GbE'ye 4 akış sığar.

## ST 2110-30 / AES67 Ses {#audio}

Ses akışının paket boyutunu ve bant genişliğini hesaplar.

1. **Kanal sayısı**, **örnekleme hızı**, **bit derinliği** ve **paket süresi** seçin.
2. Sonuçlar: paket başına örnek, yük boyutu, paket/s ve dört katmanda bant genişliği.

- **AES67 varsayılanı:** 48 kHz, 24 bit, 1 ms (48 örnek/paket).
- ST 2110-30'da sık kullanılanlar 1 ms ve 125 µs'dir. Paket süresi kısaldıkça gecikme azalır ama paket sayısı artar.
- **MTU uyarısı:** yük 1500 baytlık pakete sığmıyorsa çıkar. Örnek: 1 ms'de 24 bit 64 kanal sığmaz; kanal sayısını ya da paket süresini düşürün.
- Dante akışları da benzer hesaplanır; Dante unicast akışları en fazla 4 kanal taşır.

## Timecode {#timecode}

Timecode toplar, çıkarır ve kareye çevirir.

1. **Kare hızını** seçin: 23.976, 24, 25, 29.97 DF/NDF, 30, 50, 59.94 DF/NDF, 60.
2. **A** ve **B** alanlarına timecode yazın: `01:00:00:00` ya da kısaca 8 rakam `01000000`.
3. **+** ya da **−** seçin. Sonuç timecode, kare sayısı ve gerçek süre olarak verilir.
4. **Kareden timecode'a** bölümünde kare sayısı girip timecode'a çevirebilirsiniz.

- **Drop-frame (DF):** 29.97 ve 59.94'te gerçek zamanla uyum için her dakika başında (10'un katları hariç) 2 (59.94'te 4) kare numarası atlanır. DF gösteriminde son ayraç `;` olur. Atlanan bir kare numarası (ör. `00:01:00;00`) geçersiz sayılır.
- **Gerçek süre**, kare sayısının gerçek kare hızına bölünmesidir. 23.976 ve 29.97 NDF'de timecode süresi gerçek süreden biraz uzundur.
- Sonuç 24 saatin üstüne çıkarsa ya da eksiye düşerse timecode gün içinde sarmalanır (ör. `00:00:00:00 − 1 kare = 23:59:59:24`).

## Referans Fazı (Genlock) {#refphase}

Bir zaman kaydırmasını (ms ya da µs), cihazların referans (genlock) girişinde ayarlanan **satır + µs** ve **satır + piksel** değerlerine çevirir. OB van ve stüdyolarda kaynak, mikser ve çıkış zamanlamasını kademelendirirken kullanılır.

### Nasıl çalışır? {#refphase-mantik}

Referans sinyalinin bir satırı belirli bir sürede çizilir. Gecikme bu satır süresine bölünür: tam kısım **satır**, kalan kısım **µs** ya da **piksel** olur.

- Black Burst 625/50'de bir satır **64 µs**'dir. 1 ms = 1000 / 64 = 15,625 satır → **15 satır + 40 µs**.
- Piksel, satırın toplam örnek sayısına (piksel saatine) göre hesaplanır. BB 625'te bir satır 864 örnektir; 40 µs = 540 piksel.

### Kullanım {#refphase-kullanim}

1. **Referans / format** seçin: cihazın referans girişine bağlı sinyal ya da cihazın ayarladığı format (BB 625/50, BB 525/59.94, 720p, 1080i, 1080p, 2160p).
2. **Gecikme** yazın ve birimi seçin (**ms** ya da **µs**). Eksi değer öne alınmış (erken) zamanlama demektir. Virgül de kabul edilir: `-0,5`.
3. Sonuçları okuyun:
   - **Satır + µs:** ör. `−15 L / −40.000 µs`
   - **Satır + piksel:** ör. `−15 L / −540 P`
   - **Alternatif yazım:** bir satır daha ileri gidilip kalan ters işaretli pikselle telafi edilir: `−16 L / +324 P`. İkisi aynı zamandır; cihazınız hangisini istiyorsa onu kullanın. Bazı cihazlar satırı eksi, pikseli artı ister.
   - **Pozitif eşdeğer:** sadece pozitif değer kabul eden cihazlar için gecikmenin kare içindeki karşılığı. 625/50'de bir kare 40 ms'dir; −1 ms = +39 ms = `+609 L / +324 P`.

### Örnekler {#refphase-ornek}

| Format | Gecikme | Satır + µs | Satır + piksel | Alternatif |
|---|---|---|---|---|
| BB 625/50 | −1 ms | −15 L / −40 µs | −15 L / −540 P | −16 L / +324 P |
| BB 625/50 | −0,5 ms | −7 L / −52 µs | −7 L / −702 P | −8 L / +162 P |
| BB 625/50 | +1 ms | +15 L / +40 µs | +15 L / +540 P | +16 L / −324 P |
| 1080i50 | −1 ms | −28 L / −4,444 µs | −28 L / −330 P | −29 L / +2310 P |
| 1080p50 | −1 ms | −56 L / −4,444 µs | −56 L / −660 P | −57 L / +1980 P |

### Piksel ofseti (cihaz) {#refphase-ofset}

Bazı cihazlar aynı zamanı birkaç piksel farklı gösterir (ör. 1080i50'de −1 ms için hesap −330 P derken cihaz −335 P yazar). Bu fark 0,1 µs'nin altındadır ve cihazın kendi iç ofsetinden gelir. **Piksel ofseti** ile bu farkı eşitleyebilirsiniz; ofset piksel sonuçlarına ve ters hesaba uygulanır.

### Seviyelerim {#refphase-seviye}

Kendi zamanlama kademelerinizi kaydedin (ör. Kaynaklar −1 ms, Mikser −0,5 ms, Çıkış 0 ms). Gecikmeyi yazın, seviye adını girin, **Mevcut gecikmeyle ekle**'ye basın. Kayıtlı bir seviyeye çift tıklayınca gecikme o değere ayarlanır; silmek için seçip **Sil**'e basın.

### Ters hesap {#refphase-ters}

**Satır / pikselden zamana** bölümünde cihazda gördüğünüz satır ve piksel değerini yazın; karşılığı ms ve µs olarak verilir. Bir cihazdaki ayarı başka formatlı bir cihaza taşırken işe yarar: önce zamana çevirin, sonra formatı değiştirip yeni satır/pikseli okuyun.

### Format bilgisi {#refphase-format}

| Format | Satır süresi | Piksel/satır |
|---|---|---|
| BB 625/50 | 64,000 µs | 864 |
| BB 525/59.94 | 63,556 µs | 858 |
| 720p50 | 26,667 µs | 1980 |
| 720p59.94 | 22,244 µs | 1650 |
| 1080i50 | 35,556 µs | 2640 |
| 1080i59.94 | 29,659 µs | 2200 |
| 1080p50 | 17,778 µs | 2640 |
| 1080p59.94 | 14,830 µs | 2200 |
| 2160p50 | 8,889 µs | 5280 |
| 2160p59.94 | 7,415 µs | 4400 |

> Hangi işaretin "erken" hangisinin "geç" olduğu cihazdan cihaza değişebilir. Program girdiğiniz işareti korur; cihazın kılavuzundaki yöne göre kullanın.

## NTP Kontrol {#ntp}

Bir NTP sunucusuna sorgu atar ve bu bilgisayarın saatiyle karşılaştırır.

1. **Sunucu** alanına adres yazın (ör. `pool.ntp.org`, `192.168.1.10`) ve **Sorgula**'ya basın.
2. Sonuçlar: saat farkı, gidiş-dönüş gecikmesi, stratum, referans, sunucu saati, artık saniye, kök gecikmesi ve dağılımı.

- **Pozitif fark:** sunucu saati bu bilgisayardan ileride. Bu bilgisayarın saati yanlışsa her sunucuda aynı fark görünür.
- Renkli durum satırı: yeşil < 10 ms, turuncu 10–100 ms, kırmızı > 100 ms.
- **Stratum 16 / leap 3:** sunucu senkronize değil. **Stratum 0:** sunucu isteği reddetti (Kiss-o'-Death, kod referans alanında).
- Technoscope NTP Server'ı test etmek için onun çalıştığı bilgisayarın IP adresini yazın.

## DNS Sorgu {#dns}

Bir adı ya da IP'yi DNS'te sorgular.

1. **DNS sunucusu** alanına IP yazın (ör. Technoscope DNS Server'ın adresi). Boş bırakılırsa Windows'un çözümleyicisi kullanılır; bu durumda sadece A, AAAA ve PTR sorgulanabilir.
2. **Ad veya IP** yazın, **kayıt türünü** seçin, **Sorgula**'ya basın.

- **PTR** seçip IPv4 adresi yazarsanız ters ad (`…in-addr.arpa`) otomatik oluşturulur.
- Sonuçlar: yanıt kodu (NOERROR, NXDOMAIN, SERVFAIL, REFUSED…), yanıt süresi, yetkili yanıt (AA) ve kayıtlar (TTL ile).
- **SRV** kayıtları NMOS registry keşfini (`_nmos-register._tcp`) kontrol etmek için kullanılabilir.

## Ping {#ping}

Bir cihaza ICMP echo gönderir.

1. **Hedef** IP ya da ad yazın, **sayıyı** seçin, **Başlat**'a basın. **Durdur** ile kesebilirsiniz.
2. Her yanıt satır satır görünür; sonunda gönderilen, alınan, kayıp oranı ve min / ort / maks süre verilir.

- IPv4 ve IPv6 hedefler desteklenir; yönetici izni gerekmez. Her satırda yanıt süresi ve TTL görünür.
- Bazı cihazlar ve güvenlik duvarları ping'e cevap vermez; cevap yoksa cihaz kapalı demek değildir. Port Testi ile de deneyin.

## Port Testi {#port}

Bir cihazın TCP portunun açık olup olmadığını test eder.

1. **Hedef** ve **port** yazın ya da **sık kullanılan portlar** listesinden seçin (HTTP, HTTPS, SSH, RTSP, RTMP, NDI, vMix, Companion, Ember+, PJLink…).
2. **Test et**'e basın.

- **Açık:** bağlantı kuruldu, bağlantı süresi gösterilir.
- **Kapalı:** cihaz bağlantıyı reddetti; cihaz açık ama o portta servis yok.
- **Yanıt yok:** cihaz kapalı, ulaşılamıyor ya da güvenlik duvarı portu sessizce engelliyor.
- Sadece TCP test edilebilir; UDP portları (ör. PTP, NTP) bu yolla test edilemez.

## Klasörlerim {#klasor}

Sık açtığınız klasörleri görev çubuğundan tek tıkla açın.

1. Sol menüden **Klasörlerim**'i açın.
2. **Gözat…** ile klasör seçin, yolu yazıp **Ekle**'ye basın ya da klasörü listeye sürükleyin.
3. Görev çubuğundaki program simgesine **sağ tıklayın** ve klasörün adını seçin.

- Program kapalıyken de kullanmak için simgeye sağ tıklayıp **Görev çubuğuna sabitle**'yi seçin.
- **▲ / ▼** sırayı değiştirir, **Kaldır** klasörü listeden çıkarır (klasörün kendisine dokunmaz).
- Ağ klasörleri de eklenebilir (\\\\sunucu\\paylaşım).
- Güncellemeden sonra exe adı değiştiği için sabitlenmiş simgeyi kaldırıp yeniden sabitleyin.

## Dil ve tema {#ayarlar}

- **Dil:** başlıktaki listeden Türkçe, English ya da Deutsch.
- **Tema:** başlıktaki ☾ / ☀ düğmesi koyu ve açık tema arasında geçiş yapar. İlk açılışta Windows'un temasına uyulur.

## Güncelleme {#guncelleme}

Program açılışta internetten yeni sürüm olup olmadığına bir kez bakar. İnternet yoksa hiçbir şey göstermez.

- Yeni sürüm varsa başlıkta "by Kamil Özgen · Technoscope" yazısının yerinde sarı bir bağlantı çıkar: **Yeni sürüm vX.Y hazır · Güncelle**.
- Bağlantıya basınca program onay ister. **Evet** derseniz yeni sürümü indirir, aynı klasöre koyar, yeni sürümü açar ve eski exe'yi siler.
- Program kendiliğinden hiçbir şey kurmaz. Siz basmadıkça bir şey değişmez.
- Ping çalışıyorsa önce durdurun.
- Ayarlarınız korunur.
- Program yazılamayan bir klasördeyse sürüm sayfası tarayıcıda açılır; yeni zip'i oradan indirin.
- Masaüstü kısayolu eski exe'yi gösteriyorsa yeni exe için kısayolu yeniden oluşturun (dosya adında sürüm numarası var).

## İletişim {#iletisim}

Soru ve öneriler için programdaki **İletişim** bağlantısı ya da info@technoscopetv.com. Yeni sürümler: [github.com/Technoscope-Tv/technoscope-tools-windows](https://github.com/Technoscope-Tv/technoscope-tools-windows). Videolar: [YouTube @Technoscope_Tv](https://www.youtube.com/@Technoscope_Tv).
