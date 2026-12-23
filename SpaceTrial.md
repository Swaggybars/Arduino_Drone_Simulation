# Orbit 01 — 12 halkalı zaman yarışı

Unity 6000.6.0f1 içinde `Assets/Scenes/SpaceTrial.unity` sahnesini açıp Play düğmesine basın. Eski uçuş sahnesi `DroneScene` ayrı kalır. Giriş sistemi değişikliğinden sonra Unity yeniden başlatma isterse açık çalışmalarınızı kaydedin. Windows için eski Input Manager ve .NET Framework seçilidir.

WASD ile yatay hareket edin, Q/E ile dönün. Space yükseltir, sol Shift alçaltır. R tuşu konumu, yönü, hızı ve turu sıfırlar. En iyi süre sahne açık kaldığı sürece korunur.

Süre ilk konum değişiminde başlar. Drone merkezinin halkayı yerel +Z yönünde kesmesi gerekir. Çerçeveye çarparsanız geri çekilip yeniden hizalanabilirsiniz. Çarpışma hasar vermez. Kronometre ek süre cezası olmadan çalışmaya devam eder. Yanlış yönde veya sıra dışında geçiş sayılmaz.

## Rota

Başlangıç ile bitiş arasında halka merkezlerinden geçen hat yaklaşık 526 metre. Mavi halkalar sırada bekler. Yeşil halkayı hedefleyin. Son halka aktif olduğunda altın rengine döner. Zemindeki oklar yatay rotayı gösterir.

| Halka | Konum (X, Y, Z) | Manevra |
| --- | --- | --- |
| 01 | 0, 7, 26 | Düz ilerleyin |
| 02 | 11, 11, 59 | Sağa kayıp yükselin |
| 03 | -5, 8, 94 | Sola kayıp alçalın |
| 04 | -11, 15, 134 | Sol taraftan yük sahasına yükselin |
| 05 | 2, 23, 178 | Kemerlerin ortasına dönüp en yüksek halkaya çıkın |
| 06 | 16, 17, 218 | Sağa doğru alçalın |
| 07 | -10, 12, 264 | Kayalık alana girerken sola geçin |
| 08 | 13, 9, 309 | Alçaktan sağa kayın |
| 09 | -13, 16, 352 | Tekrar yükselip sola geçin |
| 10 | -7, 22, 396 | Hangar girişine doğru tırmanın |
| 11 | 6, 14, 444 | Kemerlerden geçerken sağa kayıp alçalın |
| 12 | 6, 8, 490 | Yönü koruyup damalı kapıdaki altın halkaya alçalın |

Halkaların sırasını `Orbit | Time trial` nesnesindeki `SpaceTrial.rings` listesi belirler. Yeni halkaları `Assets/SpaceTrial/Checkpoint.prefab` üzerinden ekleyin. İç yarıçap 6 Unity birimidir. Pist modülleri `Assets/SpaceTrial/Course` altında. Halka konumunu değiştirirseniz ilgili destek ve zemin oklarını da taşıyın.

## Oynanış kontrolü

- [ ] Havada sabit dururken süre sıfırda kalır.
- [ ] Yeşil halka geçilince söner ve ikinci halka yeşile döner.
- [ ] Önden çarpınca drone durur. Kenara sürtünmek tek başına geçiş sayılmaz.
- [ ] Çarpışmadan sonra geri çekilip ortadan geçince halka bir kez sayılır.
- [ ] Açıklığın dışından, tersten veya sıra atlayarak geçiş sayılmaz.
- [ ] Üçüncü geçişte süre devam eder ve dördüncü halka yeşile döner.
- [ ] On birinci geçişten sonra son halka altın rengine döner.
- [ ] Son geçişte sayaç durur ve en iyi tur süresi görünür.
- [ ] R ile yeniden başlatınca süre ve halka sayısı sıfırlanır.

## Kaynaklar

[Kenney Space Kit 1.0](https://opengameart.org/content/space-kit) paketinin 76 FBX modeli ve üç dokusu `Assets/ThirdParty/KenneySpaceKit` altındadır. [CC0 lisansı](Assets/ThirdParty/KenneySpaceKit/License.txt) pakete dahildir. FBX materyalleri Unity URP için `Assets/SpaceTrial/Materials` klasörüne bağlandı. Halkalar ve gökyüzü bu parkur için oluşturuldu.
