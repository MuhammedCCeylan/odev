# TELNETServer (Huzeyfe) - 127.0.0.1:23 TCP

Önce `AI_TALIMAT.md` oku. Üret: `TELNETServer.cs`, `TELNETServer.conf` (iskelet var, üzerine yaz).

## Gereksinimler
- StaticHost: conf `ip=127.0.0.1`, `port=23`; komut satırı argümanı (`TELNETServer 127.0.0.1`) IP'yi ezer.
- Windows `telnet 127.0.0.1` ile bağlanılabilmeli. Çoklu istemci için istemci başına thread.
- **IAC (255) müzakeresi:** gelen bayt akışını ayrıştır; `IAC WILL/WONT/DO/DONT <opt>` (251-254) ve alt müzakere (SB 250 ... SE 240) komutlarını veriye karıştırma. ECHO (option 1) desteklenmeli: istemci `DO ECHO` isterse `WILL ECHO` ile cevapla ve gelen karakterleri geri yansıt. Bağlantı başında sunucu `IAC WILL ECHO` (+ isteğe bağlı `IAC WILL SGA`) gönderebilir; Windows telnet'in karakter modu/satır modu davranışını test et. Bilinmeyen opsiyonlara `WONT`/`DONT` ile cevap ver.
- İstemciye komut almaya hazır olunca `>` prompt gönder. Satır sonu `\r\n`. Backspace (8/127) işle.
- Komutlar: `show ip` (sunucu IP'sini yazar), `echo <mesaj>`, `exit`/`quit` (istemciye `Bye` yaz, bağlantıyı kapat).
- Konsol logları (olay sonrası `>` yeniden):
  ```
  TELNET listening on 127.0.0.1:23
  Accepted 127.0.0.1:38182 on 127.0.0.1:23
  [127.0.0.1] TELNET (127.0.0.1:38182): show ip
  ```
- Sunucu konsolunda da Host komutları (`show ip`, `echo`, `exit`, `quit`) çalışmalı.
- Kodda IAC baytlarının işlendiği ve ECHO cevabının gönderildiği satırları yorumla işaretle.

## Test
1. `telnet 127.0.0.1` -> `>` görünmeli, `show ip` -> 127.0.0.1, `echo merhaba` -> merhaba, `exit` -> Bye ve bağlantı kapanır.
2. Yazdığın karakterlerin ekranda **iki kez** görünmediğini kontrol et (ECHO doğru mu).
3. Aynı anda iki telnet penceresi aç.
4. Windows'ta telnet kapalıysa: "Windows özelliklerini aç/kapat -> Telnet Client".
