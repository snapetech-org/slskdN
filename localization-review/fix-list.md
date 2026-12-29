# Localization fix list

Audit of 2026-12-28. This was the list of what to fix.

## Status, 2026-12-29

Machine fixes by `gpt-6-luna` were applied: 71 translations changed. 37 listed items were judged correct as they stand (mostly names and loanwords) and left alone; 2 are still unresolved. Variables and alphabets were checked by script; no native speaker has reviewed the wording. The findings below are the original audit.

## How this was checked

- **Scripted checks, every string:** 189,354 translations across 33 locales.
- **Model review, sample only:** `gpt-6-luna` read 1,320 translations (0.7% of the total). Strings outside the sample have not been reviewed for meaning.
- Findings are machine judgements. Confirm each before changing it.
- `fix-list.json` beside this file lists every item.

## Summary

| Check | Translations | Distinct strings |
| --- | ---: | ---: |
| Placeholders differ | 2 | 2 |
| Left in English or wrong script | 51 | 4 |
| Model review: high | 24 | |
| Model review: medium | 32 | |
| Model review: low | 1 | |

## Model review findings

| Severity | Locale | Key | English | Now | Problem | Suggested |
| --- | --- | --- | --- | --- | --- | --- |
| high | ar | `Download cancelled retention minutes` | `Download cancelled retention minutes` | `قم بتنزيل دقائق الاحتفاظ الملغاة` | This says to download cancelled minutes; the setting is the retention period for cancelled downloads. | `مدة الاحتفاظ بالتنزيلات الملغاة (بالدقائق)` |
| high | de | `Target Peers:` | `Target Peers:` | `Zielkollegen:` | “Kollegen” means colleagues, not peers in a network. | `Ziel-Peers:` |
| high | es | `Run up to three enabled Wishlist searches now through the ba…` | `Run up to three enabled Wishlist searches now through the backend. This starts search jobs…` | `Ejecute hasta tres búsquedas habilitadas en la lista de deseos ahora a través del backend.…` | It says “starts the search for jobs,” changing search jobs into job searches. | `Ejecute ahora hasta tres búsquedas habilitadas de la lista de deseos a través del backend.…` |
| high | es | `Target Peers:` | `Target Peers:` | `Compañeros objetivo:` | “Compañeros” means companions or colleagues, not network peers. | `Peers objetivo:` |
| high | fa | `Release radar route target peers` | `Release radar route target peers` | `همتاهای مقصد مسیر رادار انتشار` | “Release” is translated as a verb, making this sound like releasing target peers. | `همتاهای مقصد مسیر رادار انتشار` |
| high | fr | `Uploads Queued` | `Uploads Queued` | `Téléchargements en file d'attente` | “Téléchargements” means downloads, reversing the direction of uploads. | `Téléversements en attente` |
| high | hi | `Native MilkDrop beats per preset` | `Native MilkDrop beats per preset` | `नेटिव मिल्कड्रॉप प्रति प्रीसेट बीट करता है` | This says MilkDrop beats to a preset instead of beats per preset. | `प्रति प्रीसेट नेटिव MilkDrop बीट्स` |
| high | hi | `Release radar route target peers` | `Release radar route target peers` | `रडार मार्ग लक्ष्य साथियों को छोड़ें` | This reads as an instruction to release target peers, not a route target setting. | `रिलीज़ रडार रूट लक्ष्य पीयर` |
| high | hi | `Send an italic action (e.g. /me waves).` | `Send an italic action (e.g. /me waves).` | `एक इटैलिक क्रिया भेजें (उदा. /मी वेव्स)।` | The command `/me` is translated into Devanagari, so the client command will not work. | `एक इटैलिक क्रिया भेजें (उदा. /me हाथ हिलाता है)।` |
| high | id | `Demucs Stems` | `Demucs Stems` | `Batang Demuc` | “Batang” means stem or trunk and drops the Demucs product name. | `Stem Demucs` |
| high | id | `Sig. failures` | `Sig. failures` | `tanda tangan. kegagalan` | The abbreviation is mistranslated as “signature. failure.” | `Kegagalan tanda tangan` |
| high | ja | `Download cancelled retention minutes` | `Download cancelled retention minutes` | `キャンセルされた保存時間のダウンロード` | The phrase is malformed and omits the retention duration in minutes. | `キャンセル済みダウンロードの保持時間（分）` |
| high | ja | `Sig. failures` | `Sig. failures` | `シグ。失敗` | The abbreviation is rendered as “sig. failure,” which does not convey signature failures. | `署名エラー` |
| high | ko | `Leave Acceptance JSON (signed by owner/mod)` | `Leave Acceptance JSON (signed by owner/mod)` | `수락 수락 JSON(소유자/모드가 서명함)` | “Acceptance” is duplicated, reversing the intended “Leave Acceptance” label. | `탈퇴 승인 JSON(소유자/모더레이터 서명)` |
| high | pt-BR | `Completed import enabled` | `Completed import enabled` | `Importação concluída ativada` | This says the import itself was completed and enabled, rather than completed imports being enabled. | `Importação de transferências concluídas ativada` |
| high | pt-BR | `Needs Mapping` | `Needs Mapping` | `Mapeamento de necessidades` | This means “mapping of needs,” rather than indicating that mapping is required. | `Requer mapeamento` |
| high | pt-BR | `Probe share media attributes` | `Probe share media attributes` | `Sondar atributos de mídia de compartilhamento` | “De compartilhamento” makes this sound like a sharing attribute, not media in shared files. | `Analisar os atributos de mídia dos arquivos compartilhados` |
| high | pt-BR | `Queue fixes for {length} selected auto-fixable issues` | `Queue fixes for {length} selected auto-fixable issues` | `Correções de fila para problemas selecionados que podem ser corrigidos automaticamente em …` | The placeholder appears after “em,” changing the count into a location. | `Enfileirar correções para {length} problemas selecionados que podem ser corrigidos automat…` |
| high | vi | `Destination Port` | `Destination Port` | `Cảng đích` | “Cảng” means a seaport; this UI label refers to a network port. | `Cổng đích` |
| high | vi | `Download cancelled retention minutes` | `Download cancelled retention minutes` | `Tải xuống số phút lưu giữ đã hủy` | The translation says a cancelled download is retained for a number of minutes. | `Số phút lưu giữ tải xuống đã hủy` |
| high | zh-Hans | `Destination Port` | `Destination Port` | `目的港` | “目的港” means destination seaport; this label refers to a network port. | `目标端口` |
| high | zh-Hans | `seen in pod` | `seen in pod` | `在连载中看到` | “连载” means serialized publication; it does not mean a Pod or group. | `在 Pod 中看到` |
| high | zh-Hant | `Acceptance JSON (signed by owner/mod)` | `Acceptance JSON (signed by owner/mod)` | `驗收JSON（業主/國防部簽名）` | 「國防部」means the Ministry of Defense, not a moderator. | `驗收 JSON（由擁有者／版主簽署）` |
| high | zh-Hant | `Sort room member counts {direction} to change the order of t…` | `Sort room member counts {direction} to change the order of the list.` | `以{direction}順排列房間人數以變更清單順序。` | 「以{direction}順排列」is ungrammatical and does not convey sorting direction clearly. | `以 {direction} 排序房間人數，變更清單順序。` |
| medium | ar | `Send (Enter)` | `Send (Enter)` | `أرسل (أدخل)` | “Enter” is a keyboard key here, but this translates it as the verb “enter.” | `إرسال (Enter)` |
| medium | ar | `Transports Up` | `Transports Up` | `ينقل لأعلى` | This reads as “transports upward,” not transports that are online. | `وسائل النقل قيد التشغيل` |
| medium | az | `Message Padding` | `Message Padding` | `Mesajlara doldurucu məlumatın əlavə edilməsi` | This describes adding filler information to messages, not message spacing. | `Mesaj boşluğu` |
| medium | bg | `Message {label} — type / for commands, /help for the full li…` | `Message {label} — type / for commands, /help for the full list` | `Пиши до {label} — въведете / за команди или /help за пълния списък` | The label uses informal singular, then switches to formal plural imperative. | `Пишете до {label} — въведете / за команди или /help за пълния списък` |
| medium | cs | `Reset mesh evidence policy to private defaults` | `Reset mesh evidence policy to private defaults` | `Obnovit výchozí pravidla soukromí pro doklady v síti mesh` | “Doklady” means documents or evidence, not the policy itself. | `Obnovit zásady ochrany soukromí pro mesh důkazy na výchozí soukromé nastavení` |
| medium | da | `Chunk Progress Heatmap` | `Chunk Progress Heatmap` | `Varmekort over blokstatus` | “Blokstatus” means block status, not chunk progress. | `Varmekort over fremdrift for chunks` |
| medium | da | `Creating a content-linked pod can publish the selected conte…` | `Creating a content-linked pod can publish the selected content identifier, pod name, and v…` | `Når du opretter en lyttegruppe knyttet til indhold, kan det valgte indholds-id, podnavnet …` | “Podnavnet” changes the pod name to “the pod name” but is understandable; “lyttegruppe” misidentifies a pod. | `Når du opretter en indholdslinket pod, kan det valgte indholds-id, podnavnet og synligheds…` |
| medium | da | `Reset mesh evidence policy to private defaults` | `Reset mesh evidence policy to private defaults` | `Nulstil politikken for dokumentation i meshnetværket til de private standardindstillinger` | “Dokumentation” narrows evidence to documentation. | `Nulstil politikken for mesh-evidens til de private standardindstillinger` |
| medium | da | `total wanted` | `total wanted` | `ønsker i alt` | This means “total wishes,” omitting the idea of wanted items. | `ønskede i alt` |
| medium | de | `, {childDirectoryCount} folders` | `, {childDirectoryCount} folders` | `, {childDirectoryCount}-Ordner` | The compound reads as “folder” rather than “folders.” | `, {childDirectoryCount} Ordner` |
| medium | de | `Close diagnostic bundle` | `Close diagnostic bundle` | `Schließen Sie das Diagnosepaket` | This says to close the diagnostic package itself, not its window or panel. | `Diagnosepaket schließen` |
| medium | de | `Events Retention days` | `Events Retention days` | `Aufbewahrungstage für Veranstaltungen` | “Veranstaltungen” means events as occasions, not system events. | `Aufbewahrungstage für Ereignisse` |
| medium | de | `Loading listed radio…` | `Loading listed radio…` | `Gelistetes Radio wird geladen…` | “Gelistetes Radio” reads as radio that is listed, not listed radio stations. | `Aufgelistete Radiosender werden geladen…` |
| medium | de | `Split on common separators` | `Split on common separators` | `Auf gemeinsame Trennzeichen aufteilen` | “Gemeinsame” means shared, not common or usual. | `Anhand üblicher Trennzeichen aufteilen` |
| medium | de | `Wishlist Max Results` | `Wishlist Max Results` | `Maximale Ergebnisse auf der Wunschliste` | This says maximum results on the wishlist, rather than a result limit for wishlist searches. | `Maximale Ergebnisse für Wunschlistensuchen` |
| medium | es | `, {childDirectoryCount} folders` | `, {childDirectoryCount} folders` | `, carpetas {childDirectoryCount}` | The count and noun are in an unnatural order for Spanish. | `, {childDirectoryCount} carpetas` |
| medium | es | `Search Mix` | `Search Mix` | `Mezcla de búsqueda` | This reads as “search mixture,” losing the likely music feature label “Search Mix.” | `Search Mix` |
| medium | hu | `Close {label} room tab` | `Close {label} room tab` | `Szobalap bezárása: {label}` | “Szobalap” means a room sheet or base, not a room tab. | `A(z) {label} szobafül bezárása` |
| medium | id | `Detailed peer contribution and performance metrics require t…` | `Detailed peer contribution and performance metrics require trace data. This may not be ava…` | `Kontribusi rekan yang terperinci dan metrik kinerja memerlukan data jejak. Ini mungkin tid…` | “Unduhan gerombolan” means mob downloads, not swarm downloads. | `Kontribusi peer dan metrik kinerja yang terperinci memerlukan data pelacakan. Data ini mun…` |
| medium | ja | `Detailed peer contribution and performance metrics require t…` | `Detailed peer contribution and performance metrics require trace data. This may not be ava…` | `詳細なピアの貢献度およびパフォーマンス メトリクスにはトレース データが必要です。これは、すべての swarm ダウンロードで利用できるわけではありません。` | “Swarm” is left untranslated as a standalone term where the download context is unclear. | `詳細なピア貢献度とパフォーマンス指標にはトレースデータが必要です。すべての複数ソースダウンロードで利用できるとは限りません。` |
| medium | pt-BR | `Enable a five-second fade between queue items.` | `Enable a five-second fade between queue items.` | `Ative a transição de cinco segundos entre itens da fila.` | The translation omits the fade, which is the gradual nature of the transition. | `Ative uma transição gradual de cinco segundos entre os itens da fila.` |
| medium | pt-BR | `Failed to get membership:` | `Failed to get membership:` | `Falha ao obter adesão:` | “Adesão” means joining or adherence; membership information is intended. | `Falha ao obter informações de associação:` |
| medium | pt-BR | `Pod workflows mix read-only diagnostics with operations that…` | `Pod workflows mix read-only diagnostics with operations that publish metadata, membership …` | `Os fluxos de trabalho do pod combinam diagnósticos somente leitura com operações que publi…` | “Materiais importantes” means important materials, not cryptographic key material. | `Os fluxos de trabalho do pod combinam diagnósticos somente leitura com operações que publi…` |
| medium | pt-PT | `Queue fixes for {length} selected auto-fixable issues` | `Queue fixes for {length} selected auto-fixable issues` | `Colocar na fila correções para {length} problemas selecionados corrigíveis automaticamente` | “Corrigíveis automaticamente” is awkward and unclear in this UI label. | `Colocar na fila correções para {length} problemas selecionados que podem ser corrigidos au…` |
| medium | vi | `Control URL` | `Control URL` | `Điều khiển URL` | The word order does not form a natural Vietnamese label for a control URL. | `URL điều khiển` |
| medium | vi | `Creating a content-linked pod can publish the selected conte…` | `Creating a content-linked pod can publish the selected content identifier, pod name, and v…` | `Việc tạo nhóm được liên kết với nội dung có thể xuất bản mã nhận dạng nội dung đã chọn, tê…` | The final clause reads as public discovery being intended, reversing the exception’s meaning. | `Giữ các cuộc thảo luận riêng tư hoặc bản nháp ở chế độ không công khai, trừ khi bạn muốn m…` |
| medium | vi | `Export the selected custom shape in the active native preset…` | `Export the selected custom shape in the active native preset as a .shape fragment.` | `Xuất hình dạng tùy chỉnh đã chọn trong giá trị đặt trước gốc hiện hoạt dưới dạng đoạn .sha…` | “Giá trị đặt trước” means preset value, not a preset configuration. | `Xuất hình dạng tùy chỉnh đã chọn trong cài đặt sẵn gốc đang hoạt động dưới dạng đoạn .shap…` |
| medium | vi | `Incoming search circuit breaker` | `Incoming search circuit breaker` | `Bộ ngắt mạch tìm kiếm đến` | “Đến” is unnatural here and obscures that searches are incoming. | `Bộ ngắt mạch tìm kiếm đến` |
| medium | vi | `Type a room name to join or create it.` | `Type a room name to join or create it.` | `Nhập tên phòng để tham gia hoặc tạo.` | The translation omits the object after “create,” leaving the action incomplete. | `Nhập tên phòng để tham gia hoặc tạo phòng.` |
| medium | vi | `Verify membership, message authenticity, and role claims.` | `Verify membership, message authenticity, and role claims.` | `Xác minh tư cách thành viên, tính xác thực của tin nhắn và yêu cầu vai trò.` | “Yêu cầu vai trò” means role requests, not claims about roles. | `Xác minh tư cách thành viên, tính xác thực của tin nhắn và các tuyên bố về vai trò.` |
| medium | zh-Hans | `Creating a content-linked pod can publish the selected conte…` | `Creating a content-linked pod can publish the selected content identifier, pod name, and v…` | `创建内容链接的 Pod 可以发布选定的内容标识符、Pod 名称和可见性设置。除非打算公开发现，否则不要公开讨论或草案讨论。` | The second sentence loses the instruction to keep private or draft discussions unlisted. | `除非有意让公众发现，否则请将私人或草稿讨论保持为未列出状态。` |
| medium | zh-Hant | `Signed warnings for suspicious fake-lossless candidates.` | `Signed warnings for suspicious fake-lossless candidates.` | `對可疑的假無損候選人簽署警告。` | 「候選人」means candidates as people; this refers to candidate files. | `針對可疑的假無損候選檔簽署警告。` |
| low | zh-Hans | `DHT UDP port` | `DHT UDP port` | `DHT UDP端口` | The standard Chinese UI term for a network port is “端口”; add spacing around UDP. | `DHT UDP 端口` |

