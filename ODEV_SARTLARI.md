# Orijinal Ã–dev Metni (BSM317 Proje Ã‡alÄ±ÅŸmasÄ±)

> Bu dosya, hocanÄ±n verdiÄŸi Ã¶dev PDF'inin metin karÅŸÄ±lÄ±ÄŸÄ±dÄ±r (AI ajanlarÄ±nÄ±n okuyabilmesi iÃ§in). Orijinal PDF dosyasÄ±nÄ± `odev_orijinal.pdf` olarak repoya eklemek isterseniz bu klasÃ¶re koyun. FakÃ¼lte: MÃ¼hendislik MimarlÄ±k ve TasarÄ±m FakÃ¼ltesi, Bilgisayar MÃ¼hendisliÄŸi. Ders: BSM317 Bilgisayar AÄŸlarÄ±. Ã–ÄŸretim elemanÄ±: Dr. Ã–ÄŸr. Ãœyesi Murat Uysal. 2026/2027 GÃ¼z.

## SORU-1 PROJE Ã‡ALIÅžMASI (Ã–Ã‡: 1,2,3,4,5)

Projenin modÃ¼lleri (127.0.0.0/8 aÄŸÄ±): DynamicHost, TELNETServer 127.0.0.1, DHCPServer 127.0.0.2, DNSServer 127.0.0.3, LoggerHost, HTTPServer 127.0.0.4, LogServer 127.0.0.5 (hepsi bir anahtara baÄŸlÄ± makineler olarak gÃ¶sterilmiÅŸ).

YukarÄ±daki gibi aÄŸa baÄŸlÄ± makineleri temsil eden uygulamalarÄ± 5 kiÅŸilik proje grubunuzla hazÄ±rlayÄ±p kendi makinenizde Ã§alÄ±ÅŸtÄ±rmanÄ±z istenmektedir. Standart TELNET, DHCP, DNS, HTTP hizmetlerinin ve UDP protokolÃ¼ ile Ã§alÄ±ÅŸan bir Log hizmetinin her biri bu Ã§alÄ±ÅŸmanÄ±n bir modÃ¼lÃ¼dÃ¼r. Her bir modÃ¼le karÅŸÄ±lÄ±k gelen Ã§alÄ±ÅŸmalarÄ±n proje ekibinizdeki bir kiÅŸi tarafÄ±ndan Ã¼stlenilmesi Ã¶nerilmektedir.

Gerekli uygulamalarÄ± (proje raporunu deÄŸil) hazÄ±rlamanÄ±z iÃ§in herhangi bir AI agent desteÄŸine izin verilmekte, fakat diÄŸer proje gruplarÄ±yla beraber kÄ±smen de olsa Ã§alÄ±ÅŸmanÄ±zÄ± oluÅŸturan yazÄ±lÄ±m kodu ve proje raporunuzun metni ya da iÃ§eriÄŸindeki resim, ÅŸema gibi materyallerin alÄ±ÅŸveriÅŸine izin verilmemektedir. *(Aksi tespit edildiÄŸinde disiplin soruÅŸturmasÄ± baÅŸlatÄ±lacaktÄ±r.)*

YazÄ±lÄ±m bileÅŸenlerinin hazÄ±rlanmasÄ±nda AI agent desteÄŸine izin verilse de ortaya Ã§Ä±kan kodun ne yaptÄ±ÄŸÄ±nÄ± biliyor olmalÄ±, proje sunuÅŸunda sorulduÄŸunda yukarÄ±da sayÄ±lanlardan Ã¼stlendiÄŸiniz hizmetin herhangi bir gÃ¶revi nasÄ±l yerine getirdiÄŸini, hangi opsiyonel ya da zorunlu iÅŸleve sizin implementasyonunuzda yer verilip verilmediÄŸini belirtebilmeli, kodunuzda herhangi bir paket tÃ¼rÃ¼nÃ¼n hazÄ±rlandÄ±ÄŸÄ± satÄ±rlarÄ± ve paketin herhangi bir alanÄ±nÄ±n deÄŸerinin verildiÄŸi satÄ±rÄ± gÃ¶sterebilmelisiniz. Tabii ki uygulamalarÄ±nÄ±zÄ±n hangi varsayÄ±lan deÄŸerlerle baÅŸladÄ±ÄŸÄ±nÄ± bu deÄŸerlerin hangisinin programÄ±n baÅŸlatÄ±lmasÄ± esnasÄ±nda verilecek argÃ¼manlarla ya da konfigÃ¼rasyon dosyasÄ± ile deÄŸiÅŸtirilebildiÄŸini belirtebilmelisiniz.

