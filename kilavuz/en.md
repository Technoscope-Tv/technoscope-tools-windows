# Technoscope Tools · User manual {#baslangic}

Windows 10 and 11 · by Kamil Özgen · Technoscope

Field tools for broadcast and IP network engineers. It does the same calculations as the iPhone app **Technoscope Tools**. The calculators work offline; the network tools use the network the computer is connected to.

- The tools are in the list on the left. The program opens with the tool you used last.
- The **?** button in the header or **F1** opens this manual at the section of the current tool.
- Select a value in a result box with the mouse and press **Ctrl+C** to copy it.
- Your inputs are remembered; after closing and reopening the program you continue where you left off.

## Installation {#kurulum}

1. Download the latest `Technoscope_Tools_vX.Y.zip` from the **Releases** page on GitHub or from technoscopetv.com.
2. Unzip it into a folder and double-click the exe. No installation or administrator rights needed.
3. The program is not code-signed, so Windows may warn about an unknown publisher: **More info → Run anyway**.

> Settings and your inputs are stored in `%AppData%\Technoscope\TechnoscopeTools.txt`.

## Subnet / IP {#subnet}

Calculates network details from an IP address and a subnet.

1. Type the **IP address** (e.g. `192.168.10.25`).
2. Choose the prefix in the **Subnet** list. Each entry shows its mask and host count: `/24 · 255.255.255.0 · 254 hosts`.
3. Shortcut: typing `10.0.0.5/16` or `10.0.0.5 255.255.0.0` in the IP field selects the prefix automatically.

**Results:** network address, mask, wildcard (for ACLs), broadcast, first and last host, usable hosts and address type (private, public, link-local, CGNAT, multicast).

- **/31** is for point-to-point links; both addresses are usable. **/32** is a single device.
- For **multicast addresses** (224.0.0.0–239.255.255.255) the **Ethernet MAC equivalent** is shown too (`01:00:5E:…`). Only the last 23 bits of the IP go into the MAC, so `239.1.1.1` and `239.129.1.1` share the same MAC; keep such overlaps in mind with IGMP snooping.
- 239.x.x.x is admin-scoped, 232.x.x.x is the SSM range.

Common prefixes:

| Prefix | Mask | Hosts |
|---|---|---|
| /16 | 255.255.0.0 | 65,534 |
| /22 | 255.255.252.0 | 1,022 |
| /23 | 255.255.254.0 | 510 |
| /24 | 255.255.255.0 | 254 |
| /25 | 255.255.255.128 | 126 |
| /26 | 255.255.255.192 | 62 |
| /27 | 255.255.255.224 | 30 |
| /28 | 255.255.255.240 | 14 |
| /30 | 255.255.255.252 | 2 |

## ST 2110-20 Video {#video}

Calculates the bandwidth of an uncompressed ST 2110-20 video stream.

1. Choose **resolution**, **frame rate** and **sampling** (e.g. 1920×1080, 50p, 4:2:2 10-bit).
2. Results are given at four layers: active video (payload), IP layer, Ethernet (L2) and on the wire (including preamble and IFG).
3. **Packets/frame** and **packets/s** indicate switch and NIC load.
4. **Streams per link** shows how many streams fit on a 10/25/100 GbE link at wire rate.

- ST 2110-20 carries **active video only**; SDI blanking is not transported.
- Interlaced formats (50i, 59.94i) need the same bandwidth as the progressive format at half the frame rate.
- About 1200 bytes payload per packet with IP/UDP/RTP/RFC 4175 headers are assumed. Real values can differ by a few percent depending on the device's packing.

Example: 1080p50 4:2:2 10-bit → active video 2.074 Gb/s, on the wire ≈ 2.22 Gb/s; 4 streams fit on 10 GbE.

## ST 2110-30 / AES67 Audio {#audio}

Calculates packet size and bandwidth of an audio stream.

1. Choose **channels**, **sample rate**, **bit depth** and **packet time**.
2. Results: samples per packet, payload size, packets/s and bandwidth at four layers.

- **AES67 default:** 48 kHz, 24 bit, 1 ms (48 samples/packet).
- Common ST 2110-30 packet times are 1 ms and 125 µs. Shorter packet times lower latency but increase the packet count.
- **MTU warning** when the payload does not fit into a 1500-byte packet. Example: 64 channels at 24 bit and 1 ms do not fit; reduce the channels or the packet time.
- Dante flows are calculated similarly; Dante unicast flows carry at most 4 channels.

## Timecode {#timecode}

Adds, subtracts and converts timecode.

