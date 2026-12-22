# BSM317 Sunum ve Rapor Planı

> Süre bilgisi PDF'te yok. Aşağıdaki süreler **toplam 20 dk** varsayımıyla yazıldı (15 dk sunum + 5 dk soru). Hoca farklı süre söylerse oranları koruyup güncelleyin.

> [!IMPORTANT]
> Ödev kuralı: AI **uygulamalar (kod)** için serbest, **rapor metni için serbest değil**. Rapor metnini ve görsellerini kendi cümlelerinizle yazın. Gruplar arası materyal alışverişi yasak. Bu dosya sadece iskelet ve kontrol listesidir, hazır rapor metni değildir.

## 1. Sunum akışı (toplam 15 dk + 5 dk soru)

| Sıra | Kişi | Konu | Süre | Canlı demo |
|---|---|---|---|---|
| 1 | Muhammed | Giriş, mimari (127.0.0.x ağı), repo yapısı, Host/StaticHost, sonra HTTPServer | 4 dk | `www.ex` tarayıcıda, 404, `HEAD`, telnet ile 400 |
| 2 | Kerem | DNSServer | 3 dk | `nslookup -q=A www.ex 127.0.0.3`, `-q=NS ex`, PTR için NXDOMAIN |
| 3 | Huzeyfe | TELNETServer | 3 dk | `telnet 127.0.0.1`, `show ip`, `echo`, `exit` |
| 4 | Yusuf | DHCPServer + DynamicHost | 3,5 dk | `dhcp`, `show leases`, `renew`, `release` |
| 5 | Will Smith | LogServer + LoggerHost | 2,5 dk | `log mesaj`, `show logs` |
| 6 | Hepsi | Sonuç, karşılaşılan sorunlar | 1 dk | – |
| – | Hepsi | Soru-cevap (hoca herkese kendi kodunu sorar) | 5 dk | – |

Sıra, demoların birbirine bağlanması için seçildi: HTTP, DNS ile `www.ex` adını çözdürerek açılır. Bu yüzden DNS ve HTTP yan yana anlatılabilir.

### Demo öncesi kurulum (sunumdan önce deneyin)
1. `csc /langversion:5 /out:X.exe X.cs` ile 7 uygulamayı derleyin (tek bilgisayarda hepsi 127.0.0.x ile çalışır).
2. Wi-Fi/Ethernet DNS'ini `127.0.0.3` yapın (tarayıcıdan `www.ex` için). Sunumdan sonra geri alın.
3. Port 80, 53, 67 için yönetici olarak (Run as administrator) çalıştırın.
4. Her uygulama ayrı cmd penceresinde, sıra: LogServer, DNSServer, HTTPServer, TELNETServer, DHCPServer.
5. Yedek: Demo çalışmazsa ekran görüntüleri slaytta hazır olsun.

## 2. Her kişi için sunum slaytı ve soru listesi

Her kişi 3-4 slayt hazırlar: (1) görev ve varsayılan değerler, (2) paket/mesaj yapısı, (3) kodun hangi satırı, (4) demo ekranı.

**Hocanın PDF'te açıkça sorduğu şey:** "Pakete ait satırı ve bir alanın değerinin verildiği satırı göster. Varsayılan değerler neler, hangisi argümanla / conf ile değişir?" Herkes bunu kendi kodunda **satır numarasıyla** gösterebilmeli.

| Kişi | Mutlaka bilmesi gerekenler |
|---|---|
| Muhammed (HTTP) | İstek satırı `Handle()` içinde `Split(' ')` ile parse edilir; durum satırı/başlıklar `Send()` içindedir; GET ve HEAD farkı; 400/404/200 ne zaman; varsayılan 127.0.0.4:80, conf anahtarları `ip port root index`; neden `Connection: close` |
| Kerem (DNS) | Header 12 byte (ID, Flags, QDCOUNT, ANCOUNT...); QNAME etiket formatı; sıkıştırma pointer'ı (0xC00C); A=1, NS=2, PTR=12; NXDOMAIN=RCODE 3; Additional section; `nslookup` "UnKnown" sorunu (PTR kaydı yoksa çıkar, ters kayıt `3.0.0.127.in-addr.arpa` eklenerek giderilir) |
| Huzeyfe (TELNET) | IAC=255, WILL/WONT/DO/DONT (251-254), ECHO=1; sunucunun ECHO'yu nasıl yaptığı; satır sonu CRLF; prompt ne zaman gönderilir; olay logları |
| Yusuf (DHCP) | DORA (Discover, Offer, Request, Ack); BOOTP başlığı (op, htype, hlen, xid, ciaddr, yiaddr, chaddr); magic cookie `0x63825363`; option 53, 51, 54, 1, 3; havuz 127.0.0.100–150; port 67/68 ve localhost kısıtı (broadcast yok, unicast/farklı port ile aşılır); renew ve release |
| Will Smith (Log) | UDP bağlantısız, ack yok, kayıp log tekrar gönderilmez; LoggerHost olayları (start, her komut, exit) göndermesi; `max_logs` FIFO; zaman damgası ve kaynak IP nereden geliyor |

