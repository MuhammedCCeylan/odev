# BSM317 Bilgisayar Aglari Projesi

C# 5, her uygulama TEK .cs dosyasi (Host/StaticHost icine gomulu). Zip yok.

## Gorev Dagilimi
| Dosya | Sorumlu | IP / Port | Durum |
|---|---|---|---|
| TELNETServer | Huzeyfe | 127.0.0.1:23 TCP | [ ] |
| DynamicHost | Yusuf | DHCP istemcisi (conf yok) | [ ] |
| DHCPServer | Yusuf | 127.0.0.2:67 UDP | [ ] |
| DNSServer | Kerem | 127.0.0.3:53 UDP | [ ] |
| HTTPServer | Muhammed | 127.0.0.4:80 TCP | [ ] |
| LoggerHost | Will Smith | 127.0.0.9 -> LogServer | [ ] |
| LogServer | Will Smith | 127.0.0.5:5514 UDP | [ ] |
| BSM317_Proje_Raporu.pdf | Hepsi (kendi bolumunu yazar) | - | [ ] |

## Calisma Duzeni
1. `git clone https://github.com/MuhammedCCeylan/odev.git`
2. Herkes kendi branch'inde calisir: `git checkout -b isim/modul`
3. Sadece kendi dosyalarini degistir (cakisma olmasin), `git push origin isim/modul`
4. Bitince Pull Request ile main'e birlestirilir. `--force` KULLANMAYIN.
5. Derleme: `csc /out:X.exe X.cs` (C# 5)

## Teslim
Rapor + kodlar repo kokunde, e-postada repo linki + 5 kisinin ad-soyad, ogrenci no, ders kodu (BSM317).


## AI ile calisacaklar icin
Repoyu AI ajanina ver ve soyle: **'AI_TALIMAT.md dosyasini oku, ben <modul> modulunu yaziyorum.'** Detaylar: AI_TALIMAT.md ve gorevler/. Sunum/rapor plani: SUNUM_PLANI.md

