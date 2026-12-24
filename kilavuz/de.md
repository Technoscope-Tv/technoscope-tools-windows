# Technoscope Tools · Handbuch {#baslangic}

Windows 10 und 11 · by Kamil Özgen · Technoscope

Feldwerkzeuge für Broadcast- und IP-Netzwerk-Ingenieure. Rechnet genauso wie die iPhone-App **Technoscope Tools**. Die Rechner funktionieren offline; die Netzwerk-Tools nutzen das Netz, mit dem der Computer verbunden ist.

- Die Tools stehen in der Liste links. Das Programm startet mit dem zuletzt benutzten Tool.
- Die Taste **?** im Kopfbereich oder **F1** öffnet dieses Handbuch beim Abschnitt des aktuellen Tools.
- Wert im Ergebnisfeld mit der Maus markieren und mit **Strg+C** kopieren.
- Eingaben werden gespeichert; nach dem Neustart geht es dort weiter, wo Sie aufgehört haben.

## Installation {#kurulum}

1. Die neueste `Technoscope_Tools_vX.Y.zip` von der Seite **Releases** auf GitHub oder von technoscopetv.com herunterladen.
2. In einen Ordner entpacken und die exe doppelklicken. Keine Installation und keine Administratorrechte nötig.
3. Das Programm ist nicht signiert, daher kann Windows vor einem unbekannten Herausgeber warnen: **Weitere Informationen → Trotzdem ausführen**.

> Einstellungen und Eingaben liegen in `%AppData%\Technoscope\TechnoscopeTools.txt`.

## Subnetz / IP {#subnet}

Berechnet Netzdaten aus einer IP-Adresse und einem Subnetz.

1. **IP-Adresse** eingeben (z. B. `192.168.10.25`).
2. Präfix in der Liste **Subnetz** wählen. Jeder Eintrag zeigt Maske und Hostanzahl: `/24 · 255.255.255.0 · 254 Hosts`.
3. Abkürzung: `10.0.0.5/16` oder `10.0.0.5 255.255.0.0` im IP-Feld wählt das Präfix automatisch.

**Ergebnisse:** Netzadresse, Maske, Wildcard (für ACLs), Broadcast, erster und letzter Host, nutzbare Hosts und Adresstyp (privat, öffentlich, Link-local, CGNAT, Multicast).

- **/31** ist für Punkt-zu-Punkt-Verbindungen; beide Adressen sind nutzbar. **/32** ist ein einzelnes Gerät.
- Bei **Multicast-Adressen** (224.0.0.0–239.255.255.255) wird auch die **Ethernet-MAC** angezeigt (`01:00:5E:…`). Nur die letzten 23 Bit der IP gehen in die MAC, daher teilen sich `239.1.1.1` und `239.129.1.1` dieselbe MAC; bei IGMP-Snooping solche Überschneidungen beachten.
- 239.x.x.x ist administrativ begrenzt, 232.x.x.x der SSM-Bereich.

Häufige Präfixe:

| Präfix | Maske | Hosts |
|---|---|---|
| /16 | 255.255.0.0 | 65.534 |
| /22 | 255.255.252.0 | 1.022 |
| /23 | 255.255.254.0 | 510 |
| /24 | 255.255.255.0 | 254 |
| /25 | 255.255.255.128 | 126 |
| /26 | 255.255.255.192 | 62 |
| /27 | 255.255.255.224 | 30 |
| /28 | 255.255.255.240 | 14 |
| /30 | 255.255.255.252 | 2 |

## ST 2110-20 Video {#video}

Berechnet die Bandbreite eines unkomprimierten ST-2110-20-Videostreams.

1. **Auflösung**, **Bildrate** und **Abtastung** wählen (z. B. 1920×1080, 50p, 4:2:2 10 Bit).
2. Ergebnisse in vier Ebenen: aktives Video (Nutzlast), IP-Ebene, Ethernet (L2) und auf der Leitung (inkl. Präambel und IFG).
3. **Pakete/Bild** und **Pakete/s** zeigen die Last für Switch und Netzwerkkarte.
4. **Streams pro Link** zeigt, wie viele Streams auf einen 10/25/100-GbE-Link passen.

- ST 2110-20 überträgt **nur aktives Video**; SDI-Austastung wird nicht übertragen.
- Interlaced-Formate (50i, 59,94i) brauchen dieselbe Bandbreite wie das Progressiv-Format mit halber Bildrate.
- Angenommen werden ca. 1200 Byte Nutzlast pro Paket mit IP/UDP/RTP/RFC-4175-Headern. Reale Werte können je nach Paketierung des Geräts um einige Prozent abweichen.

