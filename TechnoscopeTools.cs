// Technoscope BE Tools (Windows; BE = Broadcast Engineer)
// by Kamil Özgen · Technoscope — MIT License
// Yayın ve IP ağ mühendisleri için saha araçları: alt ağ, ST 2110 video/ses, timecode, referans fazı, NTP, DNS, ping, port.
// iOS uygulaması "Technoscope Tools" ile aynı hesaplar (Windows, .NET Framework 4.x, tek dosya, harici kütüphane yok)
// Komut satırı: --selftest [dosya]   ·   --ekran dosya.png tr|en|de acik|koyu [araç]
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("BE Tools")]
[assembly: AssemblyProduct("Technoscope BE Tools")]
[assembly: AssemblyCompany("Kamil Özgen · Technoscope")]
[assembly: AssemblyCopyright("© 2026 Kamil Özgen · Technoscope")]
[assembly: AssemblyDescription("Yayın ve IP ağ saha araçları")]
[assembly: AssemblyVersion("3.0.0.0")]
[assembly: AssemblyFileVersion("3.0.0.0")]

namespace Technoscope
{
    static class Dil
    {
        public static int K;
        public static readonly string[] Kodlar = { "tr", "en", "de" };
        public static readonly string[] Adlar = { "Türkçe", "English", "Deutsch" };
        public static string T(string tr, string en, string de) { return K == 1 ? en : K == 2 ? de : tr; }

        // Kayıtlı dil; yoksa Windows'un dili
        public static void Yukle(string dosya)
        {
            string w = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            K = w == "tr" ? 0 : w == "de" ? 2 : 1;
            try
            {
                if (File.Exists(dosya))
                    foreach (var s in File.ReadAllLines(dosya, Encoding.UTF8))
                        if (s.StartsWith("AYAR|dil|")) { int i = Array.IndexOf(Kodlar, s.Substring(9)); if (i >= 0) K = i; }
            }
            catch { }
        }

        public static string S(string anahtar)
        {
            string[] v;
            return Metinler.Tablo.TryGetValue(anahtar, out v) ? v[K] : anahtar;
        }
    }

    // iOS uygulamasıyla aynı anahtarlar; Windows'a özgü cümleler uyarlandı
    static class Metinler
    {
        public static readonly Dictionary<string, string[]> Tablo = new Dictionary<string, string[]>
        {
            { "app.subtitle", new[] { "Yayın ve IP ağ saha araçları", "Broadcast & IP network field tools", "Broadcast- & IP-Netzwerk-Feldtools" } },
            { "sec.calc", new[] { "Hesaplayıcılar", "Calculators", "Rechner" } },
            { "sec.net", new[] { "Ağ Araçları", "Network Tools", "Netzwerk-Tools" } },
            { "tool.subnet", new[] { "Alt Ağ / IP", "Subnet / IP", "Subnetz / IP" } },
            { "tool.video", new[] { "ST 2110-20 Video", "ST 2110-20 Video", "ST 2110-20 Video" } },
            { "tool.audio", new[] { "ST 2110-30 / AES67 Ses", "ST 2110-30 / AES67 Audio", "ST 2110-30 / AES67 Audio" } },
            { "tool.timecode", new[] { "Timecode", "Timecode", "Timecode" } },
            { "tool.refphase", new[] { "Referans Fazı (Genlock)", "Reference Phase (Genlock)", "Referenzphase (Genlock)" } },
            { "tool.ntp", new[] { "NTP Kontrol", "NTP Check", "NTP-Prüfung" } },
            { "tool.dns", new[] { "DNS Sorgu", "DNS Lookup", "DNS-Abfrage" } },
            { "tool.ping", new[] { "Ping", "Ping", "Ping" } },
            { "tool.port", new[] { "Port Testi", "Port Test", "Port-Test" } },
            { "act.update", new[] { "Güncellemeleri denetle", "Check for updates", "Nach Updates suchen" } },
            { "shortcut.done", new[] { "Masaüstüne BE Tools kısayolu oluşturuldu.", "The BE Tools shortcut was created on the desktop.", "Die Verknüpfung BE Tools wurde auf dem Desktop erstellt." } },
            { "shortcut.fail", new[] { "Kısayol oluşturulamadı:", "The shortcut could not be created:", "Die Verknüpfung konnte nicht erstellt werden:" } },
            { "update.latest", new[] { "Program güncel.", "The program is up to date.", "Das Programm ist aktuell." } },
            { "update.fail", new[] { "Güncelleme denetlenemedi. İnternet bağlantısını kontrol edin.", "Could not check for updates. Check the internet connection.", "Updates konnten nicht geprüft werden. Bitte die Internetverbindung prüfen." } },
            { "tool.manual", new[] { "Kılavuz", "Manual", "Handbuch" } },
            { "result", new[] { "Sonuç", "Result", "Ergebnis" } },
            { "invalid", new[] { "Geçersiz giriş", "Invalid input", "Ungültige Eingabe" } },
            { "yes", new[] { "Evet", "Yes", "Ja" } },
            { "no", new[] { "Hayır", "No", "Nein" } },
            { "copyhint", new[] { "Sonuç kutularındaki değeri seçip Ctrl+C ile kopyalayabilirsiniz.", "Select a value in a result box and press Ctrl+C to copy it.", "Wert im Ergebnisfeld markieren und mit Strg+C kopieren." } },

            { "subnet.hint", new[] { "IP adresini yazın, alt ağı listeden seçin. 10.0.0.5/16 ya da 10.0.0.5 255.255.0.0 yazarsanız önek kendiliğinden seçilir.",
                                     "Type the IP address and choose the subnet from the list. Typing 10.0.0.5/16 or 10.0.0.5 255.255.0.0 selects the prefix automatically.",
                                     "IP-Adresse eingeben und Subnetz in der Liste wählen. Mit 10.0.0.5/16 oder 10.0.0.5 255.255.0.0 wird das Präfix automatisch gewählt." } },
            { "subnet.prefix", new[] { "Alt ağ", "Subnet", "Subnetz" } },
            { "subnet.hostword", new[] { "host", "hosts", "Hosts" } },
            { "subnet.ip", new[] { "IP adresi", "IP address", "IP-Adresse" } },
            { "subnet.network", new[] { "Ağ adresi", "Network", "Netzadresse" } },
            { "subnet.broadcast", new[] { "Broadcast", "Broadcast", "Broadcast" } },
            { "subnet.mask", new[] { "Alt ağ maskesi", "Subnet mask", "Subnetzmaske" } },
            { "subnet.wildcard", new[] { "Wildcard", "Wildcard", "Wildcard" } },
            { "subnet.first", new[] { "İlk host", "First host", "Erster Host" } },
            { "subnet.last", new[] { "Son host", "Last host", "Letzter Host" } },
            { "subnet.hosts", new[] { "Kullanılabilir host", "Usable hosts", "Nutzbare Hosts" } },
            { "subnet.type", new[] { "Adres türü", "Address type", "Adresstyp" } },
            { "subnet.mcastmac", new[] { "Multicast MAC", "Multicast MAC", "Multicast-MAC" } },
            { "type.private", new[] { "Özel (RFC 1918)", "Private (RFC 1918)", "Privat (RFC 1918)" } },
            { "type.public", new[] { "Genel", "Public", "Öffentlich" } },
            { "type.multicast", new[] { "Multicast", "Multicast", "Multicast" } },
            { "type.ssm", new[] { "Multicast (SSM 232/8)", "Multicast (SSM 232/8)", "Multicast (SSM 232/8)" } },
            { "type.adminscope", new[] { "Multicast (yerel kapsam 239/8)", "Multicast (admin-scoped 239/8)", "Multicast (administrativ 239/8)" } },
            { "type.linklocal", new[] { "Link-local (169.254/16)", "Link-local (169.254/16)", "Link-local (169.254/16)" } },
            { "type.loopback", new[] { "Loopback", "Loopback", "Loopback" } },
            { "type.cgnat", new[] { "CGNAT (100.64/10)", "CGNAT (100.64/10)", "CGNAT (100.64/10)" } },

            { "video.res", new[] { "Çözünürlük", "Resolution", "Auflösung" } },
            { "video.rate", new[] { "Kare hızı", "Frame rate", "Bildrate" } },
            { "video.sampling", new[] { "Örnekleme", "Sampling", "Abtastung" } },
            { "video.payload", new[] { "Aktif video (yük)", "Active video (payload)", "Aktives Video (Nutzlast)" } },
            { "video.ip", new[] { "IP katmanı", "IP layer", "IP-Ebene" } },
            { "video.l2", new[] { "Ethernet (L2)", "Ethernet (L2)", "Ethernet (L2)" } },
            { "video.wire", new[] { "Hat üzerinde", "On the wire", "Auf der Leitung" } },
            { "video.pps", new[] { "Paket/s", "Packets/s", "Pakete/s" } },
            { "video.pktframe", new[] { "Paket/kare", "Packets/frame", "Pakete/Bild" } },
            { "video.fit", new[] { "Bağlantıya sığan akış", "Streams per link", "Streams pro Link" } },
            { "video.note", new[] { "ST 2110-20 yalnızca aktif görüntüyü taşır. Paket başına ~1200 bayt yük ve IP/UDP/RTP/RFC 4175 başlıkları varsayılmıştır; değerler yaklaşıktır.",
                                    "ST 2110-20 carries active video only. ~1200 byte payload per packet with IP/UDP/RTP/RFC 4175 headers assumed; values are approximate.",
                                    "ST 2110-20 überträgt nur aktives Video. Angenommen: ~1200 Byte Nutzlast pro Paket mit IP/UDP/RTP/RFC-4175-Headern; Werte sind Näherungen." } },

            { "audio.channels", new[] { "Kanal", "Channels", "Kanäle" } },
            { "audio.rate", new[] { "Örnekleme hızı", "Sample rate", "Abtastrate" } },
            { "audio.bits", new[] { "Bit derinliği", "Bit depth", "Bittiefe" } },
            { "audio.ptime", new[] { "Paket süresi", "Packet time", "Paketzeit" } },
            { "audio.samples", new[] { "Örnek/paket", "Samples/packet", "Samples/Paket" } },
            { "audio.payloadsize", new[] { "Yük boyutu", "Payload size", "Nutzlastgröße" } },
            { "audio.payload", new[] { "Ses yükü", "Audio payload", "Audio-Nutzlast" } },
            { "audio.mtu", new[] { "⚠ MTU aşılıyor: paket 1500 bayta sığmaz. Kanal sayısını ya da paket süresini düşürün.",
                                   "⚠ MTU exceeded: packet does not fit in 1500 bytes. Reduce channels or packet time.",
                                   "⚠ MTU überschritten: Paket passt nicht in 1500 Byte. Kanäle oder Paketzeit reduzieren." } },
            { "audio.note", new[] { "Değerler IP/UDP/RTP başlıkları dahil yaklaşık değerlerdir. AES67 varsayılanı: 48 kHz, 24 bit, 1 ms.",
                                    "Values include IP/UDP/RTP headers and are approximate. AES67 default: 48 kHz, 24 bit, 1 ms.",
                                    "Werte inkl. IP/UDP/RTP-Header, Näherungen. AES67-Standard: 48 kHz, 24 Bit, 1 ms." } },

            { "tc.rate", new[] { "Kare hızı", "Frame rate", "Bildrate" } },
            { "tc.op", new[] { "İşlem", "Operation", "Operation" } },
            { "tc.frames", new[] { "Kare", "Frames", "Bilder" } },
            { "tc.result", new[] { "Sonuç TC", "Result TC", "Ergebnis-TC" } },
            { "tc.realtime", new[] { "Gerçek süre", "Real time", "Echtzeit" } },
            { "tc.fromframes", new[] { "Kareden timecode'a", "Frames to timecode", "Bilder zu Timecode" } },
            { "tc.hint", new[] { "SS:DD:SN:KK biçiminde ya da 8 rakam olarak girin. Drop-frame (DF) gösteriminde son ayraç ; olur.",
                                 "Enter as HH:MM:SS:FF or 8 digits. Drop-frame (DF) uses ; as the last separator.",
                                 "Als HH:MM:SS:FF oder 8 Ziffern eingeben. Drop-Frame (DF) nutzt ; als letztes Trennzeichen." } },

            { "ref.delay", new[] { "Gecikme", "Delay", "Verzögerung" } },
            { "ref.format", new[] { "Referans / format", "Reference / format", "Referenz / Format" } },
            { "ref.lines_us", new[] { "Satır + µs", "Lines + µs", "Zeilen + µs" } },
            { "ref.lines_px", new[] { "Satır + piksel", "Lines + pixels", "Zeilen + Pixel" } },
            { "ref.lines_px_alt", new[] { "Alternatif yazım", "Alternative notation", "Alternative Schreibweise" } },
            { "ref.positive", new[] { "Pozitif eşdeğer (kare içinde)", "Positive equivalent (within frame)", "Positives Äquivalent (im Bild)" } },
            { "ref.info", new[] { "Format bilgisi", "Format info", "Formatinfo" } },
            { "ref.linedur", new[] { "Satır süresi", "Line duration", "Zeilendauer" } },
            { "ref.pixdur", new[] { "Piksel süresi", "Pixel duration", "Pixeldauer" } },
            { "ref.samples", new[] { "Piksel/satır (toplam)", "Pixels/line (total)", "Pixel/Zeile (gesamt)" } },
            { "ref.framedur", new[] { "Kare süresi", "Frame duration", "Bilddauer" } },
            { "ref.offset", new[] { "Piksel ofseti (cihaz)", "Pixel offset (device)", "Pixel-Offset (Gerät)" } },
            { "ref.offsethint", new[] { "Bazı cihazlar aynı zamanı birkaç piksel farklı gösterir; gerekirse bu ofsetle eşitleyin. Ofset, piksel sonuçlarına ve ters hesaba uygulanır.",
                                        "Some devices show the same time a few pixels differently; match them with this offset if needed. It is applied to pixel results and the reverse calculation.",
                                        "Manche Geräte zeigen dieselbe Zeit einige Pixel anders an; bei Bedarf mit diesem Offset angleichen. Er gilt für Pixelergebnisse und die Rückrechnung." } },
            { "ref.reverse", new[] { "Satır / pikselden zamana", "Lines / pixels to time", "Zeilen / Pixel zu Zeit" } },
            { "ref.lines", new[] { "Satır", "Lines", "Zeilen" } },
            { "ref.pixels", new[] { "Piksel", "Pixels", "Pixel" } },
            { "ref.time", new[] { "Zaman", "Time", "Zeit" } },
            { "ref.levels", new[] { "Seviyelerim", "My levels", "Meine Ebenen" } },
            { "ref.levelname", new[] { "Seviye adı (örn. Kaynaklar)", "Level name (e.g. Sources)", "Ebenenname (z. B. Quellen)" } },
            { "ref.add", new[] { "Mevcut gecikmeyle ekle", "Add with current delay", "Mit aktueller Verzögerung hinzufügen" } },
            { "ref.delete", new[] { "Sil", "Delete", "Löschen" } },
            { "ref.levelshint", new[] { "Bir seviyeye çift tıklayınca gecikme o değere ayarlanır. Silmek için seçip Sil'e basın.",
                                        "Double-click a level to set the delay to it. To delete, select it and click Delete.",
                                        "Doppelklick auf eine Ebene übernimmt ihre Verzögerung. Zum Löschen markieren und auf Löschen klicken." } },
            { "ref.note", new[] { "İşaret girdiğiniz gecikmeyle aynıdır (− = öne alınmış). Cihazınızın işaret yönüne göre kullanın.",
                                  "The sign follows your delay (− = advanced). Apply according to your device's sign convention.",
                                  "Das Vorzeichen folgt Ihrer Verzögerung (− = vorgezogen). Gemäß der Vorzeichenkonvention des Geräts anwenden." } },

            { "net.host", new[] { "Sunucu", "Server", "Server" } },
            { "net.target", new[] { "Hedef (IP veya ad)", "Target (IP or name)", "Ziel (IP oder Name)" } },
            { "net.query", new[] { "Sorgula", "Query", "Abfragen" } },
            { "net.start", new[] { "Başlat", "Start", "Starten" } },
            { "net.stop", new[] { "Durdur", "Stop", "Stopp" } },
            { "net.test", new[] { "Test et", "Test", "Testen" } },
            { "net.busy", new[] { "Bekleniyor…", "Waiting…", "Warte…" } },
            { "net.timeout", new[] { "Zaman aşımı — yanıt yok", "Timed out — no response", "Zeitüberschreitung — keine Antwort" } },
            { "net.refused", new[] { "Yanıt yok — cihaz bu portu kapalı bildirdi", "No response — the device reported the port as closed", "Keine Antwort — das Gerät meldet den Port als geschlossen" } },
            { "net.resolvefail", new[] { "Ad çözülemedi", "Could not resolve name", "Name nicht auflösbar" } },
            { "net.badreply", new[] { "Geçersiz yanıt", "Invalid reply", "Ungültige Antwort" } },

            { "ntp.offset", new[] { "Saat farkı", "Offset", "Abweichung" } },
            { "ntp.delay", new[] { "Gidiş-dönüş gecikmesi", "Round-trip delay", "Umlaufverzögerung" } },
            { "ntp.stratum", new[] { "Stratum", "Stratum", "Stratum" } },
            { "ntp.refid", new[] { "Referans", "Reference ID", "Referenz-ID" } },
            { "ntp.servertime", new[] { "Sunucu saati (UTC)", "Server time (UTC)", "Serverzeit (UTC)" } },
            { "ntp.leap", new[] { "Artık saniye", "Leap indicator", "Schaltsekunde" } },
            { "ntp.rootdelay", new[] { "Kök gecikmesi", "Root delay", "Root-Verzögerung" } },
            { "ntp.rootdisp", new[] { "Kök dağılımı", "Root dispersion", "Root-Dispersion" } },
            { "ntp.version", new[] { "NTP sürümü", "NTP version", "NTP-Version" } },
            { "ntp.good", new[] { "✓ İyi: bu bilgisayarla fark 10 ms altında", "✓ Good: offset to this computer below 10 ms", "✓ Gut: Abweichung zu diesem Computer unter 10 ms" } },
            { "ntp.warn", new[] { "⚠ Dikkat: fark 10–100 ms arası", "⚠ Caution: offset between 10–100 ms", "⚠ Achtung: Abweichung 10–100 ms" } },
            { "ntp.bad", new[] { "✗ Sorunlu: fark 100 ms üzerinde", "✗ Problem: offset above 100 ms", "✗ Problem: Abweichung über 100 ms" } },
            { "ntp.unsync", new[] { "⚠ Sunucu senkronize değil (stratum 16 / leap 3)", "⚠ Server is not synchronized (stratum 16 / leap 3)", "⚠ Server nicht synchronisiert (Stratum 16 / Leap 3)" } },
            { "ntp.kod", new[] { "✗ Sunucu isteği reddetti (Kiss-o'-Death)", "✗ Server refused the request (Kiss-o'-Death)", "✗ Server hat abgelehnt (Kiss-o'-Death)" } },
            { "ntp.note", new[] { "Pozitif fark: sunucu saati bu bilgisayardan ileride.", "Positive offset: server clock is ahead of this computer.", "Positive Abweichung: Serveruhr geht diesem Computer voraus." } },
            { "leap.0", new[] { "Yok", "None", "Keine" } },
            { "leap.1", new[] { "+1 s (son dakika 61 s)", "+1 s (last minute 61 s)", "+1 s (letzte Minute 61 s)" } },
            { "leap.2", new[] { "−1 s (son dakika 59 s)", "−1 s (last minute 59 s)", "−1 s (letzte Minute 59 s)" } },
            { "leap.3", new[] { "Senkron değil", "Unsynchronized", "Nicht synchronisiert" } },

            { "dns.server", new[] { "DNS sunucusu (boş = sistem)", "DNS server (empty = system)", "DNS-Server (leer = System)" } },
            { "dns.serverhint", new[] { "Sunucu boş bırakılırsa Windows'un çözümleyicisi kullanılır (yalnız A/AAAA/PTR). Kendi DNS sunucunuzu test etmek için IP adresini girin.",
                                        "If the server is empty, the Windows resolver is used (A/AAAA/PTR only). Enter an IP to test your own DNS server.",
                                        "Ohne Server wird der Windows-Resolver genutzt (nur A/AAAA/PTR). IP eintragen, um den eigenen DNS-Server zu testen." } },
            { "dns.name", new[] { "Ad veya IP", "Name or IP", "Name oder IP" } },
            { "dns.type", new[] { "Kayıt türü", "Record type", "Eintragstyp" } },
            { "dns.rcode", new[] { "Yanıt kodu", "Response code", "Antwortcode" } },
            { "dns.time", new[] { "Yanıt süresi", "Response time", "Antwortzeit" } },
            { "dns.auth", new[] { "Yetkili yanıt (AA)", "Authoritative (AA)", "Autoritativ (AA)" } },
            { "dns.answers", new[] { "Kayıtlar", "Records", "Einträge" } },
            { "dns.noanswer", new[] { "Kayıt yok", "No records", "Keine Einträge" } },
            { "dns.truncated", new[] { "⚠ Yanıt kırpıldı (TC): tam yanıt için TCP gerekir", "⚠ Reply truncated (TC): full answer needs TCP", "⚠ Antwort gekürzt (TC): vollständige Antwort braucht TCP" } },
            { "dns.systemonly", new[] { "Bu kayıt türü için bir DNS sunucusu girin.", "Enter a DNS server for this record type.", "Für diesen Eintragstyp einen DNS-Server angeben." } },
            { "dns.system", new[] { "Sistem çözümleyicisi", "System resolver", "System-Resolver" } },

            { "ping.count", new[] { "Sayı", "Count", "Anzahl" } },
            { "ping.sent", new[] { "Gönderilen", "Sent", "Gesendet" } },
            { "ping.recv", new[] { "Alınan", "Received", "Empfangen" } },
            { "ping.loss", new[] { "Kayıp", "Loss", "Verlust" } },
            { "ping.rtt", new[] { "min / ort / maks", "min / avg / max", "min / Ø / max" } },
            { "ping.lost", new[] { "zaman aşımı", "timeout", "Zeitüberschreitung" } },
            { "ping.note", new[] { "Bazı cihazlar ve güvenlik duvarları ping'e cevap vermez; cevap yoksa Port Testi ile de deneyin.",
                                   "Some devices and firewalls do not answer ping; if there is no reply, also try the Port Test.",
                                   "Manche Geräte und Firewalls antworten nicht auf Ping; ohne Antwort auch den Port-Test versuchen." } },

            { "port.port", new[] { "Port", "Port", "Port" } },
            { "port.common", new[] { "Sık kullanılan portlar", "Common ports", "Häufige Ports" } },
            { "port.open", new[] { "✓ Açık", "✓ Open", "✓ Offen" } },
            { "port.closed", new[] { "✗ Kapalı (bağlantı reddedildi)", "✗ Closed (connection refused)", "✗ Geschlossen (Verbindung abgelehnt)" } },
            { "port.noanswer", new[] { "? Yanıt yok (filtreli olabilir)", "? No answer (may be filtered)", "? Keine Antwort (evtl. gefiltert)" } },
            { "port.tcponly", new[] { "Yalnız TCP portları test edilebilir.", "Only TCP ports can be tested.", "Nur TCP-Ports können getestet werden." } },
            { "port.time", new[] { "Bağlantı süresi", "Connect time", "Verbindungszeit" } },
        };
    }

