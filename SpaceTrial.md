# Orbit • Drone Racing

Unity 6000.6.0f1 ile `Assets/Scenes/SpaceTrial.unity` sahnesini açın ve Play'e basın. Windows derlemesi de bu sahneyle başlar. `DroneScene` bağımsız uçuş denemeleri için duruyor.

## Ana menü ve yarışlar

Kartlara tıklayın, yukarı/aşağı ve Enter ile seçin veya 1, 2, 3 tuşlarından birine basın.

| Tuş | Mod | Hedef |
| --- | --- | --- |
| 1 | Kapalı Devre | İlk halka süreyi başlatır. 38 halkalık devreyi tamamlayıp aynı halkadan geçtiğinizde tur kaydedilir. Hızınızı koruyarak yeni tura başlarsınız. |
| 2 | Endless | İlk halkadan sonra rota her denemede değişir. İlk 45 geçiş boyunca halkalar küçülür ve manevra alanı genişler. Hedefi geçmeden 6 metre arkasına uçarsanız deneme biter. |
| 3 | Time Attack | İlk hareketle 30 saniye geri saymaya başlar. Geçiş başına bonus 2,50 saniyeden başlayıp her halkada 0,05 saniye azalır. Alt sınır 0,65 saniyedir. Devre tekrar eder, süre bitince geçilen halka sayısı kaydedilir. |

Kapalı Devre'de ara fark, aynı noktada en iyi turunuza göre geçen süre farkıdır. Eksi değer önde olduğunuzu gösterir. En iyi tur ve ara süreleri ile diğer iki moddaki en yüksek halka sayıları cihazda PlayerPrefs ile saklanır.

## Kontroller

- **W/S** ileri ve geri, **A/D** yanlara hareket, **Q/E** gövdeyi döndürme.
- **Space** yükselme, **sol Shift** alçalma.
- **R** seçili modu sıfırlar. **Esc** duraklatır ve devam ettirir. Duraklama ve sonuç ekranlarında **M** ana menüyü açar.
- Yeşil halkayı önden geçin. Maviler sonraki hedeflerdir. Kapalı devrede tur çizgisine geri dönerken ilk halka altın rengi olur. Çerçeve katıdır. Çarpışma hasar veya süre cezası vermez.
- Takip kamerasının görüş açısı hızla birlikte 70° ile 85° arasında değişir. Yatay hız 22 m/sn, dikey hız 10 m/sn ve dönüş hızı 160°/sn ile sınırlıdır.

## Pist ve kod

- `Circuit/Outbound` altında ilk 12 halkalı slalom ve 7 halkalı viraj bulunur. `CircuitHalf` oyun başlarken bu yarıyı 180° döndürerek dönüş hattını oluşturur. Halka sırası Inspector'daki `rings` dizisidir. Rotayı değiştirirseniz rekor anahtarını da güncelleyin.
- `EndlessCourse` pistin 10 bölümünü yeniden kullanır. `Outpost0–2` prefabrik dekorları ve Kenney modelleri pistin kenarındadır.
- `SpaceTrial` zamanlamayı, modları ve geçişleri yönetir. `TrialHud` arayüzü çizer. `RaceRecords` rekorları tutar. `CheckpointRing` fizik adımları arasındaki geçiş anını hesaplar.
- `DroneController`, `IDroneInput` üzerinden giriş alır. Şimdilik klavye bağlıdır. MPU6050 donanımıyla test yapılmadı.

## Oynanış kontrolü

- [ ] Menüde drone sabit kalıyor ve üç kart da fareyle veya klavyeyle açılıyor.
- [ ] Hızlanma, frenleme, yan hareket ve Q/E dönüşleri rahat kontrol ediliyor.
- [ ] Çerçeveye çarpma, ters geçiş ve hedef atlama puan vermiyor.
- [ ] Kapalı Devre'de ikinci tur başlıyor ve ara fark görünüyor.
- [ ] Endless'ta pist yenileniyor ve halka kaçırılınca sonuç ekranı geliyor.
- [ ] Time Attack'ta süre ekleniyor ve sıfırda sonuç ekranı geliyor.
- [ ] Duraklatma süreyi donduruyor. Yeniden başlatınca konum ve hız sıfırlanıyor.
- [ ] Oyunu tekrar açınca her modun kendi rekoru görünüyor.

## Kaynaklar

[Kenney Space Kit 1.0](https://opengameart.org/content/space-kit) paketinin 76 FBX modeli ve üç dokusu `Assets/ThirdParty/KenneySpaceKit` altındadır. [CC0 lisansı](Assets/ThirdParty/KenneySpaceKit/License.txt) pakete dahildir. FBX materyalleri Unity URP için `Assets/SpaceTrial/Materials` klasörüne bağlandı. Halkalar ve gökyüzü bu parkur için oluşturuldu.
