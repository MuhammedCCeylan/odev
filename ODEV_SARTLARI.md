# Orijinal Ödev Metni (BSM317 Proje Çalışması)

> Bu dosya, hocanın verdiği ödev PDF'inin metin karşılığıdır (AI ajanlarının okuyabilmesi için). Orijinal PDF dosyasını `odev_orijinal.pdf` olarak repoya eklemek isterseniz bu klasöre koyun. Fakülte: Mühendislik Mimarlık ve Tasarım Fakültesi, Bilgisayar Mühendisliği. Ders: BSM317 Bilgisayar Ağları. Öğretim elemanı: Dr. Öğr. Üyesi Murat Uysal. 2026/2027 Güz.

## SORU-1 PROJE ÇALIŞMASI (ÖÇ: 1,2,3,4,5)

Projenin modülleri (127.0.0.0/8 ağı): DynamicHost, TELNETServer 127.0.0.1, DHCPServer 127.0.0.2, DNSServer 127.0.0.3, LoggerHost, HTTPServer 127.0.0.4, LogServer 127.0.0.5 (hepsi bir anahtara bağlı makineler olarak gösterilmiş).

Yukarıdaki gibi ağa bağlı makineleri temsil eden uygulamaları 5 kişilik proje grubunuzla hazırlayıp kendi makinenizde çalıştırmanız istenmektedir. Standart TELNET, DHCP, DNS, HTTP hizmetlerinin ve UDP protokolü ile çalışan bir Log hizmetinin her biri bu çalışmanın bir modülüdür. Her bir modüle karşılık gelen çalışmaların proje ekibinizdeki bir kişi tarafından üstlenilmesi önerilmektedir.

Gerekli uygulamaları (proje raporunu değil) hazırlamanız için herhangi bir AI agent desteğine izin verilmekte, fakat diğer proje gruplarıyla beraber kısmen de olsa çalışmanızı oluşturan yazılım kodu ve proje raporunuzun metni ya da içeriğindeki resim, şema gibi materyallerin alışverişine izin verilmemektedir. *(Aksi tespit edildiğinde disiplin soruşturması başlatılacaktır.)*

Yazılım bileşenlerinin hazırlanmasında AI agent desteğine izin verilse de ortaya çıkan kodun ne yaptığını biliyor olmalı, proje sunuşunda sorulduğunda yukarıda sayılanlardan üstlendiğiniz hizmetin herhangi bir görevi nasıl yerine getirdiğini, hangi opsiyonel ya da zorunlu işleve sizin implementasyonunuzda yer verilip verilmediğini belirtebilmeli, kodunuzda herhangi bir paket türünün hazırlandığı satırları ve paketin herhangi bir alanının değerinin verildiği satırı gösterebilmelisiniz. Tabii ki uygulamalarınızın hangi varsayılan değerlerle başladığını bu değerlerin hangisinin programın başlatılması esnasında verilecek argümanlarla ya da konfigürasyon dosyası ile değiştirilebildiğini belirtebilmelisiniz.

**Proje kuralları:** 1) Aksi belirtilmedikçe AI agent kullanımı ve gruplar arası her türlü materyal alışverişi yasaktır. 2) Proje raporu proje sunuşunun yapılacağı ders saatinde teslim edilecektir.

---

## TELNET

### Host
Diğer makine türlerini temsil eden uygulamaların ortak özelliklerine sahiptir. Host türünden bir uygulamanın sunulması beklenmez, fakat geliştirilecek tüm uygulamalar Host'un özelliklerine sahip olmalıdır. Host bir komut satırı uygulamasıdır. 127.0.0.0/8 alt ağından statik ya da dinamik IP adresine sahip değişik türleri vardır. Kullanıcıya komut kabul edebileceği zaman prompt gösterir (örnek: `>`). Komutlar:
- `show ip` : IP adresini yazar.
- `echo <message>` : Mesajı yazar.
- `exit` : Uygulamayı sonlandırır.
- `quit` : exit gibi uygulamayı sonlandırır.

### StaticHost
Host özelliklerine sahiptir ve sabit IP adresine sahiptir. Konfigürasyon dosyasından okuduğu varsayılan IP adresini ya da komut satırından çalıştırılırken argüman olarak verilen IP adresini kullanabilir. Sunulması beklenmez, fakat tüm sunucu uygulamaları StaticHost özelliklerine sahip olmalıdır.