1. Choose the **frame rate**: 23.976, 24, 25, 29.97 DF/NDF, 30, 50, 59.94 DF/NDF, 60.
2. Enter timecode in **A** and **B**: `01:00:00:00` or just 8 digits `01000000`.
3. Choose **+** or **−**. The result is shown as timecode, frame count and real time.
4. In **Frames to timecode** you can convert a frame count to timecode.

- **Drop-frame (DF):** at 29.97 and 59.94, 2 (at 59.94: 4) frame numbers are skipped at the start of every minute except every tenth, to stay in line with real time. DF uses `;` as the last separator. A skipped frame number (e.g. `00:01:00;00`) is invalid.
- **Real time** is the frame count divided by the actual frame rate. At 23.976 and 29.97 NDF the timecode duration is slightly longer than real time.
- Results beyond 24 hours or below zero wrap within the day (e.g. `00:00:00:00 − 1 frame = 23:59:59:24`).

## Reference Phase (Genlock) {#refphase}

Converts a time offset (ms or µs) into the **lines + µs** and **lines + pixels** values set at a device's reference (genlock) input. Used in OB vans and studios to stagger the timing of sources, mixer and outputs.

### How it works {#refphase-mantik}

One line of the reference signal takes a fixed time. The delay is divided by this line duration: the whole part gives the **lines**, the rest gives **µs** or **pixels**.

- In Black Burst 625/50 one line is **64 µs**. 1 ms = 1000 / 64 = 15.625 lines → **15 lines + 40 µs**.
- Pixels are based on the total samples per line (pixel clock). A BB 625 line has 864 samples; 40 µs = 540 pixels.

### Usage {#refphase-kullanim}

1. Choose **Reference / format**: the signal at the device's reference input or the format the device timing refers to (BB 625/50, BB 525/59.94, 720p, 1080i, 1080p, 2160p).
2. Enter the **delay** and choose the unit (**ms** or **µs**). A negative value means advanced (early) timing. A comma works too: `-0,5`.
3. Read the results:
   - **Lines + µs:** e.g. `−15 L / −40.000 µs`
   - **Lines + pixels:** e.g. `−15 L / −540 P`
   - **Alternative notation:** one more line, compensated by pixels of the opposite sign: `−16 L / +324 P`. Both are the same time; use whichever your device expects. Some devices want negative lines with positive pixels.
   - **Positive equivalent:** for devices that accept only positive values, the delay within one frame. A 625/50 frame is 40 ms; −1 ms = +39 ms = `+609 L / +324 P`.

### Examples {#refphase-ornek}

| Format | Delay | Lines + µs | Lines + pixels | Alternative |
|---|---|---|---|---|
| BB 625/50 | −1 ms | −15 L / −40 µs | −15 L / −540 P | −16 L / +324 P |
| BB 625/50 | −0.5 ms | −7 L / −52 µs | −7 L / −702 P | −8 L / +162 P |
| BB 625/50 | +1 ms | +15 L / +40 µs | +15 L / +540 P | +16 L / −324 P |
| 1080i50 | −1 ms | −28 L / −4.444 µs | −28 L / −330 P | −29 L / +2310 P |
| 1080p50 | −1 ms | −56 L / −4.444 µs | −56 L / −660 P | −57 L / +1980 P |

### Pixel offset (device) {#refphase-ofset}

Some devices show the same time a few pixels differently (e.g. for −1 ms in 1080i50 the calculation gives −330 P while the device shows −335 P). The difference is below 0.1 µs and comes from the device's internal offset. Use **Pixel offset** to match it; the offset is applied to pixel results and to the reverse calculation.

### My levels {#refphase-seviye}

Save your own timing levels (e.g. Sources −1 ms, Mixer −0.5 ms, Output 0 ms). Enter the delay, type a level name and click **Add with current delay**. Double-click a saved level to set the delay to it; to delete, select it and click **Delete**.

### Reverse calculation {#refphase-ters}

In **Lines / pixels to time**, enter the lines and pixels shown on a device to get the time in ms and µs. Useful when moving a setting to a device with another format: convert to time first, then change the format and read the new lines/pixels.

### Format info {#refphase-format}

| Format | Line duration | Pixels/line |
|---|---|---|
| BB 625/50 | 64.000 µs | 864 |
| BB 525/59.94 | 63.556 µs | 858 |
| 720p50 | 26.667 µs | 1980 |
| 720p59.94 | 22.244 µs | 1650 |
| 1080i50 | 35.556 µs | 2640 |
| 1080i59.94 | 29.659 µs | 2200 |
| 1080p50 | 17.778 µs | 2640 |
| 1080p59.94 | 14.830 µs | 2200 |
| 2160p50 | 8.889 µs | 5280 |
| 2160p59.94 | 7.415 µs | 4400 |

