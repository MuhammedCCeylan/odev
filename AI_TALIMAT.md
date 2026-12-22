# AI AjanÄ± Ä°Ã§in Talimat (Ã¶nce bunu oku)

Bu repo BSM317 Bilgisayar AÄŸlarÄ± projesidir (BartÄ±n Ãœniversitesi, 5 kiÅŸilik grup). KullanÄ±cÄ± sana **sadece kendi modÃ¼lÃ¼nÃ¼** yazdÄ±racak. BaÅŸkasÄ±nÄ±n dosyasÄ±na dokunma.

## KullanÄ±cÄ±ya sorulacak ilk soru
"Hangi modÃ¼lÃ¼ yazÄ±yorsun?" Cevaba gÃ¶re `gorevler/` altÄ±ndaki ilgili dosyayÄ± oku ve sadece onu uygula.

| ModÃ¼l | Sahibi | GÃ¶rev dosyasÄ± | Ãœretilecek dosyalar |
|---|---|---|---|
| HTTPServer | Muhammed | (yapÄ±ldÄ±) | `HTTPServer.cs`, `.conf`, `www/` |
| DNSServer | Kerem | `gorevler/DNSServer.md` | `DNSServer.cs`, `DNSServer.conf` |
| TELNETServer | Huzeyfe | `gorevler/TELNETServer.md` | `TELNETServer.cs`, `TELNETServer.conf` |
| DHCPServer + DynamicHost | Yusuf | `gorevler/DHCP.md` | `DHCPServer.cs`, `DHCPServer.conf`, `DynamicHost.cs` |
| LogServer + LoggerHost | Will Smith | `gorevler/Log.md` | `LogServer.cs`, `LogServer.conf`, `LoggerHost.cs`, `LoggerHost.conf` |

## DeÄŸiÅŸmez kurallar
1. **C# 5** uyumlu: `$"..."`, `?.`, `nameof`, expression-bodied Ã¼ye, `out var` YOK. `string.Format` kullan.
2. Her uygulama **tek bir .cs dosyasÄ±**. AyrÄ± `Host.cs` / `StaticHost.cs` aÃ§ma; sÄ±nÄ±flarÄ± dosyanÄ±n iÃ§ine gÃ¶m.
3. Harici kÃ¼tÃ¼phane yok, sadece standart .NET (`System.Net.Sockets` vb.). Derleme: `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /langversion:5 /out:X.exe X.cs`
4. **Åžablon:** `HTTPServer.cs` iÃ§indeki `Host` ve `StaticHost` sÄ±nÄ±flarÄ±nÄ± aynen kopyala (prompt `>`, `show ip`, `echo <mesaj>`, `exit`, `quit`, conf okuma, komut satÄ±rÄ± IP argÃ¼manÄ± conf'u ezer). Kendi sunucu sÄ±nÄ±fÄ±nÄ± `StaticHost`'tan tÃ¼ret; ek komutlar iÃ§in `HandleExtra`, kapanÄ±ÅŸ iÃ§in `OnExit` override et.
5. IP'ler 127.0.0.0/8 iÃ§inde. VarsayÄ±lanlar kodda ve `.conf` iÃ§inde bulunmalÄ±; conf yoksa kod yine varsayÄ±lanlarla Ã§alÄ±ÅŸmalÄ±.
6. Olay mesajlarÄ±nÄ± `Event(...)` ile yaz (prompt bozulmasÄ±n).
7. Kodda **paketin hazÄ±rlandÄ±ÄŸÄ± satÄ±rlar ve alan deÄŸerlerinin atandÄ±ÄŸÄ± satÄ±rlar** yorumla iÅŸaretlenmeli. Sunumda hoca bunlarÄ± soracak.
8. DosyanÄ±n sonuna "SUNUM Ã–ZETÄ°" yorumu ekle (hangi satÄ±rda ne var), `HTTPServer.cs` sonundaki gibi.
9. YazdÄ±ktan sonra **derle ve gerÃ§ekten test et** (gorevler dosyasÄ±ndaki test adÄ±mlarÄ±). Test edilmemiÅŸ kodu "tamam" deme.
10. Sadece kendi dosyalarÄ±nÄ± deÄŸiÅŸtir. `git checkout -b isim/modul`, commit, `git push origin isim/modul`. **`--force` kullanma.**
11. Rapor (`BSM317_Proje_Raporu.pdf`) metnini yazma: Ã¶dev kuralÄ± gereÄŸi rapor AI ile yazÄ±lamaz. Ä°stenirse sadece kodu aÃ§Ä±kla.
12. BaÅŸka bir grubun kodunu kopyalama veya alma.

## Genel PDF gereksinimi (Ã¶zet)
AÄŸ: 127.0.0.1 TELNET, .2 DHCP, .3 DNS, .4 HTTP, .5 Log, LoggerHost .9, DynamicHost DHCP'den alÄ±r. TÃ¼m uygulamalar Host Ã¶zelliklerine, sunucular ayrÄ±ca StaticHost Ã¶zelliklerine sahip olmalÄ±.