Beispiel: 1080p50 4:2:2 10 Bit → aktives Video 2,074 Gb/s, auf der Leitung ≈ 2,22 Gb/s; 4 Streams passen auf 10 GbE.

## ST 2110-30 / AES67 Audio {#audio}

Berechnet Paketgröße und Bandbreite eines Audiostreams.

1. **Kanäle**, **Abtastrate**, **Bittiefe** und **Paketzeit** wählen.
2. Ergebnisse: Samples pro Paket, Nutzlastgröße, Pakete/s und Bandbreite in vier Ebenen.

- **AES67-Standard:** 48 kHz, 24 Bit, 1 ms (48 Samples/Paket).
- Übliche ST-2110-30-Paketzeiten sind 1 ms und 125 µs. Kürzere Paketzeiten senken die Latenz, erhöhen aber die Paketanzahl.
- **MTU-Warnung**, wenn die Nutzlast nicht in ein 1500-Byte-Paket passt. Beispiel: 64 Kanäle mit 24 Bit und 1 ms passen nicht; Kanäle oder Paketzeit reduzieren.
- Dante-Flows werden ähnlich berechnet; Dante-Unicast-Flows übertragen höchstens 4 Kanäle.

## Timecode {#timecode}

Addiert, subtrahiert und rechnet Timecode um.

1. **Bildrate** wählen: 23,976, 24, 25, 29,97 DF/NDF, 30, 50, 59,94 DF/NDF, 60.
2. Timecode in **A** und **B** eingeben: `01:00:00:00` oder nur 8 Ziffern `01000000`.
3. **+** oder **−** wählen. Das Ergebnis erscheint als Timecode, Bildanzahl und Echtzeit.
4. Unter **Bilder zu Timecode** lässt sich eine Bildanzahl in Timecode umrechnen.

- **Drop-Frame (DF):** Bei 29,97 und 59,94 werden zu Beginn jeder Minute außer jeder zehnten 2 (bei 59,94: 4) Bildnummern übersprungen, damit der Timecode zur Echtzeit passt. DF nutzt `;` als letztes Trennzeichen. Eine übersprungene Bildnummer (z. B. `00:01:00;00`) ist ungültig.
- **Echtzeit** ist die Bildanzahl geteilt durch die tatsächliche Bildrate. Bei 23,976 und 29,97 NDF ist die Timecode-Dauer etwas länger als die Echtzeit.
- Ergebnisse über 24 Stunden oder unter null laufen innerhalb des Tages um (z. B. `00:00:00:00 − 1 Bild = 23:59:59:24`).

## Referenzphase (Genlock) {#refphase}

Rechnet einen Zeitversatz (ms oder µs) in die Werte **Zeilen + µs** und **Zeilen + Pixel** um, die am Referenzeingang (Genlock) eines Geräts eingestellt werden. Verwendet in Ü-Wagen und Studios, um das Timing von Quellen, Mischer und Ausgängen zu staffeln.

### Funktionsweise {#refphase-mantik}

Eine Zeile des Referenzsignals dauert eine feste Zeit. Die Verzögerung wird durch diese Zeilendauer geteilt: der ganze Teil ergibt die **Zeilen**, der Rest **µs** oder **Pixel**.

- Bei Black Burst 625/50 dauert eine Zeile **64 µs**. 1 ms = 1000 / 64 = 15,625 Zeilen → **15 Zeilen + 40 µs**.
- Pixel beziehen sich auf die Gesamtzahl der Samples pro Zeile (Pixeltakt). Eine BB-625-Zeile hat 864 Samples; 40 µs = 540 Pixel.

### Bedienung {#refphase-kullanim}

1. **Referenz / Format** wählen: das Signal am Referenzeingang des Geräts oder das Format, auf das sich das Geräte-Timing bezieht (BB 625/50, BB 525/59,94, 720p, 1080i, 1080p, 2160p).
2. **Verzögerung** eingeben und Einheit wählen (**ms** oder **µs**). Ein negativer Wert bedeutet vorgezogenes (frühes) Timing. Komma funktioniert auch: `-0,5`.
3. Ergebnisse ablesen:
   - **Zeilen + µs:** z. B. `−15 L / −40.000 µs`
   - **Zeilen + Pixel:** z. B. `−15 L / −540 P`
   - **Alternative Schreibweise:** eine Zeile weiter, ausgeglichen durch Pixel mit umgekehrtem Vorzeichen: `−16 L / +324 P`. Beides ist dieselbe Zeit; nehmen Sie, was Ihr Gerät erwartet. Manche Geräte wollen negative Zeilen mit positiven Pixeln.
   - **Positives Äquivalent:** für Geräte, die nur positive Werte annehmen, die Verzögerung innerhalb eines Bildes. Ein 625/50-Bild dauert 40 ms; −1 ms = +39 ms = `+609 L / +324 P`.

