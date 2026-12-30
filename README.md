# BSM317 Bilgisayar Ağları Projesi

Bartın Üniversitesi Bilgisayar Mühendisliği BSM317 dersi kapsamında `127.0.0.0/8` loopback ağı üzerinde C# 5 ile geliştirilen temel ağ uygulamaları. Her uygulama tek bir `.cs` kaynak dosyasından oluşur ve harici kütüphane kullanmaz.

## Modüller ve Grup Üyeleri

| Uygulama | Sorumlu | Öğrenci No | Adres / Port | Konfigürasyon | Durum |
|---|---|---|---|---|---|
| `TELNETServer.cs` | Huzeyfe Arslan | `24010310007` | `127.0.0.1:23` TCP | `TELNETServer.conf` | Tamamlandı |
| `DynamicHost.cs` | Yousif Mustafa Alramdhan | — | DHCP istemcisi | — | Devam ediyor |
| `DHCPServer.cs` | Yousif Mustafa Alramdhan | — | `127.0.0.2:67` UDP | `DHCPServer.conf` | Devam ediyor |
| `DNSServer.cs` | Kerem Küçük | `24010310061` | `127.0.0.3:53` UDP | `DNSServer.conf` | Tamamlandı |
| `HTTPServer.cs` + `www/` | Muhammed Can Ceylan | `24010310018` | `127.0.0.4:80` TCP | `HTTPServer.conf` | Tamamlandı |
| `LoggerHost.cs` | Mohamed Aboubaker Ahmed | — | `127.0.0.9 -> LogServer` | `LoggerHost.conf` | Tamamlandı |
| `LogServer.cs` | Mohamed Aboubaker Ahmed | — | `127.0.0.5:5514` UDP | `LogServer.conf` | Tamamlandı |

## Derleme

Windows .NET Framework 4 derleyicisi (`csc.exe`) ile:

```cmd
csc /langversion:5 /out:HTTPServer.exe HTTPServer.cs
csc /langversion:5 /out:DNSServer.exe DNSServer.cs
csc /langversion:5 /out:TELNETServer.exe TELNETServer.cs
csc /langversion:5 /out:LogServer.exe LogServer.cs
csc /langversion:5 /out:LoggerHost.exe LoggerHost.cs
```

## Çalıştırma

Her uygulama kendi `.conf` dosyasından ayarlarını okur; dosya bulunamazsa kod içindeki varsayılan değerleri kullanır. Komut satırından IP adresi argümanı verilirse (ör. `HTTPServer.exe 127.0.0.8`) yapılandırma dosyasındaki IP değeri geçersiz kılınır. 80, 53 ve 23 gibi düşük numaralı portlar için yönetici yetkisi gerekebilir.

Ortak konsol komutları: `show ip`, `echo <mesaj>`, `exit`, `quit`. Ek olarak `LogServer` üzerinde `show logs`, `LoggerHost` üzerinde `log <mesaj>` komutları desteklenir.

Proje raporu kök dizindeki `BSM317_Proje_Raporu.pdf` dosyasındadır.