### TELNETServer
StaticHost özelliklerine sahiptir. Ayrıca:
- Windows'un TELNET istemcisi tarafından TELNET bağlantısı kurulabilecektir.
- TELNET istemcisinin istemesi halinde yankı yapacaktır (ECHO seçeneğinin Windows TELNET istemcisi ile denenmesi yeterli; diğer özellikler beklenmiyor).
- TELNET bağlantısı ile ilgili gerçekleşen olayları görüntülemelidir.
- Gönderilen komutları çalıştırıp sonuçlarını da göndermelidir.
- Karşı tarafa komut almaya hazır olduğunda prompt göndermelidir.
- Karşıdan gönderilen `exit` ya da `quit` üzerine bağlantıyı sonlandırmalıdır.

Örnek sunucu çalışması:
```
D:\Works\netapp>TELNETServer 127.0.0.1
TELNET listening on 127.0.0.1:23
>
Accepted 127.0.0.1:38182 on 127.0.0.1:23
>
[127.0.0.1] TELNET (127.0.0.1:38182): show ip
>
[127.0.0.1] TELNET (127.0.0.1:38182): echo merhaba
>
[127.0.0.1] TELNET (127.0.0.1:38182): exit
>quit
```
Örnek istemci:
```
C:\>telnet 127.0.0.1
>show ip
127.0.0.1
>echo merhaba
merhaba
>exit
Bye
```

---

## DHCP
DynamicHost ve DHCPServer hazırlanmalıdır.

### DynamicHost
Host özelliklerine sahiptir, DHCP istemcisi olarak DHCPServer'dan IP alır. Başlatılırken argüman olarak MAC adresi verilebilir ya da rastgele MAC atanır. Ek komutlar:
- `dhcp` : DHCP sunucusundan IP adresi alır.
- `dhcp renew` : Aldığı IP adresinin süresini uzatır.
- `dhcp release` : IP adresini bırakıp havuza teslim eder.