### Beispiele {#refphase-ornek}

| Format | Verzögerung | Zeilen + µs | Zeilen + Pixel | Alternative |
|---|---|---|---|---|
| BB 625/50 | −1 ms | −15 L / −40 µs | −15 L / −540 P | −16 L / +324 P |
| BB 625/50 | −0,5 ms | −7 L / −52 µs | −7 L / −702 P | −8 L / +162 P |
| BB 625/50 | +1 ms | +15 L / +40 µs | +15 L / +540 P | +16 L / −324 P |
| 1080i50 | −1 ms | −28 L / −4,444 µs | −28 L / −330 P | −29 L / +2310 P |
| 1080p50 | −1 ms | −56 L / −4,444 µs | −56 L / −660 P | −57 L / +1980 P |

### Pixel-Offset (Gerät) {#refphase-ofset}

Manche Geräte zeigen dieselbe Zeit einige Pixel anders an (z. B. für −1 ms bei 1080i50 rechnet die App −330 P, das Gerät zeigt −335 P). Der Unterschied liegt unter 0,1 µs und stammt aus dem internen Offset des Geräts. Mit **Pixel-Offset** gleichen Sie ihn an; der Offset gilt für Pixelergebnisse und die Rückrechnung.

### Meine Ebenen {#refphase-seviye}

Eigene Timing-Stufen speichern (z. B. Quellen −1 ms, Mischer −0,5 ms, Ausgang 0 ms). Verzögerung eingeben, Ebenenname eintippen und **Mit aktueller Verzögerung hinzufügen** klicken. Doppelklick auf eine gespeicherte Ebene übernimmt ihre Verzögerung; zum Löschen markieren und **Löschen** klicken.

### Rückrechnung {#refphase-ters}

Unter **Zeilen / Pixel zu Zeit** die am Gerät angezeigten Zeilen und Pixel eingeben, um die Zeit in ms und µs zu erhalten. Praktisch, um eine Einstellung auf ein Gerät mit anderem Format zu übertragen: zuerst in Zeit umrechnen, dann Format wechseln und neue Zeilen/Pixel ablesen.

### Formatinfo {#refphase-format}

| Format | Zeilendauer | Pixel/Zeile |
|---|---|---|
| BB 625/50 | 64,000 µs | 864 |
| BB 525/59,94 | 63,556 µs | 858 |
| 720p50 | 26,667 µs | 1980 |
| 720p59,94 | 22,244 µs | 1650 |
| 1080i50 | 35,556 µs | 2640 |
| 1080i59,94 | 29,659 µs | 2200 |
| 1080p50 | 17,778 µs | 2640 |
| 1080p59,94 | 14,830 µs | 2200 |
| 2160p50 | 8,889 µs | 5280 |
| 2160p59,94 | 7,415 µs | 4400 |

> Welches Vorzeichen „früh“ und welches „spät“ bedeutet, kann je nach Gerät verschieden sein. Die App behält Ihr Vorzeichen bei; gemäß Gerätehandbuch anwenden.

## NTP-Prüfung {#ntp}

Fragt einen NTP-Server ab und vergleicht ihn mit der Uhr dieses Computers.

1. Adresse unter **Server** eingeben (z. B. `pool.ntp.org`, `192.168.1.10`) und **Abfragen** klicken.
2. Ergebnisse: Abweichung, Umlaufverzögerung, Stratum, Referenz, Serverzeit, Schaltsekunde, Root-Verzögerung und -Dispersion.