> Which sign means "early" and which "late" can differ between devices. The app keeps the sign you enter; apply it according to the device's manual.

## NTP Check {#ntp}

Queries an NTP server and compares it with this computer's clock.

1. Enter an address in **Server** (e.g. `pool.ntp.org`, `192.168.1.10`) and click **Query**.
2. Results: offset, round-trip delay, stratum, reference, server time, leap indicator, root delay and dispersion.

- **Positive offset:** the server clock is ahead of this computer. If this computer's clock is wrong, every server shows the same offset.
- Coloured status line: green < 10 ms, orange 10–100 ms, red > 100 ms.
- **Stratum 16 / leap 3:** the server is not synchronised. **Stratum 0:** the server refused the request (Kiss-o'-Death, code in the reference field).
- To test Technoscope NTP Server, enter the IP address of the computer it runs on.

## DNS Lookup {#dns}

Looks up a name or IP in DNS.

1. Enter an IP in **DNS server** (e.g. the address of Technoscope DNS Server). If empty, the Windows resolver is used; then only A, AAAA and PTR can be queried.
2. Enter a **name or IP**, choose the **record type** and click **Query**.

- If you choose **PTR** and enter an IPv4 address, the reverse name (`…in-addr.arpa`) is built automatically.
- Results: response code (NOERROR, NXDOMAIN, SERVFAIL, REFUSED…), response time, authoritative answer (AA) and the records with TTL.
- **SRV** records can be used to check NMOS registry discovery (`_nmos-register._tcp`).

## Ping {#ping}

Sends ICMP echo requests to a device.

1. Enter the **target** IP or name, choose the **count** and click **Start**. **Stop** ends it early.
2. Each reply is shown line by line; at the end you get sent, received, loss and min / avg / max time.

- IPv4 and IPv6 targets are supported; no administrator rights needed. Each line shows the response time and TTL.
- Some devices and firewalls do not answer ping; no reply does not mean the device is off. Try the Port Test as well.

## Port Test {#port}

Tests whether a TCP port on a device is open.

1. Enter the **target** and **port**, or pick one from **common ports** (HTTP, HTTPS, SSH, RTSP, RTMP, NDI, vMix, Companion, Ember+, PJLink…).
2. Tap **Test**.

- **Open:** a connection was made; the connect time is shown.
- **Closed:** the device refused; it is on, but no service listens on that port.
- **No answer:** the device is off, unreachable, or a firewall silently drops the port.
- Only TCP can be tested; UDP ports (e.g. PTP, NTP) cannot be tested this way.

## My Folders {#klasor}

Open the folders you use often from the taskbar.

1. Open **My Folders** in the left menu.
2. Pick a folder with **Browse…**, type the path and press **Add**, or drag a folder onto the list.
3. **Right-click** the program icon on the taskbar and choose the folder.

- To use it while the program is closed, right-click the icon and choose **Pin to taskbar**.
- **▲ / ▼** change the order, **Remove** takes a folder off the list (the folder itself is not touched).
- Network folders work too (\\\\server\\share).
- The exe name changes with an update, so unpin and pin the icon again afterwards.

## Language and theme {#ayarlar}

- **Language:** Türkçe, English or Deutsch from the list in the header.
- **Theme:** the ☾ / ☀ button in the header switches between dark and light. On first start the Windows theme is used.

## Updates {#guncelleme}

When it starts, the program checks once on the internet whether a new version exists. Without internet it shows nothing.

- If there is a new version, a yellow link replaces "by Kamil Özgen · Technoscope" in the header: **New version vX.Y available · Update**.
- Click it and the program asks first. If you click **Yes**, it downloads the new version into the same folder, starts it and deletes the old exe.
- The program never installs anything by itself. Nothing changes until you click.
- If a ping is running, stop it first.
- Your settings are kept.
- If the program is in a folder it cannot write to, the release page opens in your browser; download the new zip there.
- If a desktop shortcut points to the old exe, create it again for the new exe (the file name contains the version).

## Contact {#iletisim}

Questions and ideas: the **Contact** link in the program or info@technoscopetv.com. New versions: [github.com/Technoscope-Tv/technoscope-tools-windows](https://github.com/Technoscope-Tv/technoscope-tools-windows). Videos: [YouTube @Technoscope_Tv](https://www.youtube.com/@Technoscope_Tv).