## 3. Rapor PDF'i (`BSM317_Proje_Raporu.pdf`)

### Zorunlu başlıklar (hocanın sırasıyla)
1. Proje Tanıtımı ve Sistem Mimarisi (ağ şeması + uygulamalar arası iletişim okları)
2. Uygulamaların Gerçekleştirilmesi (her uygulama: görev, hizmet, desteklenen / desteklenmeyen özellik)
3. Protokol İşleyişi (paket/mesaj yapıları, önemli alanlar)
4. Testler ve Sonuçlar (komutlar + **ekran görüntüleri**)
5. Sonuç ve Değerlendirme (sorunlar, çözümler, yapılamayanlar)
6. Ekler: kaynak kodlar ve conf dosyaları **ayrı ayrı** belirtilir (7 `.cs` + 6 `.conf`)

### Bölüm sorumluları
| Bölüm | Yazan |
|---|---|
| 1. Mimari + Sonuç | Muhammed |
| 2-3-4: HTTP | Muhammed |
| 2-3-4: DNS | Kerem |
| 2-3-4: TELNET | Huzeyfe |
| 2-3-4: DHCP + DynamicHost | Yusuf |
| 2-3-4: Log | Will Smith |

Her kişi kendi bölümünü kendi dosyasına yazar (`rapor/isim.docx` gibi), Muhammed birleştirip PDF yapar.

### Tasarım kuralları
- **Sayfa:** A4, kenar boşluğu 2,5 cm, 11 pt Calibri/Times, satır aralığı 1,15.
- **Kapak:** Bartın Üniversitesi, Mühendislik Mimarlık ve Tasarım Fakültesi, Bilgisayar Mühendisliği, BSM317 Bilgisayar Ağları, Dr. Öğr. Üyesi Murat Uysal, 2026/2027 Güz, grup üyeleri (ad, soyad, numara), tarih.
- **Yapı:** İçindekiler, numaralı başlıklar (1., 1.1), sayfa numarası, şekil/tablo numaraları ve başlıkları.
- **Renk:** Başlıklar tek ana renk (lacivert), kod blokları açık gri zemin + monospace (Consolas 9 pt).
- **Şemalar:** Mimari şema (127.0.0.1–.5 ve .9 kutuları, aralarında protokol/port etiketli oklar); DNS header, DHCP mesajı, TELNET IAC paketi için alan tablosu (bayt/bit konumlu); HTTP istek-cevap örnek kutuları.
- **Ekran görüntüleri:** Terminal koyu tema olabilir ama okunaklı olmalı (font ≥ 12), kırpılmış, her biri 1 cümlelik açıklama ve "Şekil N" başlığıyla. Her uygulama için en az: açılış satırı, bir başarılı senaryo, bir hata senaryosu.
- **Uzunluk:** Toplam yaklaşık 15-25 sayfa (kod ekleri hariç).
- **Dil:** Türkçe, sade; kendi cümleleriniz.

## 4. Sunum slayt tasarımı (PPT/PDF)
- 16:9, koyu lacivert başlık şeridi, beyaz zemin; her slayt maksimum 6 satır, font ≥ 24 pt.
- Her uygulama için aynı kalıp: Başlık, Varsayılanlar tablosu, Paket şeması, Kod ekran görüntüsü (satır numarası vurgulu), Demo ekranı.
- Kodu slayta yapıştırırken sadece ilgili 10-15 satır; geri kalanı canlı göster.
- Slayt sayısı toplam ~18 (kişi başı 3-4).

## 5. Teslim kontrol listesi
- [ ] Repo kökünde: 7 `.cs`, 6 `.conf`, `www/index.html`, `www/logo.jpg`, PDF, README.md (zip yok)
- [ ] Hepsi `csc /langversion:5` ile derleniyor (`$""`, `?.`, `nameof` yok)
- [ ] Rapor PDF'i repoya yüklendi
- [ ] Hocaya e-posta: repo linki + 5 kişinin ad-soyad, öğrenci no, ders kodu (BSM317); gönderim sonrası ulaştığı kontrol edildi
- [ ] Sunumdan önce herkes kendi demosunu tek başına denedi
