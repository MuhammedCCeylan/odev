# DHCPServer + DynamicHost (Yusuf) - 127.0.0.2:67 UDP

Önce `AI_TALIMAT.md` oku. Üret: `DHCPServer.cs`, `DHCPServer.conf`, `DynamicHost.cs` (conf gerekmez). İskeletler var, üzerine yaz.

## DHCPServer
- StaticHost; conf anahtarları: `ip=127.0.0.2`, `port=67`, `pool_start=127.0.0.100`, `pool_end=127.0.0.150`, `mask=255.255.255.0`, `gateway=127.0.0.1`, `lease=3600`.
- Gerçek DHCP/BOOTP paketini işle: op, htype, hlen, xid, secs, flags, ciaddr, yiaddr, siaddr, giaddr, chaddr (MAC), magic cookie `0x63825363`, options: 53 (message type), 51 (lease), 54 (server id), 1 (mask), 3 (router), 255 (end).
- DISCOVER -> OFFER; REQUEST -> ACK (yeni atama veya renew; aynı MAC'e aynı IP); RELEASE -> IP havuza döner. Havuz bitince cevap verme.
- Komut: `show leases` -> `06:BF:B5:97:1F:CC -> 127.0.0.100 (UTC exp: 21:51:18)`
- Konsol:
  ```
  DHCP listening on UDP :67 (Pool: 127.0.0.100 - 127.0.0.150)
  DHCPDISCOVER from 06:BF:B5:97:1F:CC -> DHCPOFFER 127.0.0.100
  DHCPREQUEST from 06:BF:B5:97:1F:CC -> DHCPACK 127.0.0.100 (3600s)
  ```
- Kodda paket alanlarının hazırlandığı satırları yorumla işaretle.

## DynamicHost
- Host özellikleri (`>`, `show ip`, `echo`, `exit`, `quit`). Argüman: MAC (`DynamicHost 06:BF:B5:97:1F:CC`); yoksa rastgele unicast MAC (ilk baytın en düşük biti 0). Başlangıç IP `0.0.0.0`.
- Komutlar: `dhcp` (DISCOVER + OFFER bekle + REQUEST + ACK), `dhcp renew`, `dhcp release` (IP `0.0.0.0` olur).
- IP alınca: `Assigned IP: 127.0.0.100 / Mask: 255.255.255.0 / GW: 127.0.0.1`
- Zaman aşımı koy (sunucu yoksa takılmasın).

## Ağ kısıtı (PDF "düşünün" diyor, raporda açıkla)
Gerçek DHCP'de istemci 68, sunucu 67 portunu kullanır ve istemci henüz IP'siz olduğu için broadcast (255.255.255.255) kullanır. Loopback'te: (a) broadcast yok, (b) hepsi aynı makinede, birden fazla istemci aynı 68 portunu bağlayamaz, (c) cevabın hangi istemciye ait olduğu `chaddr`/`xid` ile ayrılmalı. Çözüm: istemci sunucuya unicast `127.0.0.2:67` gönderir, kendi kaynak portunu (rastgele/ephemeral) kullanır; sunucu cevabı gelen paketin kaynak adres:portuna geri yollar; eşleştirme `xid` ve MAC ile yapılır.

## Test
Üç pencere: DHCPServer, iki DynamicHost (farklı MAC). Her ikisi `dhcp` -> .100 ve .101; `show leases` ikisini göstersin; `dhcp renew` süresi uzatsın; `dhcp release` sonra `show ip` 0.0.0.0 ve IP havuza dönsün (yeni host .100'ü alabilmeli).
