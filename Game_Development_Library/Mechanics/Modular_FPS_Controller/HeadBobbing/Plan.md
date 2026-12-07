# plan:
- "head bob" dediğimiz şeyin evrensel iskeletini çıkarırsak, bunu her projede sıfırdan kurabilirim (yine yardım alarak :))
- Nelerin nasıl yapılacağını genel iskeletini liste halinde çıkartayım

## 1. Referans nokta (sıfır noktası)
- Sallanacak objenin "normal" konumu neresiyse, oradan sapıp oraya geri dönüyorsun. Bu olmadan sallanma "kayar", asla eski yerine dönmez.
- Bunun için objenin orijinal noktasını bulup atarız yani normal duruşunu işte. ama yerel pozisyon olması gerekir, normal pozisyon değil.
- Bu sayede sallanırken ve dururken o orijinal konumuna gelebilir.
```
private Vector3 originalPosition;
originalPosition = transform.localPosition; // başlangıçta kaydet
```

## 2. Zamanı ilerleten sayaç
- Dalga fonksiyonuna (sin/cos) "şu an dalganın neresindeyiz" bilgisini vermek için. Sayaç olmadan dalga fonksiyonu hep aynı noktada durur, hareket etmez.
- zamanın her ufak değişiminde farklı değer gelmesi sayesinde yukarı aşağı değişimi için temel atılmış olur.
```
private float timer;
timer += Time.deltaTime;
```

## 3. Bir dalga fonksiyonu (osilatör)
- `float offset = Mathf.Sin(timer * hiz) * genlik;`
- Bu üç şeyi kontrol ediyor:
  - Sin/Cos → şeklin doğası (yumuşak, tekrarlayan salınım)
  - hiz (frequency) → ne kadar sık salınacak
  - genlik (amplitude) → ne kadar büyük salınacak

## 4. Koşul: sadece hareket varken çalışsın
- Bu en kolayı zaten. durduğu zaman zamanı sıfırla ve sin/cos hesaplamalarına geçmesin.
- Karakter durunca sallanma da durmalı, yoksa karakter yerinde dursa bile kamera sallanmaya devam eder — mantıksız görünür.
- `if (!isMoving) { timer = 0f; return orijinale; }`