- **Positive Abweichung:** Die Serveruhr geht diesem Computer voraus. Geht die Uhr dieses Computers falsch, zeigen alle Server dieselbe Abweichung.
- Farbige Statuszeile: grün < 10 ms, orange 10–100 ms, rot > 100 ms.
- **Stratum 16 / Leap 3:** Server nicht synchronisiert. **Stratum 0:** Server hat abgelehnt (Kiss-o'-Death, Code im Referenzfeld).
- Zum Testen des Technoscope NTP Servers die IP-Adresse des Computers eingeben, auf dem er läuft.

## DNS-Abfrage {#dns}

Fragt einen Namen oder eine IP im DNS ab.

1. Unter **DNS-Server** eine IP eingeben (z. B. die Adresse des Technoscope DNS Servers). Bleibt das Feld leer, wird der Windows-Resolver genutzt; dann sind nur A, AAAA und PTR möglich.
2. **Name oder IP** eingeben, **Eintragstyp** wählen und **Abfragen** klicken.

- Bei **PTR** mit einer IPv4-Adresse wird der Reverse-Name (`…in-addr.arpa`) automatisch gebildet.
- Ergebnisse: Antwortcode (NOERROR, NXDOMAIN, SERVFAIL, REFUSED…), Antwortzeit, autoritative Antwort (AA) und die Einträge mit TTL.
- Mit **SRV**-Einträgen lässt sich die NMOS-Registry-Erkennung (`_nmos-register._tcp`) prüfen.

## Ping {#ping}

Sendet ICMP-Echo-Anfragen an ein Gerät.

1. **Ziel**-IP oder Name eingeben, **Anzahl** wählen und **Starten** klicken. **Stopp** bricht ab.
2. Jede Antwort erscheint zeilenweise; am Ende gesendet, empfangen, Verlust und min / Ø / max.

- IPv4- und IPv6-Ziele werden unterstützt; keine Administratorrechte nötig. Jede Zeile zeigt Antwortzeit und TTL.
- Manche Geräte und Firewalls antworten nicht auf Ping; keine Antwort heißt nicht, dass das Gerät aus ist. Zusätzlich den Port-Test versuchen.

## Port-Test {#port}

Prüft, ob ein TCP-Port eines Geräts offen ist.

1. **Ziel** und **Port** eingeben oder aus **Häufige Ports** wählen (HTTP, HTTPS, SSH, RTSP, RTMP, NDI, vMix, Companion, Ember+, PJLink…).
2. **Testen** klicken.

- **Offen:** Verbindung hergestellt; die Verbindungszeit wird angezeigt.
- **Geschlossen:** Das Gerät hat abgelehnt; es ist an, aber auf dem Port läuft kein Dienst.
- **Keine Antwort:** Gerät aus, nicht erreichbar oder eine Firewall verwirft den Port stillschweigend.
- Nur TCP lässt sich testen; UDP-Ports (z. B. PTP, NTP) nicht.

## Meine Ordner {#klasor}

Häufig benutzte Ordner direkt aus der Taskleiste öffnen.

1. Links **Meine Ordner** öffnen.
2. Mit **Durchsuchen…** einen Ordner wählen, den Pfad eingeben und **Hinzufügen** drücken, oder einen Ordner auf die Liste ziehen.
3. Das Programmsymbol in der Taskleiste mit der **rechten Maustaste** anklicken und den Ordner wählen.

- Für die Nutzung bei geschlossenem Programm: Rechtsklick auf das Symbol, **An Taskleiste anheften**.
- **▲ / ▼** ändern die Reihenfolge, **Entfernen** nimmt den Ordner aus der Liste (der Ordner selbst bleibt).
- Netzwerkordner gehen auch (\\\\server\\freigabe).
- Nach einem Update heißt die exe anders: das Symbol lösen und neu anheften.

## Sprache und Design {#ayarlar}

- **Sprache:** Türkçe, English oder Deutsch in der Liste im Kopfbereich.
- **Design:** die Taste ☾ / ☀ im Kopfbereich wechselt zwischen dunkel und hell. Beim ersten Start wird das Windows-Design übernommen.

## Aktualisierung {#guncelleme}

Beim Start prüft das Programm einmal im Internet, ob es eine neue Version gibt. Ohne Internet wird nichts angezeigt.

- Gibt es eine neue Version, erscheint im Kopfbereich statt "by Kamil Özgen · Technoscope" ein gelber Link: **Neue Version vX.Y verfügbar · Aktualisieren**.
- Nach einem Klick fragt das Programm nach. Mit **Ja** lädt es die neue Version in denselben Ordner, startet sie und löscht die alte exe.
- Das Programm installiert nie etwas von selbst. Ohne Klick ändert sich nichts.
- Läuft ein Ping, ihn zuerst stoppen.
- Ihre Einstellungen bleiben erhalten.
- Liegt das Programm in einem Ordner ohne Schreibrecht, öffnet sich die Release-Seite im Browser; dort die neue Zip-Datei laden.
- Zeigt eine Desktop-Verknüpfung auf die alte exe, die Verknüpfung für die neue exe neu anlegen (der Dateiname enthält die Version).

## Kontakt {#iletisim}

Fragen und Vorschläge: der Link **Kontakt** im Programm oder info@technoscopetv.com. Neue Versionen: [github.com/Technoscope-Tv/technoscope-tools-windows](https://github.com/Technoscope-Tv/technoscope-tools-windows). Videos: [YouTube @Technoscope_Tv](https://www.youtube.com/@Technoscope_Tv).