**Proje kurallarÄ±:** 1) Aksi belirtilmedikÃ§e AI agent kullanÄ±mÄ± ve gruplar arasÄ± her tÃ¼rlÃ¼ materyal alÄ±ÅŸveriÅŸi yasaktÄ±r. 2) Proje raporu proje sunuÅŸunun yapÄ±lacaÄŸÄ± ders saatinde teslim edilecektir.

---

## TELNET

### Host
DiÄŸer makine tÃ¼rlerini temsil eden uygulamalarÄ±n ortak Ã¶zelliklerine sahiptir. Host tÃ¼rÃ¼nden bir uygulamanÄ±n sunulmasÄ± beklenmez, fakat geliÅŸtirilecek tÃ¼m uygulamalar Host'un Ã¶zelliklerine sahip olmalÄ±dÄ±r. Host bir komut satÄ±rÄ± uygulamasÄ±dÄ±r. 127.0.0.0/8 alt aÄŸÄ±ndan statik ya da dinamik IP adresine sahip deÄŸiÅŸik tÃ¼rleri vardÄ±r. KullanÄ±cÄ±ya komut kabul edebileceÄŸi zaman prompt gÃ¶sterir (Ã¶rnek: `>`). Komutlar:
- `show ip` : IP adresini yazar.
- `echo <message>` : MesajÄ± yazar.
- `exit` : UygulamayÄ± sonlandÄ±rÄ±r.
- `quit` : exit gibi uygulamayÄ± sonlandÄ±rÄ±r.

### StaticHost
Host Ã¶zelliklerine sahiptir ve sabit IP adresine sahiptir. KonfigÃ¼rasyon dosyasÄ±ndan okuduÄŸu varsayÄ±lan IP adresini ya da komut satÄ±rÄ±ndan Ã§alÄ±ÅŸtÄ±rÄ±lÄ±rken argÃ¼man olarak verilen IP adresini kullanabilir. SunulmasÄ± beklenmez, fakat tÃ¼m sunucu uygulamalarÄ± StaticHost Ã¶zelliklerine sahip olmalÄ±dÄ±r.

### TELNETServer
StaticHost Ã¶zelliklerine sahiptir. AyrÄ±ca:
- Windows'un TELNET istemcisi tarafÄ±ndan TELNET baÄŸlantÄ±sÄ± kurulabilecektir.
- TELNET istemcisinin istemesi halinde yankÄ± yapacaktÄ±r (ECHO seÃ§eneÄŸinin Windows TELNET istemcisi ile denenmesi yeterli; diÄŸer Ã¶zellikler beklenmiyor).
- TELNET baÄŸlantÄ±sÄ± ile ilgili gerÃ§ekleÅŸen olaylarÄ± gÃ¶rÃ¼ntÃ¼lemelidir.
- GÃ¶nderilen komutlarÄ± Ã§alÄ±ÅŸtÄ±rÄ±p sonuÃ§larÄ±nÄ± da gÃ¶ndermelidir.
- KarÅŸÄ± tarafa komut almaya hazÄ±r olduÄŸunda prompt gÃ¶ndermelidir.
- KarÅŸÄ±dan gÃ¶nderilen `exit` ya da `quit` Ã¼zerine baÄŸlantÄ±yÄ± sonlandÄ±rmalÄ±dÄ±r.

Ã–rnek sunucu Ã§alÄ±ÅŸmasÄ±:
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
Ã–rnek istemci:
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
DynamicHost ve DHCPServer hazÄ±rlanmalÄ±dÄ±r.

### DynamicHost
Host Ã¶zelliklerine sahiptir, DHCP istemcisi olarak DHCPServer'dan IP alÄ±r. BaÅŸlatÄ±lÄ±rken argÃ¼man olarak MAC adresi verilebilir ya da rastgele MAC atanÄ±r. Ek komutlar:
- `dhcp` : DHCP sunucusundan IP adresi alÄ±r.
- `dhcp renew` : AldÄ±ÄŸÄ± IP adresinin sÃ¼resini uzatÄ±r.
- `dhcp release` : IP adresini bÄ±rakÄ±p havuza teslim eder.

