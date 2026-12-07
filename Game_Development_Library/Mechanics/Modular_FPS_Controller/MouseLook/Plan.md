# Plan
- Bunu tek başıma yapamam, o yüzde internetten bilgileri kodları alıp araştırıp geliştirmek gerekiyor. Akıllıca olanı da bu zaten. 

- Gerekli olan parçalar liste halinde aşağıda verildi:
  
## 1. Ham fare girdisi (input)
- Fareyi ne kadar hareket ettirdiğini alıp, hassasiyetle çarpıyorsun. Bu, "bu karede kaç derece döneceğiz" bilgisinin ham hali.
```
float mouseX = lookInput.x * sensitivity;
float mouseY = lookInput.y * sensitivity;
```
- **sensitivity**: hassasiyet / duyarlılık demektir. Mouse Look bağlamında ise mouse hassasiyeti anlamına gelir. Mouse hareketinin kamerayı ne kadar döndüreceğini belirleyen değer.. Özellik olarak değişkeni tanimlanmalı. 
  - Sensitivity düşük → Mouse'u çok hareket ettirirsin, kamera az döner.
  - Sensitivity yüksek → Mouse'u az hareket ettirirsin, kamera çok döner.
  - ideal değer: 0.1f

## 2. İki ekseni birbirinden ayırma
- Bu ayrım şart, çünkü ikisini aynı objede birleştirirsen açı büyüdükçe kamera yamulur (gimbal lock). Bu yüzden mouse look'ta iki obje kullanılır: karakterin gövdesi ve kameranın kendisi.
  - mouseX → yatay dönüş (sağa-sola) → GÖVDE döner
  - mouseY → dikey dönüş (yukarı-aşağı) → sadece KAMERA döner

## 3. Dikey dönüş için birikimli bir değişken + sınırlama
```
xRotation -= mouseY;
xRotation = Mathf.Clamp(xRotation, -90f, 90f);
transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
```
> xRotation tek bilgi tutan bir bilgidir. normalde mouseY ile vector2 olduğu için yukarı doğru pozitif değer alır ancak transform pozisyonunda x ile yukarı aşağı bakılır ve yukarı bakmak için de x negatif değer alır.
>
> Mathf.Clamp sayesinde en fazla -90f ile 90f arasında bakabilir. karakterin kafası yukarı bakarken artık arkaya doğru değişmez.
>
> Quaternion.Euler metodu ile yazdığımızda diyoruz ki: "X eksenini (yukarı-aşağı) xRotation kadar döndür, Y ve Z'ye hiç dokunma (0 bırak)" deriz.

- Burada üç şey oluyor:
  - xRotation değişkeninde "şu an ne kadar yukarı/aşağı baktığımızı" hafızada tutuyorsun
  - Her karede mouseY kadar bu değeri artırıp/azaltıyorsun
  - Clamp ile bunu -90/+90 derece aralığında tutuyorsun (takla atmasın)
- Bu üçü olmadan olmaz: birikim olmazsa kamera hep sıfırdan başlar (önceki bakışı unutur), clamp olmazsa sınırsız dönüp tepetaklak olabilir.

## 4. Yatay dönüş için doğrudan Rotate()
- Burada ayrı bir değişkende biriktirmene gerek yok, çünkü Rotate() fonksiyonu zaten kendi içinde mevcut açıya ekleme yapıyor. Bu yüzden dikey eksenden daha basit.
- `parent.Rotate(Vector3.up * mouseX);`
