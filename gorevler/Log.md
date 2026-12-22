# LogServer + LoggerHost (Will Smith) - UDP

Önce `AI_TALIMAT.md` oku. Üret: `LogServer.cs`, `LogServer.conf`, `LoggerHost.cs`, `LoggerHost.conf`. İskeletler var, üzerine yaz.

## LogServer (127.0.0.5:5514 UDP)
- StaticHost; conf: `ip=127.0.0.5`, `port=5514`, `max_logs=100`. Argüman IP'yi ezer.
- UDP dinle; her paket için zaman damgası (`yyyy-MM-dd HH:mm:ss`) ve kaynak IP ile konsola yaz, bellekte tut:
  `[2026-12-21 19:00:00] host=127.0.0.9 msg=source=CONSOLE cmd=show ip`
- `max_logs` aşılırsa en eskiyi sil (FIFO). Thread güvenli liste.
- Komut `show logs`: tutulan tüm kayıtları sırayla listele.
- Açılış: `LogServer baslatildi. IP=127.0.0.5, UDP=5514`
- Olay yazınca prompt `>` yeniden görünsün.

## LoggerHost (127.0.0.9)
- Host özellikleri (`>`, `show ip` -> `IP: 127.0.0.9`, `echo`, `exit`, `quit`).
- `LoggerHost.conf`: `ip=127.0.0.9`, `server_ip=127.0.0.5`, `server_port=5514`. Conf yoksa bu varsayılanlar.
- Kaynak IP olarak kendi IP'sine bind et (`new UdpClient(new IPEndPoint(IPAddress.Parse(ip), 0))`) ki LogServer `host=127.0.0.9` görsün.
- `log <mesaj>` -> UDP gönder, ekrana `Log sent.`
- Otomatik loglar: başlangıç `LoggerHost (127.0.0.9) starting.`, her komut `source=CONSOLE cmd=<komut>` (ödev örneği `show_ip` gibi boşluk yerine `_` kullanıyor; sen tutarlı olanı seç), `log` komutu `source=CONSOLE event=<mesaj>`, kapanış `LoggerHost (127.0.0.9) exiting`.
- Açılış satırı: `LoggerHost starting. IP=127.0.0.9, LogServer=127.0.0.5:5514`; çıkışta `exiting...`
- UDP: onay/tekrar gönderim YOK (ödev istemiyor). LogServer kapalıysa hata verip çökme.

## Test
LogServer'ı aç, LoggerHost'ta `show ip`, `log Custom log`, `exit`. LogServer anlık satırları göstermeli, `show logs` hepsini listelemeli. `max_logs=3` yapıp 5 log gönder: sadece son 3 kalmalı.
