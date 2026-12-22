# DNSServer (Kerem) - 127.0.0.3:53 UDP

Önce `AI_TALIMAT.md` oku. Üret: `DNSServer.cs`, `DNSServer.conf` (şu an iskelet var, üzerine yaz).

## Gereksinimler
- StaticHost: IP önce conf'tan, komut satırı argümanı varsa onu kullan.
- Conf formatı (satır satır `anahtar=değer`):
  ```
  ip=127.0.0.3
  ns=ex ns1.ex
  a=ns1.ex 127.0.0.3
  a=www.ex 127.0.0.4
  a=host1.ex 127.0.0.1
  ```
- UDP 53'ten ham DNS paketi dinle; Windows `nslookup` ile çalışmalı.
- Desteklenen: `A` (QTYPE 1), `NS` (QTYPE 2). NS cevabında Additional section'a ilgili A kaydını ekle (nslookup `ns1.ex internet address = 127.0.0.3` göstersin).
- Kaydı olmayan ad ve desteklenmeyen tür (ör. PTR, QTYPE 12): `NXDOMAIN` (RCODE 3), 0 answer.
- Cevap oluşturma: ID'yi sorgudan kopyala, QR=1, AA=1, RD'yi kopyala, RA=0; Question bölümünü aynen geri yaz; cevapta isim için sıkıştırma pointer'ı `0xC00C` veya tam isim kullanılabilir.
- Büyük/küçük harf duyarsız karşılaştır.
- Konsol logları:
  ```
  DNS listening on 127.0.0.3:53
  DNS query from 127.0.0.1:50028: A www.ex -> 127.0.0.4 (1 ans)
  DNS query from 127.0.0.1:62054: NS ex -> ns1.ex (1 ans)
  DNS query from 127.0.0.1:50027: QTYPE12 3.0.0.127.in-addr.arpa -> NXDOMAIN (0 ans)
  ```
- Kodda yorumla işaretle: Header (ID, Flags, QDCOUNT, ANCOUNT, NSCOUNT, ARCOUNT), Question, Resource Record (NAME, TYPE, CLASS, TTL, RDLENGTH, RDATA) hangi satırlarda hazırlanıyor.

## Test
1. Derle, yönetici olarak çalıştır.
2. `nslookup -q=A www.ex 127.0.0.3` -> 127.0.0.4
3. `nslookup -q=NS ex 127.0.0.3` -> `ex nameserver = ns1.ex` + ns1.ex adresi
4. `nslookup 127.0.0.3 127.0.0.3` (PTR) -> NXDOMAIN, konsolda QTYPE12 satırı
5. Bonus ("Server: UnKnown" sorunu): `3.0.0.127.in-addr.arpa` için PTR (QTYPE 12) kaydı dönerek giderilebilir; ödev opsiyonel diyor, yaparsan raporda belirt.
6. Windows DNS ayarını 127.0.0.3 yapınca tarayıcıda `www.ex` çözülmeli (HTTPServer ile birlikte).