## Placeholders differ

A variable or tag does not match the english.

By locale: az 2

| Catalog | Key | English | Locales |
| --- | --- | --- | --- |
| `web` | `% of Response` | `% of Response` | az |
| `web` | `Automatically find and replace stuck downloads with alternat…` | `Automatically find and replace stuck downloads with alternative sources. Replacements must…` | az |

## Left in English or wrong script

Identical to english, or no characters of the language's script; check, some are names.

By locale: hi 3, zh-Hant 2, zh-Hans 2, uk 2, th 2, ru 2, pt-BR 2, ko 2, kk 2, ja 2, he 2, fr 2, fa 2, es 2, bn 2, bg 2, ar 2, vi 1, uz 1, tr 1, sv 1, pt-PT 1, pl 1, nl 1, nb 1, ms 1, it 1, id 1, hu 1, de 1, da 1, cs 1, az 1

| Catalog | Key | English | Locales |
| --- | --- | --- | --- |
| `web` | `flac mp3 wav` | `flac mp3 wav` | ar, az, bg, bn, cs, da, de, es +25 |
| `web` | `flac wav` | `flac wav` | ar, bg, bn, fa, he, hi, ja, kk +6 |
| `web` | `mp3, flac, etc.` | `mp3, flac, etc.` | es, fr, pt-BR |
| `web` | `Pushbullet room mention notifications` | `Pushbullet room mention notifications` | hi |
