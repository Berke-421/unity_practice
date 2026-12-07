# Plan
- Karakter rampadan inerken sekiyor buna bir çözüm bulmam lazım. bu mesele beni aşıyor o yüzden yardım almalıyım

- Çözümünü aşağıda adım adım liste haline hazırladım

- **Not:** BU movePosition'a göre yapılmıştır.

## 1. Yüzeyin "hangi açıda olduğu" bilgisini al (normal), normali öğren:
- Raycast/SphereCast/CheckSphere'in hepsi bunu verebilir — sadece "değdim mi" değil, "neye, hangi açıyla değdim" bilgisini de taşıyor (hit.normal). Düz zeminde bu hep (0,1,0), eğimli yerde eğime göre değişir. Yine de küre sphere kullanımı daha iyi
```
bool onSurface = Physics.SphereCast(pos, radius, Vector3.down, out hit, distance, mask);
Vector3 surfaceNormal = onSurface ? hit.normal : Vector3.up;
```
> pos: başlangıç noktası. genelde karakterin en aşağısı seçilir.
>
> radius: kürenin boyutu
>
> vector3.down: aşağı doğru bak
>
> out hit: çarptığı şeyden hit bilgisini alırız. Yani çarpışma ile alakalı bir türe sahip çarpışma ile alakalı bilgileri elinde tutan değişken oluşturur. 
>
> mask: hangi layerlar (katmanlar) zemin sayılsın
>
> mask'ten sonra ekstra `QueryTriggerInteraction.Ignore` yazılabilir. Bu trigger collider'ları yok sayar.
>
> alınan bilgi ardından değdiyse (bool a true döndüyse) hit.normal bilgisi alınır. yani bu değilen zeminin şu an kendisine göre ilerisinin vektör bilgisi alır, ama eğer değmediyse (bool a false döndüyse) bir sorun olmaması için normal düz bir vektör yazılır.
>
> 

## 2. İstenen hareket yönünü normal hesapla (yatay, dünyaya göre):
- Normal, düz-yatay hareket vektörünü alıp yüzeyin eğimine uyacak şekilde yeniden hesaplıyor. Bu olmadan karakter rampa altına "gömülmeye" çalışır, fizik motoru geri iter, sekme oluşur.
- `Vector3 slopeAlignedDirection = Vector3.ProjectOnPlane(direction, slopeNormal).normalized;`
  - Vector3.ProjectOnPlane(): Önce basit bir soru: "gölge" hayal et. Bir el fenerini tam tepeden (yukarıdan aşağı) tuttuğunu düşün, elindeki bir kalemi (vektör gibi düşün) yere doğru tut. Kalemin yere düşen gölgesi, kalemin kendisinden farklı bir şekil/yön alır — eğer kalem eğikse, gölgesi yere "yassılmış" halidir. ProjectOnPlane tam olarak bunu yapıyor: bir vektörün, belirli bir yüzeye düşen "gölgesini" hesaplıyor.
  - direction: hareket girdisini alan vektördür.
  - slopeNormal: eğimin baktığı yönü alan vektördür. mesela (0, 0.8, -0.6).
  - .normalized: projectOnPlane vektörünü tekrar 1 birim uzunluğa getiriyor, çünkü bunu speed ile çarpacağız.

## 3. alınan yön bilgisini harekete geçir
```
move = slopeAlignedDirection * speed * Time.fixedDeltaTime;
rb.MovePosition(rb.position + move);
```
> `move = slopeAlignedDirection * speed * Time.fixedDeltaTime;` satırında slopeAlignedDirection bir önceki adımda hesapladığın yön vektörü (uzunluğu 1, sadece "nereye" bilgisi taşıyor, "ne kadar" bilgisi yok). Mesela (0, 0.6, 0.8) gibi. speed — bir sayı, mesela 5. Bu, yön vektörünü büyütüyor ve Time bilgisayarın performansına göre dengeliyor
>
> `rb.MovePosition(rb.position + move);` satırında "şu anki pozisyona, hesapladığımız küçük adımı ekle, oraya git." anlamını karışlar. 