    // Koyu / açık tema. İlk açılışta Windows'un temasına uyar, sonra seçim hatırlanır.
    static class Tema
    {
        public static bool Koyu;

        public static Color Zemin { get { return Koyu ? Color.FromArgb(28, 30, 34) : Color.FromArgb(244, 247, 251); } }
        public static Color Yuzey { get { return Koyu ? Color.FromArgb(38, 41, 46) : Color.White; } }
        public static Color Giris { get { return Koyu ? Color.FromArgb(22, 24, 28) : Color.White; } }
        public static Color Dugme { get { return Koyu ? Color.FromArgb(54, 58, 66) : SystemColors.Control; } }
        public static Color Kenar { get { return Koyu ? Color.FromArgb(78, 84, 94) : Color.FromArgb(200, 205, 212); } }
        public static Color Metin { get { return Koyu ? Color.FromArgb(228, 232, 238) : Color.FromArgb(40, 50, 65); } }
        public static Color Ikincil { get { return Koyu ? Color.FromArgb(160, 170, 185) : Color.FromArgb(60, 70, 85); } }
        public static Color Yesil { get { return Koyu ? Color.FromArgb(95, 210, 135) : Color.FromArgb(20, 130, 70); } }
        public static Color Kirmizi { get { return Koyu ? Color.FromArgb(255, 120, 120) : Color.FromArgb(200, 40, 40); } }
        public static Color Turuncu { get { return Koyu ? Color.FromArgb(255, 180, 80) : Color.FromArgb(200, 110, 0); } }
        public static Color Secili { get { return Koyu ? Color.FromArgb(30, 90, 160) : Color.FromArgb(220, 235, 252); } }
        public static Color SeciliMetin { get { return Koyu ? Color.White : Color.FromArgb(10, 70, 150); } }
        public static readonly Color Mavi = Color.FromArgb(30, 144, 255);
        public static readonly Color Baslik = Color.FromArgb(8, 16, 32);
        public static readonly Color IkincilAcik = Color.FromArgb(60, 70, 85);

        // Kayıtlı tema; yoksa Windows'un "uygulama modu"
        public static void Yukle(string dosya)
        {
            Koyu = false;
            try
            {
                using (var k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    var v = k == null ? null : k.GetValue("AppsUseLightTheme");
                    if (v is int) Koyu = (int)v == 0;
                }
            }
            catch { }
            try
            {
                if (File.Exists(dosya))
                    foreach (var s in File.ReadAllLines(dosya, Encoding.UTF8))
                        if (s.StartsWith("AYAR|tema|")) Koyu = s.Substring(10) == "koyu";
            }
            catch { }
        }

        public static string AyarSatiri() { return "AYAR|tema|" + (Koyu ? "koyu" : "acik"); }