### DHCPServer
StaticHost Ã¶zelliklerine sahiptir. AyrÄ±ca:
- DHCP sunucu hizmeti verir (DISCOVER'a OFFER, REQUEST'e ACK; RELEASE'in gereÄŸini yerine getirmeli). *(Bu aÄŸ mimarisinden kaynaklanan kÄ±sÄ±tlamayÄ± ve bunun nasÄ±l aÅŸÄ±labileceÄŸini dÃ¼ÅŸÃ¼nÃ¼n. Sadece dÃ¼ÅŸÃ¼nÃ¼n!)*
- Lease sÃ¼resi ile IP havuzunun baÅŸlangÄ±Ã§ ve bitiÅŸ deÄŸerlerini konfigÃ¼rasyon dosyasÄ±ndan almalÄ±dÄ±r.
- DHCP hizmeti ile ilgili olaylarÄ± gÃ¶rÃ¼ntÃ¼lemelidir.
- `show leases` komutunu yerine getirebilmelidir.

Ã–rnek Ã§alÄ±ÅŸma:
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
StaticHost Ã¶zelliklerine sahiptir. AyrÄ±ca:
- Windows `nslookup` ile DNS sorgusu gÃ¶nderilebilecektir.
- NS ve A kayÄ±tlarÄ±nÄ± konfigÃ¼rasyon dosyasÄ±ndan almalÄ± ve ilgili sorgularÄ± cevaplamalÄ±dÄ±r. DiÄŸer sorgu tÃ¼rleri isteÄŸe baÄŸlÄ±dÄ±r.
- DNS hizmeti ile ilgili olaylarÄ± gÃ¶rÃ¼ntÃ¼lemelidir.
- Ä°ÅŸletim sisteminin aÄŸ arayÃ¼z ayarlarÄ±ndaki DNS sunucu adresi bu sunucunun adresi olduÄŸunda uygulamalara DNS hizmeti verebilmelidir.

Ã–rnek konfigÃ¼rasyon (format farklÄ± olabilir):
```
ip=127.0.0.3
...
ns=ex ns1.ex
a=ns1.ex 127.0.0.3
a=www.ex 127.0.0.4
a=host1.ex 127.0.0.1
```
Ã–rnek Ã§alÄ±ÅŸma:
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
(nslookup Ã§Ä±ktÄ±sÄ±ndaki UnKnown satÄ±rÄ±nÄ±n nasÄ±l giderilebileceÄŸini araÅŸtÄ±rÄ±n.)

---

## HTTP

### HTTPServer
StaticHost Ã¶zelliklerine sahiptir. Ä°stemci olarak web tarayÄ±cÄ±sÄ±, ileri denemeler iÃ§in curl kullanÄ±labilir. AyrÄ±ca:
- Gelen HTTP REQUEST mesajlarÄ±na HTTP RESPONSE gÃ¶ndermelidir.
- Sitenin root directory'sini ve index dokÃ¼manÄ±nÄ± konfigÃ¼rasyon dosyasÄ±ndan okumalÄ±dÄ±r.
- GET ve HEAD metotlarÄ±nÄ± cevaplayabilmelidir.
- 200 OK, 400 Bad Request, 404 Not Found durum bilgilerini gÃ¶nderebilmelidir.
- OlaylarÄ± ekranda gÃ¶rÃ¼ntÃ¼lemelidir.
- Deneme amacÄ±yla bir directory iÃ§inde HTML dosyasÄ± ve resimden ibaret web sitesi host edilmelidir (sayfada "www.ex calisiyor" ve "HTTPServer tarafindan sunulan index.html dosyasi." ile logo).
- Ä°ÅŸletim sistemi DNS adresine DNSServer IP'si yazÄ±lÄ±rsa, tarayÄ±cÄ± adres Ã§ubuÄŸundan site adÄ± yazÄ±ldÄ±ÄŸÄ±nda site gÃ¶rÃ¼ntÃ¼lenebilmelidir.
- Var olmayan kaynak iÃ§in "404 Not Found" gÃ¶ndermelidir.
- TELNET istemcisi ile 80. porta yapÄ±lan baÄŸlantÄ±larda kural dÄ±ÅŸÄ± istekler iÃ§in "400 Bad Request" gÃ¶ndermelidir.

Ã–rnek Ã§alÄ±ÅŸma:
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
LoggerHost ve LogServer hazÄ±rlanmalÄ±dÄ±r. Ä°letiÅŸim UDP ile yapÄ±lÄ±r. LoglarÄ±n gÃ¶nderilip gÃ¶nderilmediÄŸinin tespiti ve gÃ¶nderilemeyenlerin tekrar gÃ¶nderilmesi istenmez.

### LoggerHost
Host Ã¶zelliklerine sahiptir. AyrÄ±ca:
- Hedef LogServer IP adresi ve UDP portunu konfigÃ¼rasyon dosyasÄ±ndan almalÄ± (veya varsayÄ±lan kullanmalÄ±).
- `log <mesaj>` komutu ile UDP Ã¼zerinden LogServer'a log mesajÄ± gÃ¶nderebilmelidir.
- Sistemin baÅŸlamasÄ±, herhangi bir komut uygulanmasÄ± ve kapatÄ±lmasÄ± gibi tÃ¼m olaylarÄ±n loglarÄ±nÄ± log server'a gÃ¶ndermelidir.

### LogServer
StaticHost Ã¶zelliklerine sahiptir. AyrÄ±ca:
- Belirlenen UDP portundan gelen log paketlerini dinlemelidir.
- Gelen mesajlarÄ± (zaman damgasÄ± ve kaynak adres ile) ekranda gÃ¶rÃ¼ntÃ¼lemelidir.
- Saklanan kayÄ±tlarÄ± `show logs` ile listeleyebilmelidir (bellekte tutulacak azami kayÄ±t sayÄ±sÄ± konfigÃ¼rasyondan okunabilir).

Ã–rnek Ã§alÄ±ÅŸma:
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
(kayÄ±tlar aynÄ± biÃ§imde listelenir)
```

---

## PROJE RAPORU
PDF formatÄ±nda sunulmalÄ±. BaÅŸlÄ±klar:
- **Proje TanÄ±tÄ±mÄ± ve Sistem Mimarisi:** amaÃ§, uygulamalar ve iliÅŸkileri, aÄŸ mimarisi ve uygulamalar arasÄ± iletiÅŸim.
- **UygulamalarÄ±n GerÃ§ekleÅŸtirilmesi:** her uygulamanÄ±n gÃ¶revleri, hizmetleri, temel iÅŸlemleri; desteklenen ve desteklenmeyen protokol Ã¶zellikleri.
- **Protokol Ä°ÅŸleyiÅŸi:** protokollerin nasÄ±l gerÃ§ekleÅŸtirildiÄŸi; paket/mesaj yapÄ±larÄ± ve Ã¶nemli alanlar.
- **Testler ve SonuÃ§lar:** testler, komutlar, sonuÃ§lar, **ekran gÃ¶rÃ¼ntÃ¼leri**.
- **SonuÃ§ ve DeÄŸerlendirme:** genel deÄŸerlendirme, sorunlar, Ã§Ã¶zÃ¼mler, gerÃ§ekleÅŸtirilemeyen gereksinimler.

### Ekler: kaynak ve konfigÃ¼rasyon dosyalarÄ±
Her uygulamanÄ±n kaynak kodu **tek bir C# dosyasÄ±nda** olmalÄ±, birden fazla dosyaya bÃ¶lÃ¼nmemeli, **C# 5 ile uyumlu** olmalÄ±.

| Uygulama | C# kaynak | KonfigÃ¼rasyon |
|---|---|---|
| TELNETServer | TELNETServer.cs | TELNETServer.conf |
| DynamicHost | DynamicHost.cs | Gerekmiyor |
| DHCPServer | DHCPServer.cs | DHCPServer.conf |
| DNSServer | DNSServer.cs | DNSServer.conf |
| HTTPServer | HTTPServer.cs | HTTPServer.conf |
| LoggerHost | LoggerHost.cs | LoggerHost.conf |
| LogServer | LogServer.cs | LogServer.conf |

KonfigÃ¼rasyon biÃ§imi geliÅŸtiriciye aittir ama gerekli parametreleri iÃ§ermelidir. Raporda kaynak kod ve konfigÃ¼rasyon dosyalarÄ± ayrÄ± ayrÄ± belirtilmelidir.

### Teslim
Bir kiÅŸi, raporu PDF olarak, kaynak ve konfigÃ¼rasyon dosyalarÄ±nÄ± ayrÄ± dosyalar halinde bir GitHub repository'sine yÃ¼kler. Repo linki, sunum ders saatinde e-mail ile bildirilir (mailin ulaÅŸtÄ±ÄŸÄ±ndan emin olmak gÃ¶ndericinin sorumluluÄŸundadÄ±r). E-mail'de repo linki ile birlikte grup Ã¼yelerinin Ã¶ÄŸrenci numaralarÄ±, ad-soyadlarÄ± ve her Ã¼yenin kayÄ±tlÄ± olduÄŸu dersin kodu belirtilmelidir. Rapor, kaynak kodlar ve konfigÃ¼rasyon dosyalarÄ± .zip veya baÅŸka arÅŸiv iÃ§inde yÃ¼klenmemelidir.

## DEÄžERLENDÄ°RME
Proje notu dÃ¶nem sonu sÄ±nav notunun %25'ini (ders notunda %15) oluÅŸturur. Her Ã¼yenin notu aynÄ± olmayabilir: sunuÅŸa katÄ±lmayanlar sunuÅŸ puanÄ±ndan yararlanamaz; sorulara istenen cevabÄ± vermeyenlerin puanÄ± eksik verilir.
Kriterler: tÃ¼m modÃ¼llerin Ã§alÄ±ÅŸmasÄ± (%40), proje raporu (%20), proje sunuÅŸu (%40: katÄ±lmak, sorularÄ± cevaplamak).