### DHCPServer
StaticHost özelliklerine sahiptir. Ayrıca:
- DHCP sunucu hizmeti verir (DISCOVER'a OFFER, REQUEST'e ACK; RELEASE'in gereğini yerine getirmeli). *(Bu ağ mimarisinden kaynaklanan kısıtlamayı ve bunun nasıl aşılabileceğini düşünün. Sadece düşünün!)*
- Lease süresi ile IP havuzunun başlangıç ve bitiş değerlerini konfigürasyon dosyasından almalıdır.
- DHCP hizmeti ile ilgili olayları görüntülemelidir.
- `show leases` komutunu yerine getirebilmelidir.

Örnek çalışma:
```
D:\Works\netapp>DHCPServer
DHCP listening on UDP :67 (Pool: 127.0.0.100 - 127.0.0.150)
>
DHCPDISCOVER from 06:BF:B5:97:1F:CC -> DHCPOFFER 127.0.0.100
>
DHCPREQUEST from 06:BF:B5:97:1F:CC -> DHCPACK 127.0.0.100 (3600s)
>
DHCPDISCOVER from 42:40:30:E5:59:F7 -> DHCPOFFER 127.0.0.101
>
DHCPREQUEST from 42:40:30:E5:59:F7 -> DHCPACK 127.0.0.101 (3600s)
>show leases
06:BF:B5:97:1F:CC -> 127.0.0.100 (UTC exp: 21:51:18)
42:40:30:E5:59:F7 -> 127.0.0.101 (UTC exp: 21:51:34)
>
-----
D:\Works\netapp>DynamicHost 06:BF:B5:97:1F:CC
>show ip
0.0.0.0
>dhcp
>Assigned IP: 127.0.0.100 / Mask: 255.255.255.0 / GW: 127.0.0.1
>show ip
127.0.0.100
>
-----
D:\Works\netapp>DynamicHost 42:40:30:E5:59:F7
>dhcp
>Assigned IP: 127.0.0.101 / Mask: 255.255.255.0 / GW: 127.0.0.1
>show ip
127.0.0.101
```

---

## DNS

### DNSServer
StaticHost özelliklerine sahiptir. Ayrıca:
- Windows `nslookup` ile DNS sorgusu gönderilebilecektir.
- NS ve A kayıtlarını konfigürasyon dosyasından almalı ve ilgili sorguları cevaplamalıdır. Diğer sorgu türleri isteğe bağlıdır.
- DNS hizmeti ile ilgili olayları görüntülemelidir.
- İşletim sisteminin ağ arayüz ayarlarındaki DNS sunucu adresi bu sunucunun adresi olduğunda uygulamalara DNS hizmeti verebilmelidir.

Örnek konfigürasyon (format farklı olabilir):
```
ip=127.0.0.3
...
ns=ex ns1.ex
a=ns1.ex 127.0.0.3
a=www.ex 127.0.0.4
a=host1.ex 127.0.0.1
```
Örnek çalışma:
```
D:\Works\netapp>DNSServer
DNS listening on 127.0.0.3:53
>
DNS query from 127.0.0.1:50027: QTYPE12 3.0.0.127.in-addr.arpa->NXDOMAIN (0 ans)
>
DNS query from 127.0.0.1:50028: A www.ex -> 127.0.0.4 (1 ans)
>
DNS query from 127.0.0.1:62053: QTYPE12 3.0.0.127.in-addr.arpa->NXDOMAIN (0 ans)
>
DNS query from 127.0.0.1:62054: NS ex -> ns1.ex (1 ans)
```
```
C:\>nslookup -q=A www.ex 127.0.0.3
Server: UnKnown
Address: 127.0.0.3
Name: www.ex
Address: 127.0.0.4

C:\>nslookup -q=NS ex 127.0.0.3
Server: UnKnown
Address: 127.0.0.3
ex      nameserver = ns1.ex
ns1.ex  internet address = 127.0.0.3
```
(nslookup çıktısındaki UnKnown satırının nasıl giderilebileceğini araştırın.)

---

## HTTP

### HTTPServer
StaticHost özelliklerine sahiptir. İstemci olarak web tarayıcısı, ileri denemeler için curl kullanılabilir. Ayrıca:
- Gelen HTTP REQUEST mesajlarına HTTP RESPONSE göndermelidir.
- Sitenin root directory'sini ve index dokümanını konfigürasyon dosyasından okumalıdır.
- GET ve HEAD metotlarını cevaplayabilmelidir.
- 200 OK, 400 Bad Request, 404 Not Found durum bilgilerini gönderebilmelidir.
- Olayları ekranda görüntülemelidir.
- Deneme amacıyla bir directory içinde HTML dosyası ve resimden ibaret web sitesi host edilmelidir (sayfada "www.ex calisiyor" ve "HTTPServer tarafindan sunulan index.html dosyasi." ile logo).
- İşletim sistemi DNS adresine DNSServer IP'si yazılırsa, tarayıcı adres çubuğundan site adı yazıldığında site görüntülenebilmelidir.
- Var olmayan kaynak için "404 Not Found" göndermelidir.
- TELNET istemcisi ile 80. porta yapılan bağlantılarda kural dışı istekler için "400 Bad Request" göndermelidir.

Örnek çalışma:
```
D:\Works\netapp>HTTPServer
HTTP listening on 127.0.0.4:80 (Root: D:\Works\netapp\www)
>
HTTP GET / from 127.0.0.1:4416 -> 200 (239 bytes)
>
HTTP GET /logo.jpg from 127.0.0.1:28072 -> 200 (13557 bytes)
>
HTTP GET /favicon.ico from 127.0.0.1:4053 -> 404
>
HTTP GET /xxxx from 127.0.0.1:13248 -> 404
```

---

## Log (UDP)
LoggerHost ve LogServer hazırlanmalıdır. İletişim UDP ile yapılır. Logların gönderilip gönderilmediğinin tespiti ve gönderilemeyenlerin tekrar gönderilmesi istenmez.

### LoggerHost
Host özelliklerine sahiptir. Ayrıca:
- Hedef LogServer IP adresi ve UDP portunu konfigürasyon dosyasından almalı (veya varsayılan kullanmalı).
- `log <mesaj>` komutu ile UDP üzerinden LogServer'a log mesajı gönderebilmelidir.
- Sistemin başlaması, herhangi bir komut uygulanması ve kapatılması gibi tüm olayların loglarını log server'a göndermelidir.

### LogServer
StaticHost özelliklerine sahiptir. Ayrıca:
- Belirlenen UDP portundan gelen log paketlerini dinlemelidir.
- Gelen mesajları (zaman damgası ve kaynak adres ile) ekranda görüntülemelidir.
- Saklanan kayıtları `show logs` ile listeleyebilmelidir (bellekte tutulacak azami kayıt sayısı konfigürasyondan okunabilir).

Örnek çalışma:
```
D:\Works\netapp>LoggerHost
LoggerHost starting. IP=127.0.0.9, LogServer=127.0.0.5:5514
> show ip
IP: 127.0.0.9
> log Custom log
Log sent.
> exit
exiting...
-----
D:\Works\netapp>LogServer
LogServer baslatildi. IP=127.0.0.5, UDP=5514
> [2026-12-07 04:03:31] host=127.0.0.9 msg=LoggerHost (127.0.0.9) starting.
> [2026-12-07 04:03:59] host=127.0.0.9 msg=source=CONSOLE cmd=show_ip
> [2026-12-07 04:04:10] host=127.0.0.9 msg=source=CONSOLE event=Custom log
> [2026-12-07 04:04:26] host=127.0.0.9 msg=source=CONSOLE cmd=exit
> [2026-12-07 04:04:26] host=127.0.0.9 msg= LoggerHost (127.0.0.9) exiting
> show logs
(kayıtlar aynı biçimde listelenir)
```

---

## PROJE RAPORU
PDF formatında sunulmalı. Başlıklar:
- **Proje Tanıtımı ve Sistem Mimarisi:** amaç, uygulamalar ve ilişkileri, ağ mimarisi ve uygulamalar arası iletişim.
- **Uygulamaların Gerçekleştirilmesi:** her uygulamanın görevleri, hizmetleri, temel işlemleri; desteklenen ve desteklenmeyen protokol özellikleri.
- **Protokol İşleyişi:** protokollerin nasıl gerçekleştirildiği; paket/mesaj yapıları ve önemli alanlar.
- **Testler ve Sonuçlar:** testler, komutlar, sonuçlar, **ekran görüntüleri**.
- **Sonuç ve Değerlendirme:** genel değerlendirme, sorunlar, çözümler, gerçekleştirilemeyen gereksinimler.

### Ekler: kaynak ve konfigürasyon dosyaları
Her uygulamanın kaynak kodu **tek bir C# dosyasında** olmalı, birden fazla dosyaya bölünmemeli, **C# 5 ile uyumlu** olmalı.

| Uygulama | C# kaynak | Konfigürasyon |
|---|---|---|
| TELNETServer | TELNETServer.cs | TELNETServer.conf |
| DynamicHost | DynamicHost.cs | Gerekmiyor |
| DHCPServer | DHCPServer.cs | DHCPServer.conf |
| DNSServer | DNSServer.cs | DNSServer.conf |
| HTTPServer | HTTPServer.cs | HTTPServer.conf |
| LoggerHost | LoggerHost.cs | LoggerHost.conf |
| LogServer | LogServer.cs | LogServer.conf |

Konfigürasyon biçimi geliştiriciye aittir ama gerekli parametreleri içermelidir. Raporda kaynak kod ve konfigürasyon dosyaları ayrı ayrı belirtilmelidir.

### Teslim
Bir kişi, raporu PDF olarak, kaynak ve konfigürasyon dosyalarını ayrı dosyalar halinde bir GitHub repository'sine yükler. Repo linki, sunum ders saatinde e-mail ile bildirilir (mailin ulaştığından emin olmak göndericinin sorumluluğundadır). E-mail'de repo linki ile birlikte grup üyelerinin öğrenci numaraları, ad-soyadları ve her üyenin kayıtlı olduğu dersin kodu belirtilmelidir. Rapor, kaynak kodlar ve konfigürasyon dosyaları .zip veya başka arşiv içinde yüklenmemelidir.

## DEĞERLENDİRME
Proje notu dönem sonu sınav notunun %25'ini (ders notunda %15) oluşturur. Her üyenin notu aynı olmayabilir: sunuşa katılmayanlar sunuş puanından yararlanamaz; sorulara istenen cevabı vermeyenlerin puanı eksik verilir.
Kriterler: tüm modüllerin çalışması (%40), proje raporu (%20), proje sunuşu (%40: katılmak, soruları cevaplamak).
