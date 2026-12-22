# AI Ajanı İçin Talimat (önce bunu oku)

Bu repo BSM317 Bilgisayar Ağları projesidir (Bartın Üniversitesi, 5 kişilik grup). Kullanıcı sana **sadece kendi modülünü** yazdıracak. Başkasının dosyasına dokunma.

## Kullanıcıya sorulacak ilk soru
"Hangi modülü yazıyorsun?" Cevaba göre `gorevler/` altındaki ilgili dosyayı oku ve sadece onu uygula.

| Modül | Sahibi | Görev dosyası | Üretilecek dosyalar |
|---|---|---|---|
| HTTPServer | Muhammed | (yapıldı) | `HTTPServer.cs`, `.conf`, `www/` |
| DNSServer | Kerem | `gorevler/DNSServer.md` | `DNSServer.cs`, `DNSServer.conf` |
| TELNETServer | Huzeyfe | `gorevler/TELNETServer.md` | `TELNETServer.cs`, `TELNETServer.conf` |
| DHCPServer + DynamicHost | Yusuf | `gorevler/DHCP.md` | `DHCPServer.cs`, `DHCPServer.conf`, `DynamicHost.cs` |
| LogServer + LoggerHost | Will Smith | `gorevler/Log.md` | `LogServer.cs`, `LogServer.conf`, `LoggerHost.cs`, `LoggerHost.conf` |

## Değişmez kurallar
1. **C# 5** uyumlu: `$"..."`, `?.`, `nameof`, expression-bodied üye, `out var` YOK. `string.Format` kullan.
2. Her uygulama **tek bir .cs dosyası**. Ayrı `Host.cs` / `StaticHost.cs` açma; sınıfları dosyanın içine göm.
3. Harici kütüphane yok, sadece standart .NET (`System.Net.Sockets` vb.). Derleme: `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /langversion:5 /out:X.exe X.cs`
4. **Şablon:** `HTTPServer.cs` içindeki `Host` ve `StaticHost` sınıflarını aynen kopyala (prompt `>`, `show ip`, `echo <mesaj>`, `exit`, `quit`, conf okuma, komut satırı IP argümanı conf'u ezer). Kendi sunucu sınıfını `StaticHost`'tan türet; ek komutlar için `HandleExtra`, kapanış için `OnExit` override et.
5. IP'ler 127.0.0.0/8 içinde. Varsayılanlar kodda ve `.conf` içinde bulunmalı; conf yoksa kod yine varsayılanlarla çalışmalı.
6. Olay mesajlarını `Event(...)` ile yaz (prompt bozulmasın).
7. Kodda **paketin hazırlandığı satırlar ve alan değerlerinin atandığı satırlar** yorumla işaretlenmeli. Sunumda hoca bunları soracak.
8. Dosyanın sonuna "SUNUM ÖZETİ" yorumu ekle (hangi satırda ne var), `HTTPServer.cs` sonundaki gibi.
9. Yazdıktan sonra **derle ve gerçekten test et** (gorevler dosyasındaki test adımları). Test edilmemiş kodu "tamam" deme.
10. Sadece kendi dosyalarını değiştir. `git checkout -b isim/modul`, commit, `git push origin isim/modul`. **`--force` kullanma.**
11. Rapor (`BSM317_Proje_Raporu.pdf`) metnini yazma: ödev kuralı gereği rapor AI ile yazılamaz. İstenirse sadece kodu açıkla.
12. Başka bir grubun kodunu kopyalama veya alma.

## Genel PDF gereksinimi (özet)
Ağ: 127.0.0.1 TELNET, .2 DHCP, .3 DNS, .4 HTTP, .5 Log, LoggerHost .9, DynamicHost DHCP'den alır. Tüm uygulamalar Host özelliklerine, sunucular ayrıca StaticHost özelliklerine sahip olmalı.