        // Başlıktaki ☾ / ☀ düğmesi
        public static Button Dugmesi(Point konum, Action degisti)
        {
            var b = new Button
            {
                Text = Koyu ? "☀" : "☾", Location = konum, Size = new Size(30, 24), Tag = "sabit",
                FlatStyle = FlatStyle.Flat, BackColor = Baslik, ForeColor = Color.White, Cursor = Cursors.Hand,
                Font = new Font("Segoe UI Symbol", 10f), TabStop = false
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(70, 90, 120);
            new ToolTip().SetToolTip(b, Koyu ? Dil.T("Açık tema", "Light theme", "Helles Design") : Dil.T("Koyu tema", "Dark theme", "Dunkles Design"));
            b.Click += (o, e) => { Koyu = !Koyu; degisti(); };
            return b;
        }

        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int val, int size);
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)] static extern int SetWindowTheme(IntPtr h, string app, string id);

        static void TutamactaCalistir(Control c, Action<Control> is_)
        {
            if (c.IsHandleCreated) { try { is_(c); } catch { } }
            else c.HandleCreated += (o, e) => { try { is_(c); } catch { } };
        }

        // Pencereyi ve içindeki her şeyi seçili temaya boya
        public static void Uygula(Form f)
        {
            f.BackColor = Zemin; f.ForeColor = Metin;
            if (Koyu)
                TutamactaCalistir(f, c =>
                {
                    int v = 1;
                    if (DwmSetWindowAttribute(c.Handle, 20, ref v, 4) != 0) DwmSetWindowAttribute(c.Handle, 19, ref v, 4);
                });
            foreach (Control c in f.Controls) Boya(c);
        }

        static void KoyuKaydirma(Control c)
        {
            if (Koyu) TutamactaCalistir(c, k => SetWindowTheme(k.Handle, "DarkMode_Explorer", null));
        }

        public static void Boya(Control c)
        {
            if ("baslik".Equals(c.Tag) || "sabit".Equals(c.Tag)) return;
            if (c is SonucKutusu) { c.BackColor = Yuzey; c.ForeColor = Metin; }
            else if (c is Button)
            {
                var b = (Button)c;
                if (Koyu) { b.FlatStyle = FlatStyle.Flat; b.BackColor = Dugme; b.ForeColor = Metin; b.FlatAppearance.BorderColor = Kenar; }
            }
            else if (c is TextBox)
            {
                c.BackColor = Giris; c.ForeColor = Metin;
                if (Koyu) ((TextBox)c).BorderStyle = BorderStyle.FixedSingle;
                KoyuKaydirma(c);
            }
            else if (c is ComboBox)
            {
                c.BackColor = Giris; c.ForeColor = Metin;
                if (Koyu) ((ComboBox)c).FlatStyle = FlatStyle.Flat;
            }
            else if (c is ListBox) { c.BackColor = Giris; c.ForeColor = Metin; if (Koyu) ((ListBox)c).BorderStyle = BorderStyle.FixedSingle; KoyuKaydirma(c); }
            else if (c is CheckBox || c is RadioButton) c.ForeColor = Metin;
            else if (c is LinkLabel) { }
            else if (c is Label)
            {
                if (!"renkli".Equals(c.Tag)) c.ForeColor = c.ForeColor.ToArgb() == IkincilAcik.ToArgb() ? Ikincil : Metin;
            }
            else if (c is NumericUpDown) { c.BackColor = Giris; c.ForeColor = Metin; if (Koyu) ((NumericUpDown)c).BorderStyle = BorderStyle.FixedSingle; }
            else if (c is Panel) { c.BackColor = Yuzey; KoyuKaydirma(c); }
            foreach (Control k in c.Controls) Boya(k);
        }
    }

    // Seçilip kopyalanabilen salt okunur sonuç kutusu
    class SonucKutusu : TextBox
    {
        public SonucKutusu()
        {
            ReadOnly = true; BorderStyle = BorderStyle.None; TabStop = false;
            Font = new Font("Consolas", 10.5f);
        }
    }

    // ================= Ayarlar (girilen değerler hatırlanır) =================
    static class Ayar
    {
        static readonly Dictionary<string, string> d = new Dictionary<string, string>();
        public static bool Kapali; // ekran görüntüsü / test: dosyaya dokunma

        public static void Yukle(string dosya)
        {
            d.Clear();
            if (Kapali) return;
            try
            {
                if (File.Exists(dosya))
                    foreach (var s in File.ReadAllLines(dosya, Encoding.UTF8))
                    {
                        var p = s.Split(new[] { '|' }, 3);
                        if (p.Length == 3 && p[0] == "T") d[p[1]] = p[2].Replace('\t', '\n');
                    }
            }
            catch { }
        }

        public static string Al(string k, string v) { string x; return k != null && d.TryGetValue(k, out x) ? x : v; }
        public static int AlSayi(string k, int v) { int x; return int.TryParse(Al(k, ""), out x) ? x : v; }
        public static void Koy(string k, string v) { if (k != null) d[k] = v ?? ""; }

        public static void Kaydet(string dosya)
        {
            if (Kapali) return;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(dosya));
                var l = new List<string> { "AYAR|dil|" + Dil.Kodlar[Dil.K], Tema.AyarSatiri() };
                foreach (var kv in d) l.Add("T|" + kv.Key + "|" + kv.Value.Replace('\r', ' ').Replace('\n', '\t'));
                File.WriteAllLines(dosya, l, Encoding.UTF8);
            }
            catch { }
        }
    }

    // ================= Hesaplar (iOS uygulamasıyla birebir) =================
    static class Bicim
    {
        public static readonly CultureInfo C = CultureInfo.InvariantCulture;
        public static string F(double v, string f) { return v.ToString(f, C); }
        public static string Isaretli(int n) { return (n >= 0 ? "+" : "") + n.ToString(C); }
        public static string Isaretli(double v, string f) { return (v >= 0 ? "+" : "") + v.ToString(f, C); }
        public static string LP(int l, int p) { return Isaretli(l) + " L / " + Isaretli(p) + " P"; }

        public static string Bps(double b)
        {
            if (b >= 1e9) return F(b / 1e9, "0.000") + " Gb/s";
            if (b >= 1e6) return F(b / 1e6, "0.000") + " Mb/s";
            return F(b / 1e3, "0.0") + " kb/s";
        }

        public static string Ms(double saniye, bool isaretli = false)
        {
            double ms = saniye * 1000;
            return (isaretli ? Isaretli(ms, "0.000") : F(ms, "0.000")) + " ms";
        }

        public static string Sure(double saniye, bool negatif = false)
        {
            long t = (long)Math.Round(saniye * 1000, MidpointRounding.AwayFromZero);
            long h = t / 3600000, m = (t / 60000) % 60, s = (t / 1000) % 60, ms = t % 1000;
            return (negatif ? "−" : "") + h.ToString("00", C) + ":" + m.ToString("00", C) + ":" + s.ToString("00", C) + "." + ms.ToString("000", C);
        }

        public static int Yuvarla(double v) { return (int)Math.Round(v, MidpointRounding.AwayFromZero); }

        public static double? Ondalik(string s)
        {
            double v;
            string t = (s ?? "").Trim().Replace(",", ".").Replace("−", "-");
            return double.TryParse(t, NumberStyles.Float, C, out v) ? v : (double?)null;
        }

        public static int? Tam(string s)
        {
            int v;
            string t = (s ?? "").Trim().Replace("+", "").Replace("−", "-");
            return int.TryParse(t, NumberStyles.Integer, C, out v) ? v : (int?)null;
        }
    }

    class AltAgSonuc { public uint Ip, Maske, Ag, Yayin, Ilk, Son; public int Cidr; public ulong Host; }

    static class AltAg
    {
        public static uint? IPv4(string s)
        {
            var p = (s ?? "").Trim().Split('.');
            if (p.Length != 4) return null;
            uint v = 0;
            foreach (var x in p)
            {
                if (x.Length == 0 || x.Length > 3 || !x.All(ch => ch >= '0' && ch <= '9')) return null;
                uint n = uint.Parse(x, CultureInfo.InvariantCulture);
                if (n > 255) return null;
                v = (v << 8) | n;
            }
            return v;
        }

        public static string Yazi(uint v) { return (v >> 24 & 255) + "." + (v >> 16 & 255) + "." + (v >> 8 & 255) + "." + (v & 255); }
        public static uint Maske(int c) { return c <= 0 ? 0u : (c >= 32 ? uint.MaxValue : uint.MaxValue << (32 - c)); }
        static int BitSay(uint v) { int n = 0; while (v != 0) { n += (int)(v & 1); v >>= 1; } return n; }

        public static AltAgSonuc Hesapla(string giris)
        {
            var parcalar = (giris ?? "").Trim().Replace(" ", "/").Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            if (parcalar.Length != 2) return null;
            var ip = IPv4(parcalar[0]);
            if (ip == null) return null;
            int cidr, c;
            if (int.TryParse(parcalar[1], NumberStyles.None, CultureInfo.InvariantCulture, out c) && c >= 0 && c <= 32) cidr = c;
            else
            {
                var m = IPv4(parcalar[1]);
                if (m == null) return null;
                int b = BitSay(m.Value);
                if (Maske(b) != m.Value) return null;
                cidr = b;
            }
            uint mask = Maske(cidr), net = ip.Value & mask, bc = net | ~mask;
            var r = new AltAgSonuc { Ip = ip.Value, Cidr = cidr, Maske = mask, Ag = net, Yayin = bc };
            if (cidr == 32) { r.Host = 1; r.Ilk = net; r.Son = net; }
            else if (cidr == 31) { r.Host = 2; r.Ilk = net; r.Son = bc; }
            else { r.Host = (ulong)(bc - net) - 1; r.Ilk = net + 1; r.Son = bc - 1; }
            return r;
        }

        public static ulong HostSayisi(int c)
        {
            if (c >= 32) return 1;
            if (c == 31) return 2;
            return (1UL << (32 - Math.Max(0, c))) - 2;
        }

        public static string TurAnahtari(uint ip)
        {
            if (ip >> 24 == 127) return "type.loopback";
            if (ip >> 24 == 10 || (ip & 0xFFF00000) == 0xAC100000 || (ip & 0xFFFF0000) == 0xC0A80000) return "type.private";
            if ((ip & 0xFFFF0000) == 0xA9FE0000) return "type.linklocal";
            if ((ip & 0xFFC00000) == 0x64400000) return "type.cgnat";
            if (ip >> 24 == 232) return "type.ssm";
            if (ip >> 24 == 239) return "type.adminscope";
            if (ip >> 28 == 0xE) return "type.multicast";
            return "type.public";
        }

        public static bool Multicast(uint ip) { return ip >> 28 == 0xE; }

        public static string MulticastMac(uint ip)
        {
            uint d = ip & 0x7FFFFF;
            return string.Format("01:00:5E:{0:X2}:{1:X2}:{2:X2}", (d >> 16) & 0x7F, (d >> 8) & 0xFF, d & 0xFF);
        }
    }

    class Cozunurluk { public string Ad; public int W, H; }
    class VideoHizi { public string Ad; public double Fps; }
    class Ornekleme { public string Ad; public double BitPiksel; public int PgBayt, PgPiksel; }
    class VideoSonuc { public double Yuk, Ip, L2, Hat, Pps; public int PaketKare; }
    class PaketSuresi { public string Ad; public double Sn; }
    class SesSonuc { public int OrnekPaket, YukBayt; public double Pps, Yuk, Ip, L2, Hat; public bool MtuSigar; }

    static class Yayin
    {
        public static readonly Cozunurluk[] Cozunurlukler =
        {
            new Cozunurluk { Ad = "1280×720", W = 1280, H = 720 },
            new Cozunurluk { Ad = "1920×1080", W = 1920, H = 1080 },
            new Cozunurluk { Ad = "3840×2160 (UHD)", W = 3840, H = 2160 },
        };

        // Geçmeli formatlarda (i) kare hızı alan hızının yarısıdır; toplam piksel aynıdır.
        public static readonly VideoHizi[] Hizlar =
        {
            new VideoHizi { Ad = "23.98p", Fps = 24000.0 / 1001.0 }, new VideoHizi { Ad = "24p", Fps = 24 }, new VideoHizi { Ad = "25p", Fps = 25 },
            new VideoHizi { Ad = "29.97p", Fps = 30000.0 / 1001.0 }, new VideoHizi { Ad = "30p", Fps = 30 }, new VideoHizi { Ad = "50i", Fps = 25 },
            new VideoHizi { Ad = "59.94i", Fps = 30000.0 / 1001.0 }, new VideoHizi { Ad = "50p", Fps = 50 }, new VideoHizi { Ad = "59.94p", Fps = 60000.0 / 1001.0 },
            new VideoHizi { Ad = "60p", Fps = 60 },
        };

        public static readonly Ornekleme[] Orneklemeler =
        {
            new Ornekleme { Ad = "4:2:2 8-bit", BitPiksel = 16, PgBayt = 4, PgPiksel = 2 },
            new Ornekleme { Ad = "4:2:2 10-bit", BitPiksel = 20, PgBayt = 5, PgPiksel = 2 },
            new Ornekleme { Ad = "4:2:2 12-bit", BitPiksel = 24, PgBayt = 6, PgPiksel = 2 },
            new Ornekleme { Ad = "4:4:4 10-bit", BitPiksel = 30, PgBayt = 15, PgPiksel = 4 },
            new Ornekleme { Ad = "4:4:4 12-bit", BitPiksel = 36, PgBayt = 9, PgPiksel = 2 },
        };

        const int VideoYuk = 1200, IpUdpRtp = 20 + 8 + 12, Rfc4175 = 2 + 6, EthL2 = 14 + 4, EthHat = 8 + 12;

        public static VideoSonuc Video(int w, int h, double fps, Ornekleme s)
        {
            double kareBayt = (double)(w * h) / s.PgPiksel * s.PgBayt;
            double paketYuk = (VideoYuk / s.PgBayt) * s.PgBayt;
            int paket = (int)Math.Ceiling(kareBayt / paketYuk);
            double bas = IpUdpRtp + Rfc4175;
            var r = new VideoSonuc { PaketKare = paket, Pps = paket * fps };
            r.Yuk = (double)w * h * fps * s.BitPiksel;
            r.Ip = (kareBayt + paket * bas) * 8 * fps;
            r.L2 = r.Ip + (double)paket * EthL2 * 8 * fps;
            r.Hat = r.L2 + (double)paket * EthHat * 8 * fps;
            return r;
        }

        public static readonly PaketSuresi[] PaketSureleri =
        {
            new PaketSuresi { Ad = "1 ms", Sn = 0.001 }, new PaketSuresi { Ad = "333 µs", Sn = 1.0 / 3000.0 },
            new PaketSuresi { Ad = "250 µs", Sn = 0.00025 }, new PaketSuresi { Ad = "125 µs", Sn = 0.000125 },
        };
        public static readonly int[] OrneklemeHizlari = { 44100, 48000, 96000 };
        public static readonly int[] BitDerinlikleri = { 16, 24 };

        public static SesSonuc Ses(int kanal, int hiz, int bit, double ptime)
        {
            int ornek = Math.Max(1, Bicim.Yuvarla(hiz * ptime));
            int yuk = kanal * (bit / 8) * ornek;
            double pps = (double)hiz / ornek;
            var r = new SesSonuc { OrnekPaket = ornek, YukBayt = yuk, Pps = pps, MtuSigar = yuk + IpUdpRtp <= 1500 };
            r.Yuk = yuk * 8.0 * pps;
            r.Ip = (yuk + IpUdpRtp) * 8.0 * pps;
            r.L2 = r.Ip + EthL2 * 8.0 * pps;
            r.Hat = r.L2 + EthHat * 8.0 * pps;
            return r;
        }
    }

    class TcHizi { public string Ad; public int Fps; public bool Drop; public double Gercek; }

    static class Timecode
    {
        public static readonly TcHizi[] Hizlar =
        {
            new TcHizi { Ad = "23.976 (NDF)", Fps = 24, Gercek = 24000.0 / 1001.0 }, new TcHizi { Ad = "24", Fps = 24, Gercek = 24 },
            new TcHizi { Ad = "25", Fps = 25, Gercek = 25 }, new TcHizi { Ad = "29.97 DF", Fps = 30, Drop = true, Gercek = 30000.0 / 1001.0 },
            new TcHizi { Ad = "29.97 NDF", Fps = 30, Gercek = 30000.0 / 1001.0 }, new TcHizi { Ad = "30", Fps = 30, Gercek = 30 },
            new TcHizi { Ad = "50", Fps = 50, Gercek = 50 }, new TcHizi { Ad = "59.94 DF", Fps = 60, Drop = true, Gercek = 60000.0 / 1001.0 },
            new TcHizi { Ad = "59.94 NDF", Fps = 60, Gercek = 60000.0 / 1001.0 }, new TcHizi { Ad = "60", Fps = 60, Gercek = 60 },
        };

        static int Atlanan(TcHizi r) { return r.Fps / 15; }   // 30 → 2, 60 → 4

        public static int GunlukKare(TcHizi r)
        {
            if (r.Drop) return (r.Fps * 600 - Atlanan(r) * 9) * 144;
            return r.Fps * 86400;
        }

        static int Kareye(int h, int m, int s, int f, TcHizi r)
        {
            int kare = (h * 3600 + m * 60 + s) * r.Fps + f;
            if (r.Drop) { int dk = 60 * h + m; kare -= Atlanan(r) * (dk - dk / 10); }
            return kare;
        }

        public static int? Coz(string giris, TcHizi r)
        {
            string s = (giris ?? "").Trim();
            var p = new List<int>();
            var parca = s.Split(new[] { ':', ';', '.', ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (parca.Length == 4)
            {
                foreach (var x in parca) { if (!x.All(ch => ch >= '0' && ch <= '9') || x.Length > 6) return null; p.Add(int.Parse(x, CultureInfo.InvariantCulture)); }
            }
            else if (parca.Length == 1 && s.Length == 8 && s.All(ch => ch >= '0' && ch <= '9'))
            {
                for (int i = 0; i < 8; i += 2) p.Add(int.Parse(s.Substring(i, 2), CultureInfo.InvariantCulture));
            }
            else return null;
            int h = p[0], m = p[1], sn = p[2], f = p[3];
            if (h < 0 || h >= 24 || m < 0 || m >= 60 || sn < 0 || sn >= 60 || f < 0 || f >= r.Fps) return null;
            if (r.Drop && sn == 0 && m % 10 != 0 && f < Atlanan(r)) return null;
            return Kareye(h, m, sn, f, r);
        }

        public static string Yazi(int giris, TcHizi r)
        {
            int gun = GunlukKare(r);
            int kare = ((giris % gun) + gun) % gun;
            if (r.Drop)
            {
                int d = Atlanan(r), on = r.Fps * 600 - d * 9, dk = r.Fps * 60 - d;
                int onlar = kare / on, kalan = kare % on;
                if (kalan > d) kare += d * 9 * onlar + d * ((kalan - d) / dk);
                else kare += d * 9 * onlar;
            }
            int f = kare % r.Fps, top = kare / r.Fps;
            var C = CultureInfo.InvariantCulture;
            return (top / 3600).ToString("00", C) + ":" + ((top / 60) % 60).ToString("00", C) + ":" + (top % 60).ToString("00", C) + (r.Drop ? ";" : ":") + f.ToString("00", C);
        }
    }

    class RefFormat
    {
        public string Ad; public double KareHizi; public int Satir, Ornek;
        public double SatirUs { get { return 1e6 / (KareHizi * Satir); } }
        public double PikselUs { get { return SatirUs / Ornek; } }
        public double KareUs { get { return 1e6 / KareHizi; } }
    }

    class RefFaz { public int Satir, Piksel; public double KalanUs; public int? AltSatir, AltPiksel; }

    class RefSeviye { public string Ad; public double Ms; }

    static class Referans
    {
        public static readonly RefFormat[] Formatlar =
        {
            new RefFormat { Ad = "BB 625/50 (PAL)", KareHizi = 25, Satir = 625, Ornek = 864 },
            new RefFormat { Ad = "BB 525/59.94 (NTSC)", KareHizi = 30000.0 / 1001.0, Satir = 525, Ornek = 858 },
            new RefFormat { Ad = "720p50", KareHizi = 50, Satir = 750, Ornek = 1980 },
            new RefFormat { Ad = "720p59.94", KareHizi = 60000.0 / 1001.0, Satir = 750, Ornek = 1650 },
            new RefFormat { Ad = "1080i50 (HD-SDI)", KareHizi = 25, Satir = 1125, Ornek = 2640 },
            new RefFormat { Ad = "1080i59.94 (HD-SDI)", KareHizi = 30000.0 / 1001.0, Satir = 1125, Ornek = 2200 },
            new RefFormat { Ad = "1080p50 (3G-SDI)", KareHizi = 50, Satir = 1125, Ornek = 2640 },
            new RefFormat { Ad = "1080p59.94 (3G-SDI)", KareHizi = 60000.0 / 1001.0, Satir = 1125, Ornek = 2200 },
            new RefFormat { Ad = "2160p50 (12G-SDI)", KareHizi = 50, Satir = 2250, Ornek = 5280 },
            new RefFormat { Ad = "2160p59.94 (12G-SDI)", KareHizi = 60000.0 / 1001.0, Satir = 2250, Ornek = 4400 },
        };

        // Zamanı satır + kalan süre/piksel olarak ifade eder. Satır sayısı sıfıra doğru kesilir;
        // alternatif yazımda bir satır daha ileri gidilip kalan ters işaretli pikselle telafi edilir.
        public static RefFaz Faz(double gecikmeUs, RefFormat f, int ofset = 0)
        {
            double satirUs = f.SatirUs, pikUs = f.PikselUs;
            int satir = (int)Math.Truncate(gecikmeUs / satirUs);
            double kalan = gecikmeUs - satir * satirUs;
            int px = Bicim.Yuvarla(kalan / pikUs);
            if (Math.Abs(px) >= f.Ornek)
            {
                satir += px > 0 ? 1 : -1;
                kalan = gecikmeUs - satir * satirUs;
                px = Bicim.Yuvarla(kalan / pikUs);
            }
            var r = new RefFaz { Satir = satir, KalanUs = kalan, Piksel = px + ofset };
            if (px != 0)
            {
                int l2 = satir + (gecikmeUs < 0 ? -1 : 1);
                r.AltSatir = l2;
                r.AltPiksel = Bicim.Yuvarla((gecikmeUs - l2 * satirUs) / pikUs) + ofset;
            }
            return r;
        }

        public static double ZamanUs(int satir, int piksel, RefFormat f, int ofset = 0) { return satir * f.SatirUs + (piksel - ofset) * f.PikselUs; }

        // Negatif gecikmenin bir kare içindeki pozitif karşılığı
        public static double PozitifUs(double gecikmeUs, RefFormat f)
        {
            double m = gecikmeUs % f.KareUs;
            return m < 0 ? m + f.KareUs : m;
        }

        public static List<RefSeviye> SeviyeCoz(string s)
        {
            var l = new List<RefSeviye>();
            foreach (var satir in (s ?? "").Split('\n'))
            {
                var p = satir.Split(new[] { '|' }, 2);
                double ms;
                if (p.Length == 2 && double.TryParse(p[1], NumberStyles.Float, CultureInfo.InvariantCulture, out ms)) l.Add(new RefSeviye { Ad = p[0], Ms = ms });
            }
            return l;
        }

        public static string SeviyeYaz(List<RefSeviye> l)
        {
            return string.Join("\n", l.Select(x => x.Ad.Replace("|", "/").Replace("\n", " ") + "|" + x.Ms.ToString("R", CultureInfo.InvariantCulture)));
        }
    }

    // ================= Ağ araçları =================
    static class Bayt
    {
        public static int U16(byte[] d, int i) { return d[i] << 8 | d[i + 1]; }
        public static uint U32(byte[] d, int i) { return (uint)d[i] << 24 | (uint)d[i + 1] << 16 | (uint)d[i + 2] << 8 | d[i + 3]; }
        public static void Yaz32(byte[] d, int i, uint v) { d[i] = (byte)(v >> 24); d[i + 1] = (byte)(v >> 16); d[i + 2] = (byte)(v >> 8); d[i + 3] = (byte)v; }
    }

    // 100 ns çözünürlüklü Windows saati (yoksa normal saat)
    static class Hassas
    {
        [DllImport("kernel32.dll")] static extern void GetSystemTimePreciseAsFileTime(out long ft);
        static bool var_ = true;
        public static double Unix()
        {
            if (var_)
            {
                try { long ft; GetSystemTimePreciseAsFileTime(out ft); return (ft - 116444736000000000L) / 1e7; }
                catch { var_ = false; }
            }
            return (DateTime.UtcNow.Ticks - 621355968000000000L) / 1e7;
        }
    }

    class NetHata : Exception { public string Anahtar; public NetHata(string a) : base(a) { Anahtar = a; } }

    class NtpSonuc { public int Leap, Surum, Stratum; public double KokGecikme, KokDagilim, Ofset, Gecikme, SunucuUnix; public string RefId; }

    static class Ntp
    {
        const double Fark = 2208988800.0;

        public static void Zaman(double unix, out uint sn, out uint kesir)
        {
            double t = unix + Fark;
            double s = Math.Floor(t);
            double fr = Math.Min((t - s) * 4294967296.0, 4294967295.0);
            sn = (uint)(long)s; kesir = (uint)fr;
        }

        public static double Unix(uint sn, uint kesir)
        {
            double s = sn;
            if ((sn & 0x80000000) == 0) s += 4294967296.0;   // 2036 sonrası (devir 1)
            return s - Fark + kesir / 4294967296.0;
        }

        public static NtpSonuc Coz(byte[] d, double t1, double t4)
        {
            if (d == null || d.Length < 48) return null;
            int mod = d[0] & 7;
            if (mod != 4 && mod != 5) return null;
            var r = new NtpSonuc { Leap = d[0] >> 6, Surum = (d[0] >> 3) & 7, Stratum = d[1] };
            r.KokGecikme = Bayt.U32(d, 4) / 65536.0;
            r.KokDagilim = Bayt.U32(d, 8) / 65536.0;
            if (r.Stratum <= 1) r.RefId = new string(d.Skip(12).Take(4).Where(b => b >= 0x20 && b < 0x7F).Select(b => (char)b).ToArray());
            else r.RefId = d[12] + "." + d[13] + "." + d[14] + "." + d[15];
            double t2 = Unix(Bayt.U32(d, 32), Bayt.U32(d, 36)), t3 = Unix(Bayt.U32(d, 40), Bayt.U32(d, 44));
            r.Ofset = ((t2 - t1) + (t3 - t4)) / 2;
            r.Gecikme = (t4 - t1) - (t3 - t2);
            r.SunucuUnix = t3;
            return r;
        }

        public static NtpSonuc Sor(string sunucu)
        {
            var ip = Ag.Coz(sunucu);
            var cevap = Ag.UdpSor(ip, 123, 3000, () =>
            {
                var p = new byte[48];
                p[0] = 0x23;   // LI=0, VN=4, Mode=3 (istemci)
                uint s, k; double t1 = Hassas.Unix(); Zaman(t1, out s, out k);
                Bayt.Yaz32(p, 40, s); Bayt.Yaz32(p, 44, k);
                return Tuple.Create(p, t1);
            });
            var r = Coz(cevap.Item1, cevap.Item2, cevap.Item3);
            if (r == null) throw new NetHata("net.badreply");
            return r;
        }
    }

    class DnsKayit { public string Ad, Veri; public int Tur; public uint Ttl; }
    class DnsYanit { public int Id, Rcode, YetkiliSayisi; public bool Yetkili, Kirpik; public List<DnsKayit> Kayitlar = new List<DnsKayit>(); }

    static class Dns_
    {
        public static readonly string[] TurAdlari = { "A", "AAAA", "CNAME", "PTR", "MX", "NS", "TXT", "SOA", "SRV" };
        public static readonly int[] TurKodlari = { 1, 28, 5, 12, 15, 2, 16, 6, 33 };

        public static string TurAdi(int kod) { int i = Array.IndexOf(TurKodlari, kod); return i >= 0 ? TurAdlari[i] : "TYPE" + kod; }

        public static string RcodeAdi(int c)
        {
            switch (c)
            {
                case 0: return "NOERROR";
                case 1: return "FORMERR";
                case 2: return "SERVFAIL";
                case 3: return "NXDOMAIN";
                case 4: return "NOTIMP";
                case 5: return "REFUSED";
                default: return "RCODE " + c;
            }
        }

        public static string TersAd(string ip)
        {
            var v = AltAg.IPv4(ip);
            if (v == null) return null;
            uint x = v.Value;
            return (x & 255) + "." + (x >> 8 & 255) + "." + (x >> 16 & 255) + "." + (x >> 24 & 255) + ".in-addr.arpa";
        }

        public static byte[] Sorgu(string ad, int tur, int id)
        {
            var b = new List<byte> { (byte)(id >> 8), (byte)id, 0x01, 0x00, 0, 1, 0, 0, 0, 0, 0, 0 };
            string temiz = (ad ?? "").Trim().Trim('.');
            if (temiz.Length > 0)
                foreach (var etiket in temiz.Split('.'))
                {
                    var u = Encoding.UTF8.GetBytes(etiket);
                    if (u.Length == 0 || u.Length > 63) return null;
                    b.Add((byte)u.Length); b.AddRange(u);
                }
            b.Add(0);
            b.AddRange(new byte[] { (byte)(tur >> 8), (byte)tur, 0, 1 });
            return b.ToArray();
        }

        // Sıkıştırma işaretçilerini izleyerek ad okur; (ad, sonraki konum)
        public static Tuple<string, int> AdOku(byte[] d, int bas)
        {
            var etiketler = new List<string>();
            int pos = bas, son = bas, sicrama = 0; bool sicradi = false;
            while (true)
            {
                if (pos >= d.Length) return null;
                int len = d[pos];
                if (len == 0) { if (!sicradi) son = pos + 1; break; }
                if ((len & 0xC0) == 0xC0)
                {
                    if (pos + 1 >= d.Length) return null;
                    int ptr = ((len & 0x3F) << 8) | d[pos + 1];
                    if (!sicradi) son = pos + 2;
                    sicradi = true;
                    if (++sicrama > 32) return null;
                    pos = ptr;
                    continue;
                }
                if (pos + 1 + len > d.Length) return null;
                etiketler.Add(Encoding.UTF8.GetString(d, pos + 1, len));
                pos += 1 + len;
            }
            return Tuple.Create(etiketler.Count == 0 ? "." : string.Join(".", etiketler), son);
        }

        static string Veri(byte[] d, int tur, int bas, int uzunluk)
        {
            int son = bas + uzunluk;
            Tuple<string, int> a;
            switch (tur)
            {
                case 1:
                    if (uzunluk == 4) return d[bas] + "." + d[bas + 1] + "." + d[bas + 2] + "." + d[bas + 3];
                    break;
                case 28:
                    if (uzunluk == 16) { var x = new byte[16]; Array.Copy(d, bas, x, 0, 16); return new IPAddress(x).ToString(); }
                    break;
                case 2: case 5: case 12:
                    a = AdOku(d, bas); return a == null ? "?" : a.Item1;
                case 15:
                    if (uzunluk >= 3) { a = AdOku(d, bas + 2); return Bayt.U16(d, bas) + " " + (a == null ? "?" : a.Item1); }
                    break;
                case 16:
                    {
                        var p = new List<string>(); int i = bas;
                        while (i < son) { int l = d[i]; if (i + 1 + l > son) break; p.Add("\"" + Encoding.UTF8.GetString(d, i + 1, l) + "\""); i += 1 + l; }
                        return string.Join(" ", p);
                    }
                case 6:
                    {
                        var m = AdOku(d, bas); if (m == null) return "?";
                        var r = AdOku(d, m.Item2); if (r == null || r.Item2 + 4 > son) return "?";
                        return m.Item1 + " " + r.Item1 + " serial " + Bayt.U32(d, r.Item2);
                    }
                case 33:
                    if (uzunluk >= 7) { a = AdOku(d, bas + 6); return Bayt.U16(d, bas) + " " + Bayt.U16(d, bas + 2) + " " + Bayt.U16(d, bas + 4) + " " + (a == null ? "?" : a.Item1); }
                    break;
            }
            return uzunluk + " B";
        }

        public static DnsYanit Coz(byte[] d)
        {
            if (d == null || d.Length < 12) return null;
            int bayrak = Bayt.U16(d, 2);
            if ((bayrak & 0x8000) == 0) return null;   // QR = yanıt
            int qd = Bayt.U16(d, 4), an = Bayt.U16(d, 6), ns = Bayt.U16(d, 8);
            int pos = 12;
            for (int i = 0; i < qd; i++) { var r = AdOku(d, pos); if (r == null) return null; pos = r.Item2 + 4; }
            var y = new DnsYanit { Id = Bayt.U16(d, 0), Rcode = bayrak & 0xF, Yetkili = (bayrak & 0x400) != 0, Kirpik = (bayrak & 0x200) != 0, YetkiliSayisi = ns };
            for (int i = 0; i < an; i++)
            {
                var r = AdOku(d, pos);
                if (r == null || r.Item2 + 10 > d.Length) return null;
                int e = r.Item2, tur = Bayt.U16(d, e), uz = Bayt.U16(d, e + 8), rs = e + 10;
                if (rs + uz > d.Length) return null;
                y.Kayitlar.Add(new DnsKayit { Ad = r.Item1, Tur = tur, Ttl = Bayt.U32(d, e + 4), Veri = Veri(d, tur, rs, uz) });
                pos = rs + uz;
            }
            return y;
        }
    }

    static class Ag
    {
        // Ad ya da IP → adres (IPv4 öncelikli)
        public static IPAddress Coz(string ad)
        {
            ad = (ad ?? "").Trim();
            IPAddress ip;
            if (IPAddress.TryParse(ad, out ip)) return ip;
            try
            {
                var l = Dns.GetHostAddresses(ad);
                var v4 = l.FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork);
                if (v4 != null) return v4;
                if (l.Length > 0) return l[0];
            }
            catch { }
            throw new NetHata("net.resolvefail");
        }

        // Tek UDP isteği: (yanıt, gönderim zamanı, alış zamanı)
        public static Tuple<byte[], double, double> UdpSor(IPAddress ip, int port, int bekleMs, Func<Tuple<byte[], double>> hazirla)
        {
            using (var u = new UdpClient(ip.AddressFamily))
            {
                u.Client.ReceiveTimeout = bekleMs;
                u.Connect(ip, port);
                var p = hazirla();
                u.Send(p.Item1, p.Item1.Length);
                var bitis = DateTime.UtcNow.AddMilliseconds(bekleMs);
                while (true)
                {
                    try
                    {
                        IPEndPoint uzak = null;
                        var r = u.Receive(ref uzak);
                        return Tuple.Create(r, p.Item2, Hassas.Unix());
                    }
                    catch (SocketException ex)
                    {
                        if (ex.SocketErrorCode == SocketError.TimedOut) throw new NetHata("net.timeout");
                        if (ex.SocketErrorCode == SocketError.ConnectionReset) throw new NetHata("net.refused");
                        if (DateTime.UtcNow > bitis) throw new NetHata("net.timeout");
                        throw;
                    }
                }
            }
        }

        public static string HataYazi(Exception e)
        {
            var n = e as NetHata;
            if (n != null) return Dil.S(n.Anahtar);
            var s = e as SocketException;
            if (s != null && (s.SocketErrorCode == SocketError.HostNotFound || s.SocketErrorCode == SocketError.NoData)) return Dil.S("net.resolvefail");
            return e.Message;
        }

        public enum PortDurum { Acik, Kapali, YanitYok }

        public static PortDurum Port(string hedef, int port, int bekleMs, out double sureSn)
        {
            sureSn = 0;
            var ip = Coz(hedef);
            using (var s = new Socket(ip.AddressFamily, SocketType.Stream, ProtocolType.Tcp))
            {
                var sw = Stopwatch.StartNew();
                var ar = s.BeginConnect(ip, port, null, null);
                if (!ar.AsyncWaitHandle.WaitOne(bekleMs)) return PortDurum.YanitYok;
                try { s.EndConnect(ar); sureSn = sw.Elapsed.TotalSeconds; return PortDurum.Acik; }
                catch (SocketException ex)
                {
                    if (ex.SocketErrorCode == SocketError.ConnectionRefused) return PortDurum.Kapali;
                    if (ex.SocketErrorCode == SocketError.TimedOut || ex.SocketErrorCode == SocketError.HostUnreachable || ex.SocketErrorCode == SocketError.NetworkUnreachable) return PortDurum.YanitYok;
                    throw;
                }
            }
        }

        public static readonly int[] SikPortlar = { 22, 23, 80, 443, 554, 1935, 4352, 5960, 8000, 8088, 8099, 9000 };
        public static readonly string[] SikPortAdlari = { "SSH", "Telnet", "HTTP", "HTTPS", "RTSP", "RTMP", "PJLink", "NDI", "Companion", "vMix Web/API", "vMix TCP API", "Ember+" };
    }

    // ================= Kılavuz =================
    static class Kilavuz
    {
        public static string Md(string kod)
        {
            try
            {
                var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("kilavuz-" + kod + ".md");
                if (s == null) return null;
                using (var r = new StreamReader(s, Encoding.UTF8)) return r.ReadToEnd();
            }
            catch { return null; }
        }

        static string Esc(string s) { return s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;"); }

        static string Satir(string s)
        {
            s = Esc(s);
            s = Regex.Replace(s, @"`([^`]+)`", "<code>$1</code>");
            s = Regex.Replace(s, @"\*\*(.+?)\*\*", "<b>$1</b>");
            s = Regex.Replace(s, @"(?<![\w*])\*([^*\s][^*]*?)\*(?![\w*])", "<i>$1</i>");
            s = Regex.Replace(s, @"\[([^\]]+)\]\(([^)\s]+)\)", "<a href=\"$2\">$1</a>");
            return s;
        }

        // Kılavuzda kullanılan kadar Markdown: başlık {#id}, paragraf, liste (iç içe), tablo, kod, alıntı
        public static string Html(string md)
        {
            var sb = new StringBuilder();
            var para = new List<string>(); string liste = null; List<string[]> tablo = null; bool kod = false;
            Action kapat = () =>
            {
                if (para.Count > 0) { sb.Append("<p>").Append(string.Join(" ", para)).Append("</p>\n"); para.Clear(); }
                if (liste != null) { sb.Append("</").Append(liste).Append(">\n"); liste = null; }
                if (tablo != null)
                {
                    sb.Append("<table>");
                    for (int i = 0; i < tablo.Count; i++)
                    {
                        sb.Append("<tr>");
                        foreach (var c in tablo[i]) sb.Append(i == 0 ? "<th>" : "<td>").Append(Satir(c)).Append(i == 0 ? "</th>" : "</td>");
                        sb.Append("</tr>");
                    }
                    sb.Append("</table>\n"); tablo = null;
                }
            };
            foreach (var ham in (md ?? "").Replace("\r", "").Split('\n'))
            {
                if (kod) { if (ham.StartsWith("```")) { sb.Append("</pre>\n"); kod = false; } else sb.Append(Esc(ham)).Append("\n"); continue; }
                if (ham.StartsWith("```")) { kapat(); sb.Append("<pre>"); kod = true; continue; }
                string t = ham.Trim();
                if (t == "") { kapat(); continue; }
                var m = Regex.Match(t, @"^(#{1,3})\s+(.*?)(?:\s+\{#([\w-]+)\})?$");
                if (m.Success)
                {
                    kapat(); int n = m.Groups[1].Length;
                    sb.Append("<h").Append(n).Append(m.Groups[3].Success ? " id=\"" + m.Groups[3].Value + "\"" : "").Append(">").Append(Satir(m.Groups[2].Value)).Append("</h").Append(n).Append(">\n");
                    continue;
                }
                if (t.StartsWith("|"))
                {
                    if (tablo == null) { kapat(); tablo = new List<string[]>(); }
                    var h = t.Trim('|').Split('|').Select(x => x.Trim()).ToArray();
                    if (!h.All(x => Regex.IsMatch(x, @"^:?-+:?$"))) tablo.Add(h);
                    continue;
                }
                if (Regex.IsMatch(t, @"^!\[[^\]]*\]\([^)]+\)$")) { kapat(); continue; }
                m = Regex.Match(t, @"^([-*]|\d+\.)\s+(.*)$");
                if (m.Success)
                {
                    bool ic = ham.StartsWith("  ") && liste != null;
                    string tur = char.IsDigit(m.Groups[1].Value[0]) ? "ol" : "ul";
                    if (ic) { sb.Append("<li class=\"ic\">").Append(Satir(m.Groups[2].Value)).Append("</li>\n"); continue; }
                    if (liste != tur) { kapat(); sb.Append("<").Append(tur).Append(">\n"); liste = tur; }
                    sb.Append("<li>").Append(Satir(m.Groups[2].Value)).Append("</li>\n");
                    continue;
                }
                if (t.StartsWith(">")) { kapat(); sb.Append("<blockquote>").Append(Satir(t.TrimStart('>').Trim())).Append("</blockquote>\n"); continue; }
                if (liste != null || tablo != null) kapat();
                para.Add(Satir(t));
            }
            kapat();
            if (kod) sb.Append("</pre>\n");
            return sb.ToString();
        }

        public static string Sayfa(string md, bool koyu)
        {
            string z = koyu ? "#1c1e22" : "#f4f7fb", y = koyu ? "#26292e" : "#ffffff", m = koyu ? "#e4e8ee" : "#283241", k = koyu ? "#4e545e" : "#c8cdd4", a = koyu ? "#9fd0ff" : "#1565c0", kz = koyu ? "#16181c" : "#eef2f7";
            return "<!DOCTYPE html><html><head><meta charset=\"utf-8\"><meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge\"><style>" +
                "body{margin:0;background:" + z + ";color:" + m + ";font:15px/1.55 'Segoe UI',sans-serif}" +
                ".s{max-width:760px;margin:0 auto;padding:18px 26px 40px;background:" + y + ";min-height:100%}" +
                "h1{font:600 24px 'Segoe UI Semibold','Segoe UI',sans-serif;margin:6px 0 4px;color:#1e90ff}" +
                "h2{font:600 19px 'Segoe UI Semibold','Segoe UI',sans-serif;margin:28px 0 8px;padding-top:12px;border-top:1px solid " + k + "}" +
                "h3{font:600 16px 'Segoe UI Semibold','Segoe UI',sans-serif;margin:18px 0 6px}" +
                "a{color:" + a + "}code{font:13px Consolas,monospace;background:" + kz + ";padding:1px 4px;border-radius:3px}" +
                "pre{font:13px/1.45 Consolas,monospace;background:" + kz + ";border:1px solid " + k + ";padding:10px 12px;overflow:auto}" +
                "table{border-collapse:collapse;width:100%;margin:8px 0}th,td{border:1px solid " + k + ";padding:6px 8px;text-align:left;vertical-align:top}th{background:" + kz + "}" +
                "blockquote{margin:12px 0;padding:8px 12px;border-left:4px solid #1e90ff;background:" + kz + "}li{margin:3px 0}li.ic{margin-left:22px;list-style:circle}" +
                "</style></head><body><div class=\"s\">" + Html(md) + "</div></body></html>";
        }
    }

    class KilavuzForm : Form
    {
        static KilavuzForm acik;
        readonly WebBrowser wb;
        string bekleyen;

        public static void Goster(string bolum)
        {
            if (acik == null || acik.IsDisposed) { acik = new KilavuzForm(); acik.Show(); }
            else { if (acik.WindowState == FormWindowState.Minimized) acik.WindowState = FormWindowState.Normal; acik.Activate(); }
            acik.Git(bolum);
        }

        KilavuzForm()
        {
            Text = Dil.T("Kılavuz", "Manual", "Handbuch") + " · " + AnaForm.Baslik;
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(860, Math.Min(820, Screen.PrimaryScreen.WorkingArea.Height - 40));
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            wb = new WebBrowser { Dock = DockStyle.Fill, IsWebBrowserContextMenuEnabled = false, AllowWebBrowserDrop = false, ScriptErrorsSuppressed = true };
            wb.Navigating += (o, e) =>
            {
                string u = e.Url.ToString();
                if (u.StartsWith("http") || u.StartsWith("mailto:")) { e.Cancel = true; AnaForm.Ac(u); }
            };
            wb.DocumentCompleted += (o, e) => { if (bekleyen != null) { Kaydir(bekleyen); bekleyen = null; } };
            Controls.Add(wb);
            Tema.Uygula(this);
            string md = Kilavuz.Md(Dil.Kodlar[Dil.K]) ?? Kilavuz.Md("tr") ?? "# " + AnaForm.Baslik;
            wb.DocumentText = Kilavuz.Sayfa(md, Tema.Koyu);
        }

        void Git(string b)
        {
            if (string.IsNullOrEmpty(b)) return;
            if (wb.ReadyState == WebBrowserReadyState.Complete && wb.Document != null) Kaydir(b); else bekleyen = b;
        }

        void Kaydir(string b) { try { var el = wb.Document.GetElementById(b); if (el != null) el.ScrollIntoView(true); } catch { } }
    }

    // ================= Masaüstü kısayolu =================
    static class Kisayol
    {
        public static string Yol
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "BE Tools.lnk"); }
        }

        static object Ozellik(object o, string ad) { return o.GetType().InvokeMember(ad, BindingFlags.GetProperty, null, o, null); }
        static void Ayarla(object o, string ad, object deger) { o.GetType().InvokeMember(ad, BindingFlags.SetProperty, null, o, new[] { deger }); }

        static object Ac(string lnk)
        {
            var kabuk = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
            return kabuk.GetType().InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, kabuk, new object[] { lnk });
        }

        public static void Yaz(string lnk, string exe)
        {
            var k = Ac(lnk);
            Ayarla(k, "TargetPath", exe);
            Ayarla(k, "WorkingDirectory", Path.GetDirectoryName(exe));
            Ayarla(k, "IconLocation", exe + ",0");
            Ayarla(k, "Description", "BE Tools");
            k.GetType().InvokeMember("Save", BindingFlags.InvokeMethod, null, k, null);
        }

        public static string Hedef(string lnk) { return (string)Ozellik(Ac(lnk), "TargetPath"); }

        // Eski sürümlerin kısayol adları
        static readonly string[] EskiAdlar = { "Technoscope BE Tools.lnk", "Technoscope Tools.lnk" };

        // Kısayol bu programın eski exe'sini (ya da artık olmayan bir exe'sini) mi gösteriyor?
        static bool Eskimis(string lnk, string eskiExe)
        {
            if (!File.Exists(lnk)) return false;
            string h = Hedef(lnk), ad = Path.GetFileName(h);
            return (ad.StartsWith("Technoscope_Tools", StringComparison.OrdinalIgnoreCase) || ad.StartsWith("Technoscope_BE_Tools", StringComparison.OrdinalIgnoreCase))
                && (!File.Exists(h) || string.Equals(h, eskiExe, StringComparison.OrdinalIgnoreCase));
        }

        // Güncellemede exe adı değişir: eskimiş kısayolu bu exe'ye çevirir; eski adlı kısayolu yeni adıyla değiştirir
        public static void Onar(string eskiExe)
        {
            try
            {
                foreach (var ad in EskiAdlar)
                {
                    string eski = Path.Combine(Path.GetDirectoryName(Yol), ad);
                    if (Eskimis(eski, eskiExe)) { Yaz(Yol, Application.ExecutablePath); File.Delete(eski); }
                }
                if (Eskimis(Yol, eskiExe)) Yaz(Yol, Application.ExecutablePath);
            }
            catch { }
        }
    }

    // ================= Windows ile başlat (yalnız bu kullanıcı, HKCU Run) =================
    static class WindowsBaslat
    {
        const string Run = @"Software\Microsoft\Windows\CurrentVersion\Run", Onayli = @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";
        internal static string Ad = "BE Tools";
        public const string Arg = "--acilis"; // programı Windows'un açtığını belli eder

        static string Kayitli()
        {
            using (var k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(Run)) return k == null ? null : k.GetValue(Ad) as string;
        }

        public static bool Acik { get { try { return Kayitli() != null; } catch { return false; } } }

        public static void Ayarla(bool ac)
        {
            using (var k = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(Run))
                if (ac) k.SetValue(Ad, "\"" + Application.ExecutablePath + "\" " + Arg); else k.DeleteValue(Ad, false);
            // Görev Yöneticisi'nden kapatılmışsa işaret yeniden açar
            if (ac)
                using (var k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(Onayli, true))
                    if (k != null) k.DeleteValue(Ad, false);
        }

        // Güncellemede exe adı değişir: kayıt eski (ya da artık olmayan) exe'yi gösteriyorsa bu exe'ye çevirir
        public static void Onar(string eskiExe)
        {
            try
            {
                string v = Kayitli();
                if (v == null) return;
                int i = v.StartsWith("\"") ? v.IndexOf('"', 1) : -1;
                string h = i > 0 ? v.Substring(1, i - 1) : v;
                if (!File.Exists(h) || string.Equals(h, eskiExe, StringComparison.OrdinalIgnoreCase))
                    using (var k = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(Run)) k.SetValue(Ad, "\"" + Application.ExecutablePath + "\" " + Arg);
            }
            catch { }
        }
    }

    // v1.2'nin görev çubuğu sağ tık menüsünü (Klasörlerim) siler
    static class EskiMenu
    {
        [ComImport, Guid("6332debf-87b5-4670-90c0-5e57b408a49e"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IHedefListesi
        {
            void SetAppID(); void BeginList(); void AppendCategory(); void AppendKnownCategory();
            void AddUserTasks(); void CommitList(); void GetRemovedDestinations();
            void DeleteList([MarshalAs(UnmanagedType.LPWStr)] string kimlik);
            void AbortList();
        }

        [ComImport, Guid("77f10cf0-3db5-4966-b520-b7c54fd35ed6")]
        class HedefListesi { }

        public static void Sil()
        {
            try { ((IHedefListesi)new HedefListesi()).DeleteList("Technoscope.Tools"); } catch { }
        }
    }

    // ================= Güncelleme (soran) =================
    // Açılışta GitHub'daki son sürüme bir kez bakar. Yeni sürüm varsa başlıkta sarı bir bağlantı gösterir.
    // Asla kendiliğinden kurmaz: kullanıcı "Güncelle"ye basıp onaylarsa zip'i indirir, yeni exe'yi aynı klasöre koyar,
    // yeni programı açar ve eski exe'yi sildirir. Ayarlar (%APPDATA%) olduğu gibi kalır.
    static class Guncelleme
    {
        const string Repo = "Technoscope-Tv/technoscope-tools-windows";
        static readonly object kilit = new object();
        static bool soruldu, indiriliyor;
        static string yeniSurum, zipAdres, sayfaAdres;
        static Action bulundu;
        static LinkLabel sonLnk;
        static bool denetleniyor;

        static bool TestModu()
        {
            foreach (var a in Environment.GetCommandLineArgs()) if (a == "--selftest" || a == "--ekran") return true;
            return false;
        }

        // Yeni sürüm açılınca eskisini siler (eski program kapanana kadar birkaç saniye dener)
        public static void EskiyiSil()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "--eskisini-sil");
            if (i < 0 || i + 1 >= args.Length) return;
            string eski = args[i + 1];
            if (string.Equals(Path.GetFullPath(eski), Path.GetFullPath(Application.ExecutablePath), StringComparison.OrdinalIgnoreCase)) return;
            new Thread(() =>
            {
                for (int k = 0; k < 60; k++)
                {
                    try { if (!File.Exists(eski)) return; File.Delete(eski); return; }
                    catch { Thread.Sleep(500); }
                }
            }) { IsBackground = true }.Start();
        }

        // Başlıktaki "by Kamil Özgen · Technoscope" yazısının yerine bağlantıyı koyar
        public static void Bagla(Form f, Label by, Func<bool> mesgul, string baslik, string mesgulYazi)
        {
            if (TestModu() || by.Parent == null) return;
            var lnk = new LinkLabel
            {
                AutoSize = true, Location = by.Location, BackColor = by.BackColor, Font = new Font(by.Font, FontStyle.Bold),
                LinkColor = Color.FromArgb(255, 204, 51), ActiveLinkColor = Color.White, LinkBehavior = LinkBehavior.HoverUnderline, Visible = false
            };
            by.Parent.Controls.Add(lnk);
            lnk.BringToFront();
            sonLnk = lnk;
            Action goster = () =>
            {
                if (lnk.IsDisposed || yeniSurum == null) return;
                lnk.Text = string.Format(Dil.T("Yeni sürüm v{0} hazır · Güncelle", "New version v{0} available · Update", "Neue Version v{0} verfügbar · Aktualisieren"), yeniSurum);
                lnk.Visible = true;
                by.Visible = false;
            };
            lnk.LinkClicked += (o, e) => Tikla(f, lnk, mesgul, baslik, mesgulYazi);
            if (yeniSurum != null) { goster(); return; }
            Action bul = () =>
            {
                try
                {
                    if (f.IsDisposed) return;
                    if (f.IsHandleCreated) f.BeginInvoke(goster);
                    else f.HandleCreated += (o, e) => f.BeginInvoke(goster);
                }
                catch { }
            };
            lock (kilit) bulundu += bul;
            f.FormClosed += (o, e) => { lock (kilit) bulundu -= bul; };
            if (soruldu) return;
            soruldu = true;
            new Thread(() => Sor()) { IsBackground = true }.Start();
        }

        static HttpWebRequest Istek(string adres, int sure)
        {
            ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072; // TLS 1.2
            var r = (HttpWebRequest)WebRequest.Create(adres);
            r.UserAgent = "Technoscope-Tools";
            r.Timeout = sure;
            r.ReadWriteTimeout = sure;
            return r;
        }

        // "Güncellemeleri denetle" düğmesi: sonucu her durumda söyler
        public static void Denetle(Form f, LinkLabel dugme, Func<bool> mesgul, string baslik, string mesgulYazi)
        {
            if (denetleniyor || indiriliyor) return;
            denetleniyor = true;
            string yazi = dugme.Text;
            dugme.Text = Dil.T("Denetleniyor…", "Checking…", "Wird geprüft…");
            new Thread(() =>
            {
                bool tamam = Sor();
                try
                {
                    f.BeginInvoke((Action)(() =>
                    {
                        denetleniyor = false;
                        dugme.Text = yazi;
                        if (!tamam) MessageBox.Show(f, Dil.S("update.fail"), baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        else if (yeniSurum != null && sonLnk != null && !sonLnk.IsDisposed) Tikla(f, sonLnk, mesgul, baslik, mesgulYazi);
                        else MessageBox.Show(f, Dil.S("update.latest") + " (v" + Assembly.GetExecutingAssembly().GetName().Version.ToString(2) + ")", baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }));
                }
                catch { denetleniyor = false; }
            }) { IsBackground = true }.Start();
        }

        // false: GitHub'a ulaşılamadı
        static bool Sor()
        {
            try
            {
                var r = Istek("https://api.github.com/repos/" + Repo + "/releases/latest", 8000);
                r.Accept = "application/vnd.github+json";
                string j;
                using (var y = r.GetResponse())
                using (var s = new StreamReader(y.GetResponseStream(), Encoding.UTF8)) j = s.ReadToEnd();
                var m = Regex.Match(j, "\"tag_name\"\\s*:\\s*\"v?(\\d+)\\.(\\d+)");
                if (!m.Success) return false;
                int maj = int.Parse(m.Groups[1].Value), min = int.Parse(m.Groups[2].Value);
                var bu = Assembly.GetExecutingAssembly().GetName().Version;
                if (maj < bu.Major || (maj == bu.Major && min <= bu.Minor)) return true;
                var z = Regex.Match(j, "\"browser_download_url\"\\s*:\\s*\"([^\"]+\\.zip)\"");
                var h = Regex.Match(j, "\"html_url\"\\s*:\\s*\"([^\"]+/releases/tag/[^\"]+)\"");
                zipAdres = z.Success ? z.Groups[1].Value : null;
                sayfaAdres = h.Success ? h.Groups[1].Value : "https://github.com/" + Repo + "/releases/latest";
                yeniSurum = maj + "." + min;
                Action a;
                lock (kilit) a = bulundu;
                if (a != null) a();
                return true;
            }
            catch { return false; } // açılıştaki denetim sessizce geçer
        }

        static void SayfayiAc()
        {
            try { Process.Start(new ProcessStartInfo(sayfaAdres ?? "https://github.com/" + Repo + "/releases/latest") { UseShellExecute = true }); } catch { }
        }

        static bool Yazilabilir(string klasor)
        {
            try
            {
                string t = Path.Combine(klasor, ".technoscope-yazma-testi");
                File.WriteAllText(t, "x");
                File.Delete(t);
                return true;
            }
            catch { return false; }
        }

        static void Tikla(Form f, LinkLabel lnk, Func<bool> mesgul, string baslik, string mesgulYazi)
        {
            if (indiriliyor) return;
            if (mesgul != null && mesgul()) { MessageBox.Show(f, mesgulYazi, baslik, MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            string exe = Application.ExecutablePath, klasor = Path.GetDirectoryName(exe);
            if (zipAdres == null || !Yazilabilir(klasor))
            {
                MessageBox.Show(f, Dil.T("Program bu klasöre yeni sürümü yazamıyor. Sürüm sayfası tarayıcıda açılacak; yeni zip dosyasını oradan indirin.",
                                         "The program cannot write the new version to this folder. The release page will open in your browser; download the new zip there.",
                                         "Das Programm kann die neue Version nicht in diesen Ordner schreiben. Die Release-Seite wird im Browser geöffnet; dort die neue Zip-Datei herunterladen."),
                    baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
                SayfayiAc();
                return;
            }
            if (MessageBox.Show(f, string.Format(Dil.T("{0} v{1} indirilip bu klasöre konsun mu?\n\nProgram kapanır, yeni sürüm açılır ve eski exe silinir. Ayarlarınız korunur.",
                                                       "Download {0} v{1} into this folder?\n\nThe program closes, the new version opens and the old exe is deleted. Your settings are kept.",
                                                       "{0} v{1} herunterladen und in diesen Ordner legen?\n\nDas Programm schließt sich, die neue Version startet und die alte exe wird gelöscht. Ihre Einstellungen bleiben erhalten."), baslik, yeniSurum),
                    baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            indiriliyor = true;
            string eskiYazi = lnk.Text;
            lnk.Text = Dil.T("Yeni sürüm indiriliyor…", "Downloading new version…", "Neue Version wird geladen…");
            lnk.Enabled = false;
            new Thread(() =>
            {
                string yeniExe = null, hata = null;
                try
                {
                    var ms = new MemoryStream();
                    using (var y = Istek(zipAdres, 30000).GetResponse())
                    using (var s = y.GetResponseStream()) s.CopyTo(ms);
                    ms.Position = 0;
                    using (var zip = new ZipArchive(ms, ZipArchiveMode.Read))
                    {
                        var g = zip.Entries.FirstOrDefault(e => e.Name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase));
                        if (g == null) throw new Exception(Dil.T("Zip dosyasında program bulunamadı.", "No program found in the zip file.", "Kein Programm in der Zip-Datei gefunden."));
                        string hedef = Path.Combine(klasor, g.Name);
                        if (string.Equals(hedef, exe, StringComparison.OrdinalIgnoreCase))
                            hedef = Path.Combine(klasor, Path.GetFileNameWithoutExtension(g.Name) + "_yeni.exe");
                        string gecici = hedef + ".indiriliyor";
                        using (var es = g.Open())
                        using (var fs = File.Create(gecici)) es.CopyTo(fs);
                        if (File.Exists(hedef)) File.Delete(hedef);
                        File.Move(gecici, hedef);
                        yeniExe = hedef;
                    }
                }
                catch (Exception ex) { hata = ex.Message; }
                try { f.BeginInvoke((Action)(() => Bitti(f, lnk, eskiYazi, yeniExe, hata, exe, mesgul, baslik, mesgulYazi))); } catch { }
            }) { IsBackground = true }.Start();
        }

        static void Bitti(Form f, LinkLabel lnk, string eskiYazi, string yeniExe, string hata, string exe, Func<bool> mesgul, string baslik, string mesgulYazi)
        {
            indiriliyor = false;
            if (!lnk.IsDisposed) { lnk.Text = eskiYazi; lnk.Enabled = true; }
            if (yeniExe == null)
            {
                if (MessageBox.Show(f, Dil.T("Yeni sürüm indirilemedi:\n", "The new version could not be downloaded:\n", "Die neue Version konnte nicht geladen werden:\n") + hata +
                        Dil.T("\n\nSürüm sayfası tarayıcıda açılsın mı?", "\n\nOpen the release page in the browser?", "\n\nRelease-Seite im Browser öffnen?"),
                        baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes) SayfayiAc();
                return;
            }
            if (mesgul != null && mesgul())
            {
                MessageBox.Show(f, mesgulYazi + "\n\n" + Dil.T("Yeni sürüm indirildi: ", "The new version was downloaded: ", "Die neue Version wurde geladen: ") + yeniExe,
                    baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try { Process.Start(new ProcessStartInfo(yeniExe, "--eskisini-sil \"" + exe + "\"") { UseShellExecute = true, WorkingDirectory = Path.GetDirectoryName(yeniExe) }); }
            catch (Exception ex)
            {
                MessageBox.Show(f, Dil.T("Yeni sürüm açılamadı:\n", "The new version could not be started:\n", "Die neue Version konnte nicht gestartet werden:\n") + ex.Message + "\n\n" + yeniExe,
                    baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Application.Exit();
        }
    }

    static class Program
    {
        public static bool Yeniden;
        public static Point? SonKonum;
        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")] static extern bool AllowSetForegroundWindow(int surec);
        const string GosterAdi = "Local\\Technoscope.BETools.Goster";
        public static EventWaitHandle Goster; // başka bir açma denemesi bu işareti verir

        [STAThread]
        static int Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--selftest") return KendiniSina(args.Length > 1 ? args[1] : "selftest.txt");
            if (args.Length > 0 && args[0] == "--ekran") return EkranGoruntusu(args);
            Dil.Yukle(AnaForm.AyarDosyasi);
            try { if (Environment.OSVersion.Version.Major >= 6) SetProcessDPIAware(); } catch { }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Tema.Yukle(AnaForm.AyarDosyasi);
            Ayar.Yukle(AnaForm.AyarDosyasi);
            // Program ikinci kez açılmaz: açık olan kopyaya "öne gel" denir. Güncellemede (--eskisini-sil)
            // eski kopya henüz kapanıyor olabilir; yeni sürüm yine de açılır.
            bool ilk;
            Goster = new EventWaitHandle(false, EventResetMode.AutoReset, GosterAdi, out ilk);
            if (!ilk && Array.IndexOf(args, "--eskisini-sil") < 0)
            {
                if (Array.IndexOf(args, WindowsBaslat.Arg) < 0) { AllowSetForegroundWindow(-1); Goster.Set(); }
                return 0;
            }
            Guncelleme.EskiyiSil();
            int eskiSira = Array.IndexOf(args, "--eskisini-sil");
            Kisayol.Onar(eskiSira >= 0 && eskiSira + 1 < args.Length ? args[eskiSira + 1] : null);
            WindowsBaslat.Onar(eskiSira >= 0 && eskiSira + 1 < args.Length ? args[eskiSira + 1] : null);
            AnaForm.GizliBasla = Array.IndexOf(args, WindowsBaslat.Arg) >= 0 && Ayar.Al("acilis-tepsi", "") == "1";
            EskiMenu.Sil();
            do { Yeniden = false; Application.Run(new AnaForm()); } while (Yeniden);
            return 0;
        }

        // Derleme sırasında çalışan otomatik test (iOS uygulamasının testleriyle aynı değerler)
        static int KendiniSina(string dosya)
        {
            var sb = new StringBuilder(); bool ok = true;
            Action<bool, string> k = (sart, ad) => { sb.AppendLine((sart ? "OK   " : "HATA ") + ad); if (!sart) ok = false; };
            try
            {
                // Alt ağ
                var r = AltAg.Hesapla("192.168.1.10/24");
                k(r != null && AltAg.Yazi(r.Ag) == "192.168.1.0" && AltAg.Yazi(r.Yayin) == "192.168.1.255" && r.Host == 254, "subnet /24");
                r = AltAg.Hesapla("10.0.0.1 255.255.255.252");
                k(r != null && r.Cidr == 30 && r.Host == 2 && AltAg.Yazi(r.Ilk) == "10.0.0.1", "subnet mask notation /30");
                k(AltAg.Hesapla("10.0.0.1 255.0.255.0") == null, "subnet bad mask rejected");
                k(AltAg.Hesapla("300.1.1.1/24") == null, "subnet bad ip rejected");
                k(AltAg.Hesapla("1.2.3.4/32").Host == 1, "subnet /32 hosts");
                k(AltAg.Hesapla("1.2.3.4/0").Host == 4294967294UL, "subnet /0 hosts");
                k(AltAg.MulticastMac(AltAg.IPv4("239.1.1.1").Value) == "01:00:5E:01:01:01", "mcast mac 239.1.1.1");
                k(AltAg.MulticastMac(AltAg.IPv4("239.129.1.1").Value) == "01:00:5E:01:01:01", "mcast mac 239.129.1.1");
                k(AltAg.TurAnahtari(AltAg.IPv4("172.20.1.1").Value) == "type.private", "type private 172.20");
                k(AltAg.TurAnahtari(AltAg.IPv4("232.1.1.1").Value) == "type.ssm", "type ssm");
                k(AltAg.HostSayisi(24) == 254 && AltAg.HostSayisi(31) == 2 && AltAg.HostSayisi(32) == 1 && AltAg.HostSayisi(1) == 2147483646UL, "subnet menu hosts");

                // Video
                var v = Yayin.Video(1920, 1080, 50, Yayin.Orneklemeler[1]);
                k(Math.Abs(v.Yuk - 2073600000) < 1, "video 1080p50 422 10bit payload");
                k(v.PaketKare == 4320, "video packets per frame");
                k(v.Ip > v.Yuk && v.Hat > v.L2, "video ip > payload");

                // Ses
                var a = Yayin.Ses(8, 48000, 24, 0.001);
                k(a.YukBayt == 1152 && Math.Abs(a.Yuk - 9216000) < 1 && a.MtuSigar, "audio 8ch 48k 24bit 1ms");
                k(!Yayin.Ses(64, 48000, 24, 0.001).MtuSigar, "audio 64ch 1ms no mtu");
                k(Yayin.Ses(2, 48000, 24, 0.000125).OrnekPaket == 6, "audio 125us samples");
                k(Yayin.Ses(2, 48000, 24, 1.0 / 3000.0).OrnekPaket == 16, "audio 333us samples");

                // Timecode
                TcHizi r25 = Timecode.Hizlar[2], df30 = Timecode.Hizlar[3], df60 = Timecode.Hizlar[7];
                k(Timecode.Coz("01:00:00:00", r25) == 90000 && Timecode.Coz("01000000", r25) == 90000, "tc 25 1h");
                k(Timecode.Yazi(90000, r25) == "01:00:00:00", "tc 25 back");
                k(Timecode.Coz("00:01:00;02", df30) == 1800 && Timecode.Coz("00:10:00;00", df30) == 17982, "tc df30 parse");
                k(Timecode.Yazi(1800, df30) == "00:01:00;02" && Timecode.Yazi(17982, df30) == "00:10:00;00" && Timecode.Yazi(1799, df30) == "00:00:59;29", "tc df30 back");
                k(Timecode.Coz("00:01:00;00", df30) == null, "tc df30 invalid dropped frame");
                k(Timecode.Coz("00:01:00;04", df60) == 3600 && Timecode.Yazi(3600, df60) == "00:01:00;04", "tc df60");
                bool tur = true;
                for (int f = 0; f < Timecode.GunlukKare(df30); f += 997) if (Timecode.Coz(Timecode.Yazi(f, df30), df30) != f) { tur = false; break; }
                k(tur, "tc df30 round trip");
                k(Timecode.Yazi(-1, r25) == "23:59:59:24", "tc wrap negative");

                // NTP
                double simdi = 1795000000.123456;
                uint s1, f1; Ntp.Zaman(simdi, out s1, out f1);
                k(Math.Abs(Ntp.Unix(s1, f1) - simdi) < 1e-5, "ntp timestamp round trip");
                var pkt = new byte[48]; pkt[0] = 0x24; pkt[1] = 2;
                uint s2, f2, s3, f3; Ntp.Zaman(simdi + 0.5, out s2, out f2); Ntp.Zaman(simdi + 0.501, out s3, out f3);
                Bayt.Yaz32(pkt, 32, s2); Bayt.Yaz32(pkt, 36, f2); Bayt.Yaz32(pkt, 40, s3); Bayt.Yaz32(pkt, 44, f3);
                pkt[12] = 192; pkt[13] = 168; pkt[14] = 1; pkt[15] = 1;
                var n = Ntp.Coz(pkt, simdi, simdi + 0.002);
                k(n != null && Math.Abs(n.Ofset - 0.4995) < 1e-4 && Math.Abs(n.Gecikme - 0.001) < 1e-4 && n.RefId == "192.168.1.1" && n.Surum == 4, "ntp parse");

                // DNS
                var q = Dns_.Sorgu("nmos.studio.local", 1, 0x1234);
                var resp = new List<byte>(q);
                resp[2] = 0x85; resp[3] = 0x80; resp[6] = 0; resp[7] = 2;
                resp.AddRange(new byte[] { 0xC0, 0x0C, 0, 5, 0, 1, 0, 0, 0x0E, 0x10, 0, 6, 3 }); resp.AddRange(Encoding.ASCII.GetBytes("reg")); resp.AddRange(new byte[] { 0xC0, 0x11 });
                int cname = resp.Count - 6;
                resp.AddRange(new byte[] { 0xC0, (byte)cname, 0, 1, 0, 1, 0, 0, 0, 60, 0, 4, 10, 0, 0, 53 });
                var y = Dns_.Coz(resp.ToArray());
                k(y != null && y.Id == 0x1234 && y.Yetkili && y.Kayitlar.Count == 2, "dns header");
                k(y != null && y.Kayitlar[0].Veri == "reg.studio.local" && y.Kayitlar[0].Ttl == 3600, "dns cname");
                k(y != null && y.Kayitlar[1].Veri == "10.0.0.53" && y.Kayitlar[1].Ad == "reg.studio.local", "dns a via pointer");
                k(Dns_.TersAd("10.1.2.3") == "3.2.1.10.in-addr.arpa", "dns reverse");
                k(Dns_.Sorgu(new string('a', 64) + ".com", 1, 1) == null, "dns label too long");
                var v6 = new byte[16]; v6[0] = 0x20; v6[1] = 0x01; v6[2] = 0x0d; v6[3] = 0xb8; v6[15] = 1;
                k(new IPAddress(v6).ToString() == "2001:db8::1", "dns ipv6 format");

                // Referans fazı (BB 625 tablosu ve SDI örnekleri)
                RefFormat bb = Referans.Formatlar[0], hd = Referans.Formatlar[4], g3 = Referans.Formatlar[6];
                var p1 = Referans.Faz(-1000, bb);
                k(p1.Satir == -15 && Math.Abs(p1.KalanUs + 40) < 1e-6 && p1.Piksel == -540 && p1.AltSatir == -16 && p1.AltPiksel == 324, "ref bb -1ms");
                var p2 = Referans.Faz(-500, bb);
                k(p2.Satir == -7 && Math.Abs(p2.KalanUs + 52) < 1e-6, "ref bb -0.5ms");
                var p3 = Referans.Faz(1000, bb);
                k(p3.Satir == 15 && Math.Abs(p3.KalanUs - 40) < 1e-6, "ref bb +1ms");
                var p4 = Referans.Faz(-1000, hd);
                k(p4.Satir == -28 && p4.Piksel == -330, "ref 1080i50 -1ms");
                var p5 = Referans.Faz(-1000, g3);
                k(p5.Satir == -56 && p5.Piksel == -660, "ref 1080p50 -1ms");
                k(Referans.Faz(-500, hd).Satir == -14 && Referans.Faz(-500, hd).Piksel == -165, "ref 1080i50 -0.5ms");
                var p0 = Referans.Faz(0, bb);
                k(p0.Satir == 0 && p0.Piksel == 0 && p0.AltSatir == null, "ref zero");
                k(Referans.Faz(-1000, hd, -5).Piksel == -335, "ref offset");
                k(Math.Abs(Referans.ZamanUs(-16, 324, bb) + 1000) < 1e-6, "ref reverse bb");
                k(Math.Abs(Referans.ZamanUs(-28, -335, hd, -5) + 1000) < 1e-3, "ref reverse offset");
                k(Math.Abs(Referans.PozitifUs(-1000, bb) - 39000) < 1e-6, "ref positive eq");
                k(Math.Abs(bb.SatirUs - 64) < 1e-9, "ref bb line 64us");
                var sv = Referans.SeviyeCoz(Referans.SeviyeYaz(new List<RefSeviye> { new RefSeviye { Ad = "Kaynak", Ms = -1 }, new RefSeviye { Ad = "Mikser", Ms = -0.5 } }));
                k(sv.Count == 2 && sv[0].Ms == -1 && sv[1].Ms == -0.5 && sv[0].Ad == "Kaynak", "ref levels codec");
                k(Bicim.Ondalik("-0,5") == -0.5 && Bicim.Ondalik("−1") == -1, "ref decimal comma");
                k(Bicim.LP(-16, 324) == "-16 L / +324 P", "ref format L/P");

                // Biçim
                k(Bicim.Bps(2073600000) == "2.074 Gb/s" && Bicim.Ms(0.0125, true) == "+12.500 ms" && Bicim.Ms(-0.0125, true) == "-12.500 ms", "format");

                // Kılavuz
                foreach (var kod in Dil.Kodlar)
                {
                    var kmd = Kilavuz.Md(kod);
                    var html = kmd == null ? "" : Kilavuz.Html(kmd);
                    var eksik = new[] { "baslangic", "kurulum", "subnet", "video", "audio", "timecode", "refphase", "ntp", "dns", "ping", "port", "guncelleme" }
                        .Where(x => !html.Contains("id=\"" + x + "\"")).ToList();
                    k(kmd != null && eksik.Count == 0, "Kılavuz gömülü (" + kod + ")" + (eksik.Count > 0 ? " eksik: " + string.Join(",", eksik) : ""));
                }

                // Masaüstü kısayolu (geçici klasörde)
                string lnk = Path.Combine(Path.GetTempPath(), "technoscope-test-" + Guid.NewGuid().ToString("N") + ".lnk");
                Kisayol.Yaz(lnk, Application.ExecutablePath);
                k(File.Exists(lnk) && string.Equals(Kisayol.Hedef(lnk), Application.ExecutablePath, StringComparison.OrdinalIgnoreCase), "desktop shortcut");
                File.Delete(lnk);
                EskiMenu.Sil();

                // Windows ile başlat (test adıyla)
                k(Path.GetFileName(Kisayol.Yol) == "BE Tools.lnk", "short shortcut name");
                WindowsBaslat.Ad = "BE Tools Test " + Guid.NewGuid().ToString("N");
                WindowsBaslat.Ayarla(true); bool acildi = WindowsBaslat.Acik;
                WindowsBaslat.Ayarla(false);
                k(acildi && !WindowsBaslat.Acik, "start with Windows on/off");

                // Çeviriler
                var bozuk = Metinler.Tablo.Where(x => x.Value.Length != 3 || x.Value.Any(string.IsNullOrEmpty)).Select(x => x.Key).ToList();
                k(bozuk.Count == 0, "strings have 3 languages" + (bozuk.Count > 0 ? " (" + string.Join(",", bozuk) + ")" : ""));

                // Arayüz: her sayfa üç dilde ve iki temada kurulabiliyor
                Ayar.Kapali = true;
                for (int d = 0; d < 3; d++)
                    for (int t = 0; t < 2; t++)
                    {
                        Dil.K = d; Tema.Koyu = t == 1;
                        using (var form = new AnaForm())
                            foreach (var arac in AnaForm.Araclar)
                            {
                                string hata = form.SayfaDene(arac);
                                if (hata != null) k(false, "Sayfa " + arac + " (" + Dil.Kodlar[d] + "): " + hata);
                            }
                    }
                k(true, "Sayfalar kuruluyor");
            }
            catch (Exception ex) { k(false, "İstisna: " + ex); }
            sb.AppendLine(ok ? "SONUC: BASARILI" : "SONUC: BASARISIZ");
            try { File.WriteAllText(dosya, sb.ToString(), Encoding.UTF8); } catch { }
            Console.Write(sb.ToString());
            return ok ? 0 : 1;
        }

        // Web sitesi için ekran görüntüsü:  --ekran dosya.png tr|en|de acik|koyu [araç]
        static int EkranGoruntusu(string[] a)
        {
            try
            {
                Dil.K = Math.Max(0, Array.IndexOf(Dil.Kodlar, a.Length > 2 ? a[2] : "tr"));
                Tema.Koyu = a.Length > 3 && a[3] == "koyu";
                Ayar.Kapali = true;
                if (a.Length > 4) Ayar.Koy("son", a[4]);
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                using (var f = new AnaForm { StartPosition = FormStartPosition.Manual, Location = new Point(0, 0), ShowInTaskbar = false, MaximumSize = new Size(4000, 4000) })
                {
                    f.Show();
                    for (int i = 0; i < 30; i++) { Application.DoEvents(); Thread.Sleep(20); }
                    f.CizimeHazirla();
                    using (var tum = new Bitmap(f.Width, f.Height))
                    {
                        f.DrawToBitmap(tum, new Rectangle(Point.Empty, f.Size));
                        var ic = f.PointToScreen(Point.Empty);
                        var kayma = new Point(ic.X - f.Left, ic.Y - f.Top);
                        using (var b = tum.Clone(new Rectangle(kayma, f.ClientSize), tum.PixelFormat))
                            b.Save(a[1], System.Drawing.Imaging.ImageFormat.Png);
                    }
                    f.Close();
                }
                return 0;
            }
            catch (Exception ex) { Console.WriteLine(ex); return 1; }
        }
    }

    // ================= Sayfa düzeni =================
    class Satir
    {
        public Label Etiket; public SonucKutusu Deger;
        public string Yazi { set { Deger.Text = value ?? ""; } }
    }

    class Sayfa : Panel
    {
        public int Y = 12;
        public const int X1 = 16, X2 = 290, W2 = 380, Gen = 700;
        public Action Hesapla = () => { };
        public Action Kapaniyor = () => { };
        public bool Kapandi;

        public Sayfa() { Width = Gen; Location = new Point(0, 0); }

        public void Bitir() { Height = Y + 16; }

        public Label Bolum(string yazi)
        {
            Y += 6;
            var l = new Label { Text = yazi, Location = new Point(X1 - 4, Y), AutoSize = true, Font = new Font("Segoe UI Semibold", 11f) };
            Controls.Add(l);
            Y += 28;
            return l;
        }

        public Label EtiketEkle(string yazi, int y)
        {
            var l = new Label { Text = yazi, Location = new Point(X1, y + 3), Size = new Size(X2 - X1 - 8, 22), ForeColor = Tema.IkincilAcik, AutoEllipsis = true };
            Controls.Add(l);
            return l;
        }

        public T Alan<T>(string etiket, T c, int genislik = W2) where T : Control
        {
            EtiketEkle(etiket, Y);
            c.Location = new Point(X2, Y);
            c.Width = genislik;
            Controls.Add(c);
            Y += Math.Max(c.Height, 24) + 8;
            return c;
        }

        public TextBox Metin(string etiket, string anahtar, string varsayilan, bool mono = true, int genislik = W2)
        {
            var t = new TextBox { Text = Ayar.Al(anahtar, varsayilan) };
            if (mono) t.Font = new Font("Consolas", 10.5f);
            t.TextChanged += (o, e) => { Ayar.Koy(anahtar, t.Text); Hesapla(); };
            return Alan(etiket, t, genislik);
        }

        public ComboBox Secim(string etiket, string anahtar, IEnumerable<string> ogeler, int varsayilan, int genislik = W2)
        {
            var c = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, MaxDropDownItems = 16 };
            c.Items.AddRange(ogeler.Cast<object>().ToArray());
            int i = Ayar.AlSayi(anahtar, varsayilan);
            c.SelectedIndex = i >= 0 && i < c.Items.Count ? i : Math.Min(varsayilan, c.Items.Count - 1);
            c.SelectedIndexChanged += (o, e) => { if (anahtar != null) Ayar.Koy(anahtar, c.SelectedIndex.ToString(CultureInfo.InvariantCulture)); Hesapla(); };
            return Alan(etiket, c, genislik);
        }

        public NumericUpDown Sayi(string etiket, string anahtar, int min, int max, int varsayilan, int genislik = 100)
        {
            var n = new NumericUpDown { Minimum = min, Maximum = max, Font = new Font("Consolas", 10.5f) };
            n.Value = Math.Max(min, Math.Min(max, Ayar.AlSayi(anahtar, varsayilan)));
            n.ValueChanged += (o, e) => { Ayar.Koy(anahtar, ((int)n.Value).ToString(CultureInfo.InvariantCulture)); Hesapla(); };
            return Alan(etiket, n, genislik);
        }

        public Satir Sonuc(string etiket)
        {
            var s = new Satir { Etiket = EtiketEkle(etiket, Y) };
            s.Deger = new SonucKutusu { Location = new Point(X2, Y + 3), Width = Gen - X2 - 16 };
            Controls.Add(s.Deger);
            Y += 26;
            return s;
        }

        public Label Not(string yazi)
        {
            var font = new Font("Segoe UI", 9f);
            int w = Gen - 2 * X1;
            int h = TextRenderer.MeasureText(yazi, font, new Size(w, 0), TextFormatFlags.WordBreak).Height + 4;
            var l = new Label { Text = yazi, Location = new Point(X1, Y), ForeColor = Tema.IkincilAcik, Font = font, Size = new Size(w, h), UseMnemonic = false };
            Controls.Add(l);
            Y += h + 6;
            return l;
        }

        public Label Durum(int yukseklik = 22)
        {
            var l = new Label { Location = new Point(X1, Y), Size = new Size(Gen - 2 * X1, yukseklik), Tag = "renkli", Font = new Font("Segoe UI Semibold", 10f) };
            Controls.Add(l);
            Y += yukseklik + 6;
            return l;
        }

        public void DurumYaz(Label l, string yazi, Color renk) { l.Text = yazi ?? ""; l.ForeColor = renk; }

        public Button Dugme(string yazi, int x, int genislik = 130)
        {
            var b = new Button { Text = yazi, Location = new Point(x, Y), Size = new Size(genislik, 30), FlatStyle = FlatStyle.System };
            Controls.Add(b);
            return b;
        }

        // Ağ işlemi: arka planda çalıştır, bitince sayfa hâlâ açıksa sonucu göster
        public void Arkada<T>(Func<T> is_, Action<T, Exception> bitti)
        {
            new Thread(() =>
            {
                T r = default(T); Exception hata = null;
                try { r = is_(); } catch (Exception ex) { hata = ex; }
                try { if (!Kapandi && !IsDisposed && IsHandleCreated) BeginInvoke((Action)(() => { if (!Kapandi && !IsDisposed) bitti(r, hata); })); } catch { }
            }) { IsBackground = true }.Start();
        }
    }

    // ================= Ana pencere =================
    class AnaForm : Form
    {
        static readonly Color Koyu = Tema.Baslik;
        static readonly Color AcikMavi = Color.FromArgb(150, 200, 255);

        internal static readonly string AyarDosyasi = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Technoscope", "TechnoscopeTools.txt");
        public static string Baslik { get { return "Technoscope BE Tools"; } }
        public const string KisaAd = "BE Tools"; // görev çubuğu, pencere çubuğu, Alt+Tab, kısayol, saatin yanı
        public static readonly string[] Araclar = { "subnet", "video", "audio", "timecode", "refphase", "ntp", "dns", "ping", "port" };

        const string YouTubeAdres = "https://www.youtube.com/@Technoscope_Tv";
        const string InstagramAdres = "https://www.instagram.com/technoscope_tv/";
        const string FacebookAdres = "https://www.facebook.com/profile.php?id=61595733611951";
        const string GitHubAdres = "https://github.com/Technoscope-Tv/technoscope-tools-windows";
        const string MailAdres = "info@technoscopetv.com";

        readonly Panel nav, icerik;
        readonly Label lblAltDurum;
        readonly Dictionary<string, Button> navDugmeleri = new Dictionary<string, Button>();
        Sayfa sayfa;
        string seciliArac;
        volatile bool pingCalisiyor;
        volatile bool pingDur;

        protected override void OnLoad(EventArgs e) { Tema.Uygula(this); NavBoya(); base.OnLoad(e); }

        public AnaForm()
        {
            Text = KisaAd;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            if (Program.SonKonum.HasValue) { StartPosition = FormStartPosition.Manual; Location = Program.SonKonum.Value; }
            else StartPosition = FormStartPosition.CenterScreen;
            BackColor = Tema.Zemin;
            Font = new Font("Segoe UI", 9.5f);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96f, 96f);
            ClientSize = new Size(980, 794);
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            // ---- Başlık ----
            var header = new Panel { Location = new Point(0, 0), Size = new Size(980, 118), BackColor = Koyu, Tag = "baslik" };
            Controls.Add(header);
            var pic = new PictureBox { Location = new Point(16, 11), Size = new Size(96, 96), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Koyu };
            try
            {
                var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("logo.png");
                if (s != null) pic.Image = Image.FromStream(s);
            }
            catch { }
            header.Controls.Add(pic);
            var cmbDil = new ComboBox { Location = new Point(864, 12), Size = new Size(102, 24), DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f) };
            cmbDil.Items.AddRange(Dil.Adlar);
            cmbDil.SelectedIndex = Dil.K;
            cmbDil.SelectedIndexChanged += (o, e) =>
            {
                if (cmbDil.SelectedIndex == Dil.K) return;
                Dil.K = cmbDil.SelectedIndex;
                YenidenAc();
            };
            header.Controls.Add(cmbDil);
            header.Controls.Add(Tema.Dugmesi(new Point(828, 12), YenidenAc));
            var btnYardim = new Button
            {
                Text = "?", Location = new Point(792, 12), Size = new Size(30, 24), Tag = "sabit", FlatStyle = FlatStyle.Flat, BackColor = Tema.Baslik, ForeColor = Color.White,
                Cursor = Cursors.Hand, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), TabStop = false
            };
            btnYardim.FlatAppearance.BorderColor = Color.FromArgb(70, 90, 120);
            new ToolTip().SetToolTip(btnYardim, Dil.T("Bu aracın kılavuzu (F1)", "Manual for this tool (F1)", "Handbuch zu diesem Tool (F1)"));
            btnYardim.Click += (o, e) => KilavuzForm.Goster(seciliArac);
            header.Controls.Add(btnYardim);
            KeyPreview = true;
            KeyDown += (o, e) => { if (e.KeyCode == Keys.F1) { e.Handled = true; KilavuzForm.Goster(seciliArac); } };
            SosyalEkle(header, 870);
            header.Controls.Add(new Label { Text = "Technoscope BE Tools", Location = new Point(126, 22), AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 20f), BackColor = Koyu });
            header.Controls.Add(new Label { Text = Dil.S("app.subtitle") + "  ·  ST 2110 · AES67 · Genlock · NTP · DNS", Location = new Point(129, 64), AutoSize = true, UseMnemonic = false, ForeColor = AcikMavi, Font = new Font("Segoe UI", 10.5f), BackColor = Koyu });
            var lblBy = new Label { Text = "by Kamil Özgen  ·  Technoscope  ·  v" + Assembly.GetExecutingAssembly().GetName().Version.ToString(2), Location = new Point(129, 86), AutoSize = true, ForeColor = Color.FromArgb(120, 140, 170), Font = new Font("Segoe UI", 9f), BackColor = Koyu };
            header.Controls.Add(lblBy);
            Guncelleme.Bagla(this, lblBy, () => pingCalisiyor, Baslik, Dil.T("Güncellemeden önce ping'i durdurun.", "Stop the ping before updating.", "Vor dem Aktualisieren bitte den Ping stoppen."));

            // ---- Sol menü ----
            nav = new Panel { Location = new Point(12, 130), Size = new Size(220, 584), BorderStyle = BorderStyle.FixedSingle };
            Controls.Add(nav);
            int y = 10;
            Action<string> bolum = s =>
            {
                nav.Controls.Add(new Label { Text = s.ToUpper(Dil.K == 0 ? new CultureInfo("tr-TR") : CultureInfo.InvariantCulture), Location = new Point(12, y), AutoSize = true, ForeColor = Tema.IkincilAcik, Font = new Font("Segoe UI Semibold", 8.5f) });
                y += 24;
            };
            Action<string, string> dugme = (arac, yazi) =>
            {
                var b = new Button
                {
                    Text = "  " + yazi, Location = new Point(6, y), Size = new Size(206, 34), Tag = "sabit", FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft, Cursor = Cursors.Hand, TabStop = false
                };
                b.FlatAppearance.BorderSize = 0;
                b.Click += (o, e) => { if (arac == "manual") KilavuzForm.Goster(null); else Sec(arac); };
                nav.Controls.Add(b);
                navDugmeleri[arac] = b;
                y += 36;
            };
            bolum(Dil.S("sec.calc"));
            foreach (var a in new[] { "subnet", "video", "audio", "timecode", "refphase" }) dugme(a, Dil.S("tool." + a));
            y += 8;
            bolum(Dil.S("sec.net"));
            foreach (var a in new[] { "ntp", "dns", "ping", "port" }) dugme(a, Dil.S("tool." + a));
            y += 8;
            dugme("manual", "📖  " + Dil.S("tool.manual"));
            var lblSurum = new Label { Text = "technoscope · v" + Assembly.GetExecutingAssembly().GetName().Version.ToString(2), Location = new Point(12, 556), AutoSize = true, ForeColor = Tema.IkincilAcik, Font = new Font("Segoe UI", 8.5f) };
            nav.Controls.Add(lblSurum);

            // ---- İçerik ----
            icerik = new Panel { Location = new Point(244, 130), Size = new Size(724, 584), BorderStyle = BorderStyle.FixedSingle, AutoScroll = true };
            Controls.Add(icerik);

            lblAltDurum = new Label { Location = new Point(490, 724), Size = new Size(478, 22), ForeColor = Tema.IkincilAcik, Text = Dil.S("copyhint") };
            Controls.Add(lblAltDurum);
            // Pencerenin sağ altı (sol altta onay kutuları)
            var btnKisayol = new Button { Text = Dil.T("Masaüstüne kısayol oluştur", "Create desktop shortcut", "Desktop-Verknüpfung erstellen"), Location = new Point(762, 756), Size = new Size(206, 30), FlatStyle = FlatStyle.System };
            btnKisayol.Click += (o, e) => KisayolOlustur();
            Controls.Add(btnKisayol);
            new ToolTip().SetToolTip(btnKisayol, Dil.T("Masaüstüne BE Tools kısayolu koyar", "Puts the BE Tools shortcut on the desktop", "Legt die Verknüpfung BE Tools auf den Desktop"));
            OnayKutulariEkle();
            OneGelmeyiDinle();

            FormClosing += (o, e) =>
            {
                if (e.CloseReason == CloseReason.UserClosing && !cikiliyor && Ayar.Al("tepsi", "") == "1")
                {
                    e.Cancel = true;
                    Ayar.Kaydet(AyarDosyasi);
                    TepsiyeAl();
                    return;
                }
                if (gosterSaat != null) gosterSaat.Dispose();
                TepsiKaldir();
                SayfayiKapat();
                Ayar.Kaydet(AyarDosyasi);
            };

            string son = Ayar.Al("son", "subnet");
            Sec(Array.IndexOf(Araclar, son) >= 0 ? son : "subnet");
        }

        // ---------- Onay kutuları ve saatin yanındaki simge ----------
        internal static bool GizliBasla; // Windows açılışında saatin yanında başlanacak
        NotifyIcon tepsi; System.Windows.Forms.Timer gosterSaat; bool cikiliyor;
        [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr pencere);

        CheckBox Kutu(string yazi, int y, bool isaretli)
        {
            var c = new CheckBox { Text = yazi, Location = new Point(14, y), AutoSize = true, Checked = isaretli, ForeColor = Tema.Metin };
            Controls.Add(c);
            return c;
        }

        void OnayKutulariEkle()
        {
            var chkTepsi = Kutu(Dil.T("Çarpıya basınca kapanmasın, saatin yanında çalışsın", "Close button keeps it running next to the clock", "Schließen: neben der Uhr weiterlaufen"), 722, Ayar.Al("tepsi", "") == "1");
            chkTepsi.CheckedChanged += (o, e) => { Ayar.Koy("tepsi", chkTepsi.Checked ? "1" : ""); Ayar.Kaydet(AyarDosyasi); };
            var chkBaslat = Kutu(Dil.T("Windows ile başlat", "Start with Windows", "Mit Windows starten"), 744, !Ayar.Kapali && WindowsBaslat.Acik);
            chkBaslat.CheckedChanged += (o, e) =>
            {
                try { WindowsBaslat.Ayarla(chkBaslat.Checked); }
                catch (Exception ex) { lblAltDurum.Text = Dil.T("Ayarlanamadı: ", "Could not set: ", "Konnte nicht eingestellt werden: ") + ex.Message; }
            };
            var chkSaat = Kutu(Dil.T("Windows açılışında saatin yanında başlasın", "At Windows start, stay next to the clock", "Beim Windows-Start neben der Uhr starten"), 766, Ayar.Al("acilis-tepsi", "") == "1");
            chkSaat.CheckedChanged += (o, e) => { Ayar.Koy("acilis-tepsi", chkSaat.Checked ? "1" : ""); Ayar.Kaydet(AyarDosyasi); };
        }

        protected override void SetVisibleCore(bool value)
        {
            if (value && GizliBasla)
            {
                GizliBasla = false;
                if (!IsHandleCreated) CreateHandle();
                base.SetVisibleCore(false);
                TepsiyeAl();
                return;
            }
            base.SetVisibleCore(value);
        }

        void TepsiyeAl()
        {
            Hide();
            if (tepsi != null) return;
            var menu = new ContextMenuStrip();
            menu.Items.Add(Dil.T("Programı aç", "Open", "Öffnen"), null, (o, e) => OneGetir());
            menu.Items.Add(Dil.T("Çıkış", "Exit", "Beenden"), null, (o, e) => { cikiliyor = true; Close(); });
            tepsi = new NotifyIcon { Icon = Icon ?? SystemIcons.Application, Text = KisaAd, ContextMenuStrip = menu, Visible = true };
            tepsi.MouseClick += (o, e) => { if (e.Button == MouseButtons.Left) OneGetir(); };
        }

        // Kısayola yeniden basılınca (açık, küçültülmüş ya da saatin yanında) bu pencere öne gelir
        void OneGelmeyiDinle()
        {
            gosterSaat = new System.Windows.Forms.Timer { Interval = 300 };
            gosterSaat.Tick += (o, e) => { if (Program.Goster != null && Program.Goster.WaitOne(0)) OneGetir(); };
            gosterSaat.Start();
        }

        void OneGetir()
        {
            Show();
            if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
            Activate();
            SetForegroundWindow(Handle);
            // Menünün kendi tıklaması bitmeden menü atılmasın
            BeginInvoke((Action)TepsiKaldir);
        }

        void TepsiKaldir()
        {
            if (tepsi != null) { tepsi.Visible = false; tepsi.Dispose(); tepsi = null; }
        }

        void KisayolOlustur()
        {
            try
            {
                Kisayol.Yaz(Kisayol.Yol, Application.ExecutablePath);
                lblAltDurum.Text = Dil.S("shortcut.done");
            }
            catch (Exception ex) { MessageBox.Show(this, Dil.S("shortcut.fail") + "\n" + ex.Message, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        void YenidenAc()
        {
            Ayar.Kaydet(AyarDosyasi);
            Program.Yeniden = true;
            Program.SonKonum = Location;
            cikiliyor = true;
            BeginInvoke((Action)Close);
        }

        void NavBoya()
        {
            foreach (var kv in navDugmeleri)
            {
                bool s = kv.Key == seciliArac;
                kv.Value.BackColor = s ? Tema.Secili : Tema.Yuzey;
                kv.Value.ForeColor = s ? Tema.SeciliMetin : Tema.Metin;
                kv.Value.FlatAppearance.MouseOverBackColor = s ? Tema.Secili : (Tema.Koyu ? Color.FromArgb(48, 52, 58) : Color.FromArgb(236, 241, 247));
                kv.Value.Font = new Font("Segoe UI", 10f, s ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        void SayfayiKapat()
        {
            if (sayfa == null) return;
            sayfa.Kapandi = true;
            try { sayfa.Kapaniyor(); } catch { }
            icerik.Controls.Remove(sayfa);
            sayfa.Dispose();
            sayfa = null;
        }

        Sayfa Kur(string arac)
        {
            switch (arac)
            {
                case "subnet": return AltAgSayfasi();
                case "video": return VideoSayfasi();
                case "audio": return SesSayfasi();
                case "timecode": return TimecodeSayfasi();
                case "refphase": return ReferansSayfasi();
                case "ntp": return NtpSayfasi();
                case "dns": return DnsSayfasi();
                case "ping": return PingSayfasi();
                case "port": return PortSayfasi();
            }
            return null;
        }

        void Sec(string arac)
        {
            SayfayiKapat();
            seciliArac = arac;
            Ayar.Koy("son", arac);
            icerik.AutoScrollPosition = new Point(0, 0);
            sayfa = Kur(arac);
            sayfa.Bitir();
            Tema.Boya(sayfa);
            icerik.Controls.Add(sayfa);
            sayfa.Hesapla();
            NavBoya();
        }

        // Test: sayfa hatasız kuruluyor ve hesaplıyor mu?
        public string SayfaDene(string arac)
        {
            try { var s = Kur(arac); s.Bitir(); Tema.Boya(s); s.Hesapla(); s.Kapandi = true; s.Kapaniyor(); s.Dispose(); return null; }
            catch (Exception ex) { return ex.GetType().Name + ": " + ex.Message; }
        }

        public void CizimeHazirla() { ActiveControl = null; Refresh(); Application.DoEvents(); }

        static string S(string k) { return Dil.S(k); }

        // ---------- Alt Ağ / IP ----------
        Sayfa AltAgSayfasi()
        {
            var p = new Sayfa();
            p.Bolum(S("tool.subnet"));
            bool ayiriyor = false;
            var txtIp = p.Metin(S("subnet.ip"), "subnet.ip", "192.168.10.25");
            var onekler = Enumerable.Range(1, 32).Select(c => "/" + c + "  ·  " + AltAg.Yazi(AltAg.Maske(c)) + "  ·  " + AltAg.HostSayisi(c).ToString("N0", Dil.K == 2 ? new CultureInfo("de-DE") : Dil.K == 0 ? new CultureInfo("tr-TR") : CultureInfo.InvariantCulture) + " " + S("subnet.hostword"));
            var cmb = p.Secim(S("subnet.prefix"), null, onekler, 23);
            int cidr = Ayar.AlSayi("subnet.cidr", 24);
            cmb.SelectedIndex = Math.Max(1, Math.Min(32, cidr)) - 1;
            cmb.Font = new Font("Consolas", 10f);
            cmb.SelectedIndexChanged += (o, e) => Ayar.Koy("subnet.cidr", (cmb.SelectedIndex + 1).ToString(CultureInfo.InvariantCulture));
            p.Not(S("subnet.hint"));
            var durum = p.Durum();
            p.Bolum(S("result"));
            var ag = p.Sonuc(S("subnet.network"));
            var mask = p.Sonuc(S("subnet.mask"));
            var wild = p.Sonuc(S("subnet.wildcard"));
            var bc = p.Sonuc(S("subnet.broadcast"));
            var ilk = p.Sonuc(S("subnet.first"));
            var son = p.Sonuc(S("subnet.last"));
            var host = p.Sonuc(S("subnet.hosts"));
            var baslik = p.Bolum(S("subnet.ip"));
            var tur = p.Sonuc(S("subnet.type"));
            var mac = p.Sonuc(S("subnet.mcastmac"));

            p.Hesapla = () =>
            {
                // "10.0.0.5/16" ya da "10.0.0.5 255.255.0.0" yazılırsa IP ve öneki ayır
                string t = txtIp.Text.Trim();
                if (!ayiriyor && (t.Contains("/") || t.Contains(" ")))
                {
                    var a = AltAg.Hesapla(t);
                    if (a != null && a.Cidr >= 1)
                    {
                        ayiriyor = true;
                        cmb.SelectedIndex = a.Cidr - 1;
                        txtIp.Text = AltAg.Yazi(a.Ip);
                        txtIp.SelectionStart = txtIp.Text.Length;
                        ayiriyor = false;
                        return;
                    }
                }
                var r = AltAg.Hesapla(t + "/" + (cmb.SelectedIndex + 1));
                foreach (var s in new[] { ag, mask, wild, bc, ilk, son, host, tur, mac }) s.Yazi = "";
                if (r == null)
                {
                    p.DurumYaz(durum, t.Length > 0 ? S("invalid") : "", Tema.Kirmizi);
                    baslik.Text = S("subnet.ip");
                    return;
                }
                p.DurumYaz(durum, "", Tema.Metin);
                ag.Yazi = AltAg.Yazi(r.Ag) + "/" + r.Cidr;
                mask.Yazi = AltAg.Yazi(r.Maske);
                wild.Yazi = AltAg.Yazi(~r.Maske);
                bc.Yazi = AltAg.Yazi(r.Yayin);
                ilk.Yazi = AltAg.Yazi(r.Ilk);
                son.Yazi = AltAg.Yazi(r.Son);
                host.Yazi = r.Host.ToString(CultureInfo.InvariantCulture);
                baslik.Text = S("subnet.ip") + " " + AltAg.Yazi(r.Ip);
                tur.Yazi = S(AltAg.TurAnahtari(r.Ip));
                mac.Yazi = AltAg.Multicast(r.Ip) ? AltAg.MulticastMac(r.Ip) : "—";
            };
            return p;
        }

        // ---------- ST 2110-20 video ----------
        Sayfa VideoSayfasi()
        {
            var p = new Sayfa();
            p.Bolum(S("tool.video"));
            var cRes = p.Secim(S("video.res"), "video.res", Yayin.Cozunurlukler.Select(x => x.Ad), 1);
            var cHiz = p.Secim(S("video.rate"), "video.rate", Yayin.Hizlar.Select(x => x.Ad), 7);
            var cOrn = p.Secim(S("video.sampling"), "video.samp", Yayin.Orneklemeler.Select(x => x.Ad), 1);
            p.Bolum(S("result"));
            var yuk = p.Sonuc(S("video.payload"));
            var ip = p.Sonuc(S("video.ip"));
            var l2 = p.Sonuc(S("video.l2"));
            var hat = p.Sonuc(S("video.wire"));
            var pk = p.Sonuc(S("video.pktframe"));
            var pps = p.Sonuc(S("video.pps"));
            p.Bolum(S("video.fit"));
            var g10 = p.Sonuc("10 GbE");
            var g25 = p.Sonuc("25 GbE");
            var g100 = p.Sonuc("100 GbE");
            p.Not(S("video.note"));
            p.Hesapla = () =>
            {
                var res = Yayin.Cozunurlukler[cRes.SelectedIndex];
                var v = Yayin.Video(res.W, res.H, Yayin.Hizlar[cHiz.SelectedIndex].Fps, Yayin.Orneklemeler[cOrn.SelectedIndex]);
                yuk.Yazi = Bicim.Bps(v.Yuk); ip.Yazi = Bicim.Bps(v.Ip); l2.Yazi = Bicim.Bps(v.L2); hat.Yazi = Bicim.Bps(v.Hat);
                pk.Yazi = v.PaketKare.ToString(CultureInfo.InvariantCulture);
                pps.Yazi = Bicim.F(v.Pps, "0");
                g10.Yazi = ((int)(10e9 / v.Hat)).ToString(CultureInfo.InvariantCulture);
                g25.Yazi = ((int)(25e9 / v.Hat)).ToString(CultureInfo.InvariantCulture);
                g100.Yazi = ((int)(100e9 / v.Hat)).ToString(CultureInfo.InvariantCulture);
            };
            return p;
        }

        // ---------- ST 2110-30 / AES67 ses ----------
        Sayfa SesSayfasi()
        {
            var p = new Sayfa();
            p.Bolum(S("tool.audio"));
            var nKanal = p.Sayi(S("audio.channels"), "audio.ch", 1, 128, 8);
            var cHiz = p.Secim(S("audio.rate"), "audio.rate", Yayin.OrneklemeHizlari.Select(r => Bicim.F(r / 1000.0, "0.0") + " kHz"), 1);
            var cBit = p.Secim(S("audio.bits"), "audio.bits", Yayin.BitDerinlikleri.Select(b => b + " bit"), 1);
            var cPt = p.Secim(S("audio.ptime"), "audio.ptime", Yayin.PaketSureleri.Select(x => x.Ad), 0);
            p.Bolum(S("result"));
            var orn = p.Sonuc(S("audio.samples"));
            var boy = p.Sonuc(S("audio.payloadsize"));
            var pps = p.Sonuc(S("video.pps"));
            var yuk = p.Sonuc(S("audio.payload"));
            var ip = p.Sonuc(S("video.ip"));
            var l2 = p.Sonuc(S("video.l2"));
            var hat = p.Sonuc(S("video.wire"));
            var uyari = p.Durum(40);
            p.Not(S("audio.note"));
            p.Hesapla = () =>
            {
                var a = Yayin.Ses((int)nKanal.Value, Yayin.OrneklemeHizlari[cHiz.SelectedIndex], Yayin.BitDerinlikleri[cBit.SelectedIndex], Yayin.PaketSureleri[cPt.SelectedIndex].Sn);
                orn.Yazi = a.OrnekPaket.ToString(CultureInfo.InvariantCulture);
                boy.Yazi = a.YukBayt + " B";
                pps.Yazi = Bicim.F(a.Pps, "0");
                yuk.Yazi = Bicim.Bps(a.Yuk); ip.Yazi = Bicim.Bps(a.Ip); l2.Yazi = Bicim.Bps(a.L2); hat.Yazi = Bicim.Bps(a.Hat);
                p.DurumYaz(uyari, a.MtuSigar ? "" : S("audio.mtu"), Tema.Turuncu);
            };
            return p;
        }

        // ---------- Timecode ----------
        Sayfa TimecodeSayfasi()
        {
            var p = new Sayfa();
            p.Bolum(S("tool.timecode"));
            var cHiz = p.Secim(S("tc.rate"), "tc.rate", Timecode.Hizlar.Select(x => x.Ad), 2);
            p.Not(S("tc.hint"));
            var a = p.Metin("A", "tc.a", "01:00:00:00", true, 200);
            var op = p.Secim(S("tc.op"), "tc.op", new[] { "+", "−" }, 0, 80);
            var b = p.Metin("B", "tc.b", "00:00:10:00", true, 200);
            var durum = p.Durum();
            p.Bolum(S("result"));
            var sonuc = p.Sonuc(S("tc.result"));
            var kare = p.Sonuc(S("tc.frames"));
            var sure = p.Sonuc(S("tc.realtime"));
            var ak = p.Sonuc("A → " + S("tc.frames"));
            var bk = p.Sonuc("B → " + S("tc.frames"));
            p.Bolum(S("tc.fromframes"));
            var kGiris = p.Metin(S("tc.frames"), "tc.frames", "90000", true, 200);
            var kTc = p.Sonuc("TC");
            var kSure = p.Sonuc(S("tc.realtime"));
            p.Hesapla = () =>
            {
                var r = Timecode.Hizlar[cHiz.SelectedIndex];
                var fa = Timecode.Coz(a.Text, r);
                var fb = Timecode.Coz(b.Text, r);
                if (fa != null && fb != null)
                {
                    int res = op.SelectedIndex == 0 ? fa.Value + fb.Value : fa.Value - fb.Value;
                    p.DurumYaz(durum, "", Tema.Metin);
                    sonuc.Yazi = Timecode.Yazi(res, r);
                    kare.Yazi = res.ToString(CultureInfo.InvariantCulture);
                    sure.Yazi = Bicim.Sure(Math.Abs(res) / r.Gercek, res < 0);
                    ak.Yazi = fa.Value.ToString(CultureInfo.InvariantCulture);
                    bk.Yazi = fb.Value.ToString(CultureInfo.InvariantCulture);
                }
                else
                {
                    p.DurumYaz(durum, S("invalid"), Tema.Kirmizi);
                    foreach (var s in new[] { sonuc, kare, sure, ak, bk }) s.Yazi = "";
                }
                var n = Bicim.Tam(kGiris.Text);
                kTc.Yazi = n == null ? "" : Timecode.Yazi(n.Value, r);
                kSure.Yazi = n == null ? "" : Bicim.Sure(Math.Abs((double)n.Value) / r.Gercek, n.Value < 0);
            };
            return p;
        }

        // ---------- Referans fazı (genlock) ----------
        Sayfa ReferansSayfasi()
        {
            var p = new Sayfa();
            p.Bolum(S("tool.refphase"));
            var cFmt = p.Secim(S("ref.format"), "ref.format", Referans.Formatlar.Select(x => x.Ad), 0);
            int gy = p.Y;
            var txtGecikme = p.Metin(S("ref.delay"), "ref.delay", "-1", true, 200);
            var cBirim = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(Sayfa.X2 + 210, gy), Width = 70 };
            cBirim.Items.AddRange(new object[] { "ms", "µs" });
            cBirim.SelectedIndex = Ayar.Al("ref.unitUs", "0") == "1" ? 1 : 0;
            cBirim.SelectedIndexChanged += (o, e) => { Ayar.Koy("ref.unitUs", cBirim.SelectedIndex == 1 ? "1" : "0"); p.Hesapla(); };
            p.Controls.Add(cBirim);
            p.Not(S("ref.note"));
            var durum = p.Durum();

            p.Bolum(S("result"));
            var lus = p.Sonuc(S("ref.lines_us"));
            var lpx = p.Sonuc(S("ref.lines_px"));
            var alt = p.Sonuc(S("ref.lines_px_alt"));
            var poz = p.Sonuc(S("ref.positive"));
            var pozlp = p.Sonuc("");

            p.Bolum(S("ref.levels"));
            int ly = p.Y;
            var lst = new ListBox { Location = new Point(Sayfa.X1, ly), Size = new Size(380, 110), Font = new Font("Consolas", 10f), IntegralHeight = false };
            p.Controls.Add(lst);
            var txtAd = new TextBox { Location = new Point(Sayfa.X1 + 392, ly), Width = 276 };
            p.Controls.Add(txtAd);
            var lblAd = new Label { Text = S("ref.levelname"), Location = new Point(Sayfa.X1 + 392, ly + 28), AutoSize = true, ForeColor = Tema.IkincilAcik, Font = new Font("Segoe UI", 8.5f) };
            p.Controls.Add(lblAd);
            var btnEkle = new Button { Text = "+ " + S("ref.add"), Location = new Point(Sayfa.X1 + 392, ly + 50), Size = new Size(276, 28), FlatStyle = FlatStyle.System };
            p.Controls.Add(btnEkle);
            var btnSil = new Button { Text = S("ref.delete"), Location = new Point(Sayfa.X1 + 392, ly + 82), Size = new Size(110, 28), FlatStyle = FlatStyle.System };
            p.Controls.Add(btnSil);
            p.Y = ly + 118;
            p.Not(S("ref.levelshint"));

            p.Bolum(S("ref.reverse"));
            var txtSatir = p.Metin(S("ref.lines"), "ref.revLines", "-16", true, 140);
            var txtPiksel = p.Metin(S("ref.pixels"), "ref.revPixels", "324", true, 140);
            var zaman = p.Sonuc(S("ref.time"));
            var zamanUs = p.Sonuc("");

            p.Bolum(S("ref.info"));
            var nOfset = p.Sayi(S("ref.offset"), "ref.offset", -100, 100, 0);
            var sSure = p.Sonuc(S("ref.linedur"));
            var pSure = p.Sonuc(S("ref.pixdur"));
            var orn = p.Sonuc(S("ref.samples"));
            var kSure = p.Sonuc(S("ref.framedur"));
            p.Not(S("ref.offsethint"));

            Func<double?> gecikmeUs = () =>
            {
                var d = Bicim.Ondalik(txtGecikme.Text);
                if (d == null) return null;
                return cBirim.SelectedIndex == 1 ? d.Value : d.Value * 1000;
            };
            Action seviyeleriGoster = () =>
            {
                lst.Items.Clear();
                foreach (var s in Referans.SeviyeCoz(Ayar.Al("ref.levels", "")))
                    lst.Items.Add((s.Ad.Length > 18 ? s.Ad.Substring(0, 17) + "…" : s.Ad.PadRight(18)) + "  " + Bicim.Isaretli(s.Ms, "0.###") + " ms");
            };
            seviyeleriGoster();
            btnEkle.Click += (o, e) =>
            {
                var d = gecikmeUs();
                string ad = txtAd.Text.Trim();
                if (d == null || ad.Length == 0) { txtAd.Focus(); return; }
                var l = Referans.SeviyeCoz(Ayar.Al("ref.levels", ""));
                l.Add(new RefSeviye { Ad = ad, Ms = d.Value / 1000 });
                Ayar.Koy("ref.levels", Referans.SeviyeYaz(l));
                txtAd.Text = "";
                seviyeleriGoster();
            };
            txtAd.KeyDown += (o, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnEkle.PerformClick(); } };
            btnSil.Click += (o, e) =>
            {
                int i = lst.SelectedIndex;
                var l = Referans.SeviyeCoz(Ayar.Al("ref.levels", ""));
                if (i < 0 || i >= l.Count) return;
                l.RemoveAt(i);
                Ayar.Koy("ref.levels", Referans.SeviyeYaz(l));
                seviyeleriGoster();
            };
            lst.DoubleClick += (o, e) =>
            {
                int i = lst.SelectedIndex;
                var l = Referans.SeviyeCoz(Ayar.Al("ref.levels", ""));
                if (i < 0 || i >= l.Count) return;
                cBirim.SelectedIndex = 0;
                txtGecikme.Text = l[i].Ms.ToString("0.######", CultureInfo.InvariantCulture);
            };

            p.Hesapla = () =>
            {
                var f = Referans.Formatlar[cFmt.SelectedIndex];
                int ofset = (int)nOfset.Value;
                var d = gecikmeUs();
                btnEkle.Enabled = d != null;
                foreach (var s in new[] { lus, lpx, alt, poz, pozlp }) s.Yazi = "";
                if (d == null) p.DurumYaz(durum, S("invalid"), Tema.Kirmizi);
                else
                {
                    p.DurumYaz(durum, "", Tema.Metin);
                    var r = Referans.Faz(d.Value, f, ofset);
                    lus.Yazi = Bicim.Isaretli(r.Satir) + " L / " + Bicim.Isaretli(r.KalanUs, "0.000") + " µs";
                    lpx.Yazi = Bicim.LP(r.Satir, r.Piksel);
                    alt.Yazi = r.AltSatir.HasValue ? Bicim.LP(r.AltSatir.Value, r.AltPiksel.Value) : "—";
                    if (d.Value < 0)
                    {
                        double pz = Referans.PozitifUs(d.Value, f);
                        var rp = Referans.Faz(pz, f, ofset);
                        poz.Yazi = Bicim.F(pz / 1000, "0.000") + " ms";
                        pozlp.Yazi = Bicim.LP(rp.Satir, rp.Piksel);
                    }
                    else poz.Yazi = "—";
                }
                var ls = Bicim.Tam(txtSatir.Text);
                var ps = Bicim.Tam(txtPiksel.Text);
                if (ls != null && ps != null)
                {
                    double t = Referans.ZamanUs(ls.Value, ps.Value, f, ofset);
                    zaman.Yazi = Bicim.Isaretli(t / 1000, "0.0000") + " ms";
                    zamanUs.Yazi = Bicim.Isaretli(t, "0.000") + " µs";
                }
                else { zaman.Yazi = ""; zamanUs.Yazi = ""; }
                sSure.Yazi = Bicim.F(f.SatirUs, "0.000") + " µs";
                pSure.Yazi = Bicim.F(f.PikselUs * 1000, "0.000") + " ns";
                orn.Yazi = f.Ornek.ToString(CultureInfo.InvariantCulture);
                kSure.Yazi = Bicim.F(f.KareUs / 1000, "0.000") + " ms";
            };
            return p;
        }

        // ---------- NTP kontrol ----------
        Sayfa NtpSayfasi()
        {
            var p = new Sayfa();
            p.Bolum(S("tool.ntp"));
            var txt = p.Metin(S("net.host"), "ntp.host", "pool.ntp.org", true, 260);
            var btn = new Button { Text = S("net.query"), Location = new Point(Sayfa.X2 + 268, txt.Top - 2), Size = new Size(112, 28), FlatStyle = FlatStyle.System };
            p.Controls.Add(btn);
            var durum = p.Durum();
            p.Bolum(S("result"));
            var ofset = p.Sonuc(S("ntp.offset"));
            var gec = p.Sonuc(S("ntp.delay"));
            var str = p.Sonuc(S("ntp.stratum"));
            var refid = p.Sonuc(S("ntp.refid"));
            var saat = p.Sonuc(S("ntp.servertime"));
            var leap = p.Sonuc(S("ntp.leap"));
            var kg = p.Sonuc(S("ntp.rootdelay"));
            var kd = p.Sonuc(S("ntp.rootdisp"));
            var ver = p.Sonuc(S("ntp.version"));
            p.Not(S("ntp.note"));
            var hepsi = new[] { ofset, gec, str, refid, saat, leap, kg, kd, ver };
            Action sor = () =>
            {
                string h = txt.Text.Trim();
                if (h.Length == 0) return;
                foreach (var s in hepsi) s.Yazi = "";
                btn.Enabled = false;
                p.DurumYaz(durum, S("net.busy"), Tema.Ikincil);
                p.Arkada(() => Ntp.Sor(h), (r, hata) =>
                {
                    btn.Enabled = true;
                    if (hata != null) { p.DurumYaz(durum, Ag.HataYazi(hata), Tema.Kirmizi); return; }
                    if (r.Stratum == 0) p.DurumYaz(durum, S("ntp.kod") + (string.IsNullOrEmpty(r.RefId) ? "" : " — " + r.RefId), Tema.Kirmizi);
                    else if (r.Stratum >= 16 || r.Leap == 3) p.DurumYaz(durum, S("ntp.unsync"), Tema.Turuncu);
                    else if (Math.Abs(r.Ofset) < 0.010) p.DurumYaz(durum, S("ntp.good"), Tema.Yesil);
                    else if (Math.Abs(r.Ofset) < 0.100) p.DurumYaz(durum, S("ntp.warn"), Tema.Turuncu);
                    else p.DurumYaz(durum, S("ntp.bad"), Tema.Kirmizi);
                    ofset.Yazi = Bicim.Ms(r.Ofset, true);
                    gec.Yazi = Bicim.Ms(r.Gecikme);
                    str.Yazi = r.Stratum.ToString(CultureInfo.InvariantCulture);
                    refid.Yazi = string.IsNullOrEmpty(r.RefId) ? "-" : r.RefId;
                    saat.Yazi = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddTicks((long)(r.SunucuUnix * 1e7)).ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
                    leap.Yazi = S("leap." + r.Leap);
                    kg.Yazi = Bicim.Ms(r.KokGecikme);
                    kd.Yazi = Bicim.Ms(r.KokDagilim);
                    ver.Yazi = "v" + r.Surum;
                });
            };
            btn.Click += (o, e) => sor();
            txt.KeyDown += (o, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; sor(); } };
            return p;
        }

        // ---------- DNS sorgu ----------
        Sayfa DnsSayfasi()
        {
            var p = new Sayfa();
            p.Bolum(S("tool.dns"));
            var txtSrv = p.Metin(S("dns.server"), "dns.server", "", true, 260);
            var txtAd = p.Metin(S("dns.name"), "dns.name", "technoscopetv.com", true, 260);
            var cTur = p.Secim(S("dns.type"), "dns.type", Dns_.TurAdlari, 0, 120);
            var btn = new Button { Text = S("net.query"), Location = new Point(Sayfa.X2 + 268, txtAd.Top - 2), Size = new Size(112, 28), FlatStyle = FlatStyle.System };
            p.Controls.Add(btn);
            p.Not(S("dns.serverhint"));
            var durum = p.Durum();
            p.Bolum(S("result"));
            var rc = p.Sonuc(S("dns.rcode"));
            var sure = p.Sonuc(S("dns.time"));
            var aa = p.Sonuc(S("dns.auth"));
            var kirpik = p.Durum();
            p.Bolum(S("dns.answers"));
            var kayit = new TextBox
            {
                Location = new Point(Sayfa.X1, p.Y), Size = new Size(Sayfa.Gen - 2 * Sayfa.X1, 170), Multiline = true, ReadOnly = true,
                ScrollBars = ScrollBars.Vertical, Font = new Font("Consolas", 10f), WordWrap = false
            };
            p.Controls.Add(kayit);
            p.Y += 178;

            Action sor = () =>
            {
                string n = txtAd.Text.Trim(), srv = txtSrv.Text.Trim();
                int tur = Dns_.TurKodlari[cTur.SelectedIndex];
                if (n.Length == 0) return;
                rc.Yazi = ""; sure.Yazi = ""; aa.Yazi = ""; kayit.Text = ""; p.DurumYaz(kirpik, "", Tema.Turuncu);
                var sw = Stopwatch.StartNew();
                if (srv.Length == 0)
                {
                    if (tur != 1 && tur != 28 && tur != 12) { p.DurumYaz(durum, S("dns.systemonly"), Tema.Kirmizi); return; }
                    btn.Enabled = false;
                    p.DurumYaz(durum, S("net.busy"), Tema.Ikincil);
                    p.Arkada(() =>
                    {
                        if (tur == 12)
                        {
                            IPAddress ip;
                            if (!IPAddress.TryParse(n, out ip)) throw new NetHata("invalid");
                            try { var h = Dns.GetHostEntry(ip).HostName; return h == ip.ToString() ? new string[0] : new[] { h }; }
                            catch (SocketException) { return new string[0]; }
                        }
                        var fam = tur == 1 ? AddressFamily.InterNetwork : AddressFamily.InterNetworkV6;
                        return Dns.GetHostAddresses(n).Where(a => a.AddressFamily == fam).Select(a => a.ToString()).Distinct().ToArray();
                    }, (l, hata) =>
                    {
                        btn.Enabled = true;
                        sure.Yazi = Bicim.Ms(sw.Elapsed.TotalSeconds);
                        if (hata != null) { p.DurumYaz(durum, Ag.HataYazi(hata), Tema.Kirmizi); return; }
                        p.DurumYaz(durum, S("dns.system"), Tema.Yesil);
                        kayit.Text = l.Length == 0 ? S("dns.noanswer") : string.Join("\r\n", l);
                    });
                    return;
                }
                string qname = n;
                if (tur == 12) { var t = Dns_.TersAd(n); if (t != null) qname = t; }
                int qid = new Random().Next(0, 65536);
                var paket = Dns_.Sorgu(qname, tur, qid);
                if (paket == null) { p.DurumYaz(durum, S("invalid"), Tema.Kirmizi); return; }
                btn.Enabled = false;
                p.DurumYaz(durum, S("net.busy"), Tema.Ikincil);
                p.Arkada(() =>
                {
                    var ip = Ag.Coz(srv);
                    var c = Ag.UdpSor(ip, 53, 3000, () => Tuple.Create(paket, 0.0));
                    var y = Dns_.Coz(c.Item1);
                    if (y == null || y.Id != qid) throw new NetHata("net.badreply");
                    return y;
                }, (y, hata) =>
                {
                    btn.Enabled = true;
                    sure.Yazi = Bicim.Ms(sw.Elapsed.TotalSeconds);
                    if (hata != null) { p.DurumYaz(durum, Ag.HataYazi(hata), Tema.Kirmizi); return; }
                    p.DurumYaz(durum, y.Rcode == 0 ? "✓ " + Dns_.RcodeAdi(y.Rcode) : "✗ " + Dns_.RcodeAdi(y.Rcode), y.Rcode == 0 ? Tema.Yesil : Tema.Kirmizi);
                    rc.Yazi = Dns_.RcodeAdi(y.Rcode);
                    aa.Yazi = y.Yetkili ? S("yes") : S("no");
                    if (y.Kirpik) p.DurumYaz(kirpik, S("dns.truncated"), Tema.Turuncu);
                    kayit.Text = y.Kayitlar.Count == 0 ? S("dns.noanswer")
                        : string.Join("\r\n", y.Kayitlar.Select(x => x.Veri + "\r\n    " + Dns_.TurAdi(x.Tur) + "  ·  TTL " + x.Ttl + "  ·  " + x.Ad));
                });
            };
            btn.Click += (o, e) => sor();
            txtAd.KeyDown += (o, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; sor(); } };
            return p;
        }

        // ---------- Ping ----------
        Sayfa PingSayfasi()
        {
            var p = new Sayfa();
            p.Bolum(S("tool.ping"));
            var txt = p.Metin(S("net.target"), "ping.host", "192.168.1.1", true, 260);
            var nSay = p.Sayi(S("ping.count"), "ping.count", 1, 100, 4);
            var btn = new Button { Text = S("net.start"), Location = new Point(Sayfa.X2 + 268, txt.Top - 2), Size = new Size(112, 28), FlatStyle = FlatStyle.System };
            p.Controls.Add(btn);
            p.Not(S("ping.note"));
            var cikti = new TextBox
            {
                Location = new Point(Sayfa.X1, p.Y), Size = new Size(Sayfa.Gen - 2 * Sayfa.X1, 190), Multiline = true, ReadOnly = true,
                ScrollBars = ScrollBars.Vertical, Font = new Font("Consolas", 10f)
            };
            p.Controls.Add(cikti);
            p.Y += 198;
            p.Bolum(S("result"));
            var gon = p.Sonuc(S("ping.sent"));
            var al = p.Sonuc(S("ping.recv"));
            var kayip = p.Sonuc(S("ping.loss"));
            var rtt = p.Sonuc(S("ping.rtt"));

            Action<string> yaz = s => { if (!p.Kapandi) { cikti.AppendText(s + "\r\n"); } };
            Action baslat = () =>
            {
                if (pingCalisiyor) { pingDur = true; return; }
                string h = txt.Text.Trim();
                if (h.Length == 0) return;
                int adet = (int)nSay.Value;
                cikti.Text = ""; gon.Yazi = ""; al.Yazi = ""; kayip.Yazi = ""; rtt.Yazi = "";
                pingCalisiyor = true; pingDur = false;
                btn.Text = "■ " + S("net.stop");
                string zaman = S("ping.lost");
                new Thread(() =>
                {
                    var sureler = new List<double>(); int gonderilen = 0;
                    Action<string> post = s => { try { if (!p.Kapandi) p.BeginInvoke(yaz, s); } catch { } };
                    try
                    {
                        var ip = Ag.Coz(h);
                        post("PING " + h + (ip.ToString() == h ? "" : " (" + ip + ")"));
                        var veri = Encoding.ASCII.GetBytes("technoscope tools ping 0123456789abcdefghijkl");
                        using (var ping = new Ping())
                            for (int i = 1; i <= adet && !pingDur; i++)
                            {
                                var sw = Stopwatch.StartNew();
                                gonderilen++;
                                string satir;
                                try
                                {
                                    var c = ping.Send(ip, 2000, veri);
                                    double ms = sw.Elapsed.TotalMilliseconds;
                                    if (c.Status == IPStatus.Success)
                                    {
                                        sureler.Add(ms);
                                        satir = "seq=" + i + "   " + Bicim.F(ms, "0.00") + " ms" + (c.Options != null ? "   TTL=" + c.Options.Ttl : "");
                                    }
                                    else satir = "seq=" + i + "   " + (c.Status == IPStatus.TimedOut ? zaman : c.Status.ToString());
                                }
                                catch (PingException ex) { satir = "seq=" + i + "   " + (ex.InnerException != null ? ex.InnerException.Message : ex.Message); }
                                post(satir);
                                if (i < adet) { int kalan = 1000 - (int)sw.ElapsedMilliseconds; while (kalan > 0 && !pingDur) { Thread.Sleep(Math.Min(100, kalan)); kalan -= 100; } }
                            }
                    }
                    catch (Exception ex) { post(Ag.HataYazi(ex)); }
                    try
                    {
                        p.BeginInvoke((Action)(() =>
                        {
                            pingCalisiyor = false;
                            if (p.Kapandi) return;
                            btn.Text = S("net.start");
                            gon.Yazi = gonderilen.ToString(CultureInfo.InvariantCulture);
                            al.Yazi = sureler.Count.ToString(CultureInfo.InvariantCulture);
                            kayip.Yazi = gonderilen > 0 ? Bicim.F((gonderilen - sureler.Count) * 100.0 / gonderilen, "0") + " %" : "-";
                            rtt.Yazi = sureler.Count > 0 ? Bicim.F(sureler.Min(), "0.00") + " / " + Bicim.F(sureler.Average(), "0.00") + " / " + Bicim.F(sureler.Max(), "0.00") + " ms" : "";
                        }));
                    }
                    catch { pingCalisiyor = false; }
                }) { IsBackground = true }.Start();
            };
            btn.Click += (o, e) => baslat();
            txt.KeyDown += (o, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; baslat(); } };
            p.Kapaniyor = () => { pingDur = true; };
            return p;
        }

        // ---------- Port testi ----------
        Sayfa PortSayfasi()
        {
            var p = new Sayfa();
            p.Bolum(S("tool.port"));
            var txt = p.Metin(S("net.target"), "port.host", "192.168.1.1", true, 260);
            var txtPort = p.Metin(S("port.port"), "port.port", "80", true, 100);
            var cSik = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(Sayfa.X2 + 110, txtPort.Top), Width = 270, MaxDropDownItems = 16 };
            cSik.Items.Add(S("port.common") + "…");
            for (int i = 0; i < Ag.SikPortlar.Length; i++) cSik.Items.Add(Ag.SikPortlar[i] + " — " + Ag.SikPortAdlari[i]);
            cSik.SelectedIndex = 0;
            cSik.SelectedIndexChanged += (o, e) => { if (cSik.SelectedIndex > 0) txtPort.Text = Ag.SikPortlar[cSik.SelectedIndex - 1].ToString(CultureInfo.InvariantCulture); };
            p.Controls.Add(cSik);
            var btn = new Button { Text = S("net.test"), Location = new Point(Sayfa.X2 + 268, txt.Top - 2), Size = new Size(112, 28), FlatStyle = FlatStyle.System };
            p.Controls.Add(btn);
            p.Not(S("port.tcponly"));
            p.Bolum(S("result"));
            var durum = p.Durum();
            var sure = p.Sonuc(S("port.time"));
            Action test = () =>
            {
                string h = txt.Text.Trim();
                int port;
                if (h.Length == 0 || !int.TryParse(txtPort.Text.Trim(), out port) || port < 1 || port > 65535) { p.DurumYaz(durum, S("invalid"), Tema.Kirmizi); return; }
                btn.Enabled = false; sure.Yazi = "";
                p.DurumYaz(durum, S("net.busy"), Tema.Ikincil);
                double sn = 0;
                p.Arkada(() => Ag.Port(h, port, 3000, out sn), (d, hata) =>
                {
                    btn.Enabled = true;
                    if (hata != null) { p.DurumYaz(durum, "✗ " + Ag.HataYazi(hata), Tema.Kirmizi); return; }
                    if (d == Ag.PortDurum.Acik) { p.DurumYaz(durum, S("port.open"), Tema.Yesil); sure.Yazi = Bicim.Ms(sn); }
                    else if (d == Ag.PortDurum.Kapali) p.DurumYaz(durum, S("port.closed"), Tema.Kirmizi);
                    else p.DurumYaz(durum, S("port.noanswer"), Tema.Turuncu);
                });
            };
            btn.Click += (o, e) => test();
            txt.KeyDown += (o, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; test(); } };
            txtPort.KeyDown += (o, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; test(); } };
            return p;
        }

        // ================= Sosyal medya ve iletişim =================
        internal static void Ac(string adres)
        {
            try { Process.Start(new ProcessStartInfo("explorer.exe", "\"" + adres + "\"") { UseShellExecute = true }); }
            catch
            {
                try { Process.Start(new ProcessStartInfo(adres) { UseShellExecute = true }); } catch { }
            }
        }

        static Bitmap Simge(int tur)
        {
            int s = 26;
            var b = new Bitmap(s, s);
            using (var g = Graphics.FromImage(b))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                if (tur == 0)
                {
                    using (var yol = Yuvarlak(new Rectangle(1, 5, s - 2, s - 10), 6)) g.FillPath(new SolidBrush(Color.FromArgb(255, 0, 0)), yol);
                    g.FillPolygon(Brushes.White, new[] { new PointF(10.5f, 9), new PointF(10.5f, 17), new PointF(17.5f, 13) });
                }
                else if (tur == 1)
                {
                    using (var yol = Yuvarlak(new Rectangle(1, 1, s - 2, s - 2), 7))
                    using (var fr = new System.Drawing.Drawing2D.LinearGradientBrush(new Point(0, s), new Point(s, 0), Color.FromArgb(254, 218, 117), Color.FromArgb(150, 47, 191)))
                    {
                        fr.InterpolationColors = new System.Drawing.Drawing2D.ColorBlend
                        {
                            Colors = new[] { Color.FromArgb(254, 218, 117), Color.FromArgb(250, 126, 30), Color.FromArgb(214, 41, 118), Color.FromArgb(150, 47, 191) },
                            Positions = new[] { 0f, 0.3f, 0.6f, 1f }
                        };
                        g.FillPath(fr, yol);
                    }
                    using (var pen = new Pen(Color.White, 2f))
                    {
                        using (var yol = Yuvarlak(new Rectangle(6, 6, 14, 14), 4)) g.DrawPath(pen, yol);
                        g.DrawEllipse(pen, 9.5f, 9.5f, 7, 7);
                    }
                    g.FillEllipse(Brushes.White, 16.5f, 7.5f, 2.2f, 2.2f);
                }
                else
                {
                    g.FillEllipse(new SolidBrush(Color.FromArgb(24, 119, 242)), 1, 1, s - 2, s - 2);
                    using (var f = new Font("Arial", 15f, FontStyle.Bold, GraphicsUnit.Pixel))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString("f", f, Brushes.White, new RectangleF(1, 3, s, s), sf);
                    }
                }
            }
            return b;
        }

        static System.Drawing.Drawing2D.GraphicsPath Yuvarlak(Rectangle r, int y)
        {
            var p = new System.Drawing.Drawing2D.GraphicsPath();
            int d = y * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        void SosyalEkle(Panel header, int x0)
        {
            var ipucu = new ToolTip();
            var liste = new[]
            {
                new { Tur = 0, Adres = YouTubeAdres, Yazi = Dil.T("YouTube'da abone ol", "Subscribe on YouTube", "Auf YouTube abonnieren") },
                new { Tur = 1, Adres = InstagramAdres, Yazi = Dil.T("Instagram'da takip et", "Follow on Instagram", "Auf Instagram folgen") },
                new { Tur = 2, Adres = FacebookAdres, Yazi = Dil.T("Facebook'ta takip et", "Follow on Facebook", "Auf Facebook folgen") },
            };
            int x = x0;
            foreach (var s in liste)
            {
                var pb = new PictureBox { Image = Simge(s.Tur), Location = new Point(x, 44), Size = new Size(26, 26), Cursor = Cursors.Hand, BackColor = Koyu };
                string adres = s.Adres;
                pb.Click += (o, e) => Ac(adres);
                ipucu.SetToolTip(pb, s.Yazi);
                header.Controls.Add(pb);
                x += 34;
            }
            var lnkMail = new LinkLabel { Text = Dil.T("İletişim", "Contact", "Kontakt"), AutoSize = true, Location = new Point(x0, 88), BackColor = Koyu, LinkColor = AcikMavi, ActiveLinkColor = Color.White, LinkBehavior = LinkBehavior.HoverUnderline, Font = new Font("Segoe UI", 9f) };
            lnkMail.LinkClicked += (o, e) => MailAc();
            ipucu.SetToolTip(lnkMail, MailAdres);
            header.Controls.Add(lnkMail);
            var lnkGit = new LinkLabel { Text = "GitHub", AutoSize = true, Location = new Point(x0 + 54, 88), BackColor = Koyu, LinkColor = AcikMavi, ActiveLinkColor = Color.White, LinkBehavior = LinkBehavior.HoverUnderline, Font = new Font("Segoe UI", 9f) };
            lnkGit.LinkClicked += (o, e) => Ac(GitHubAdres);
            ipucu.SetToolTip(lnkGit, Dil.T("Yeni sürümler", "New versions", "Neue Versionen"));
            header.Controls.Add(lnkGit);
            lnkGit.Left = lnkMail.Right + 4;
            // Diğer programlarla aynı yer: İletişim'in solunda
            var lnkGuncelle = new LinkLabel { Text = S("act.update"), AutoSize = true, Location = new Point(x0, 88), BackColor = Koyu, LinkColor = AcikMavi, ActiveLinkColor = Color.White, LinkBehavior = LinkBehavior.HoverUnderline, Font = new Font("Segoe UI", 9f) };
            lnkGuncelle.LinkClicked += (o, e) => Guncelleme.Denetle(this, lnkGuncelle, () => pingCalisiyor, Baslik, Dil.T("Güncellemeden önce ping'i durdurun.", "Stop the ping before updating.", "Vor dem Aktualisieren bitte den Ping stoppen."));
            header.Controls.Add(lnkGuncelle);
            lnkGuncelle.Left = x0 - lnkGuncelle.PreferredWidth - 14;
        }

        void MailAc()
        {
            string surum = Assembly.GetExecutingAssembly().GetName().Version.ToString(3);
            string konu = Dil.T("Technoscope BE Tools – Soru / Öneri", "Technoscope BE Tools – Question / Feedback", "Technoscope BE Tools – Frage / Feedback");
            string govde = Dil.T("Merhaba,\n\n\n\n", "Hello,\n\n\n\n", "Hallo,\n\n\n\n") +
                           "---\n" + Dil.T("Program sürümü: ", "Program version: ", "Programmversion: ") + surum +
                           "\nWindows: " + Environment.OSVersion.Version;
            try { Clipboard.SetText(MailAdres); } catch { }
            Ac("mailto:" + MailAdres + "?subject=" + Uri.EscapeDataString(konu) + "&body=" + Uri.EscapeDataString(govde.Replace("\n", "\r\n")));
            lblAltDurum.Text = Dil.T("Mail adresi kopyalandı: ", "Email address copied: ", "E-Mail-Adresse kopiert: ") + MailAdres;
        }
    }
}
