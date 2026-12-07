# Prosedürel Düşmanlar Oluşturma
- düşmanların tek tek elle tasarlanması yerine kurallarla, algoritmalarla veya rastgele sistemlerle otomatik üretilmesi demektir.
- Prosedürel yöntemde ise sistem der ki: canı rastgele belirle, silah seç, hız seç, renk seç, saldırı tipi seç ve yeni düşman üret.
- Oyun içinde çeşitli düşmanlar üretilebilir bu sayede
- farklı boyut farklı zırh rastgele isim farklı yapay zeka farklı yetenek farklı element (ateş/buz/zehir) farklı animasyon kombinasyonu

## Instantiate():
- Prefab’ı kodla üretmek için `Instantiate()` metodu kullanılır. Bu metotun ilk işi sahnede obje üretmektir. Yani hem atama hem de sahnede üretim yapar.
- `Instantiate()` bir objenin kopyasını oluşturur. Bir objeden yeni bir tane üretir.
- düşman spawnlama, mermi üretme, efekt oluşturma, eşya düşürme gibi yerlerde kullanılır.
- formül => `Instantiate(game_object, position, rotation)` > game_object kısmına istenilen prefabI sürükleriz. position ve rotation yazmazsak, pozisyon ve rotasyon varsayılan ayarda oluşturulur. (0,0,0)
- Bir GameObject tanımlanıp Instantiate() parametresine yazılır. GameObject tanımlandıktan sonra doğal olarak üretilecek olan prefabı sürükleriz. Böylece Instantiate(), prefabı tanıyıp üretir.
- Prefab = kalıp, Instantiate() = o kalıptan yeni ürün üretmek. prefab → plan, instantiate → üretim

---

### Üretim türleri:
- İki farklı üretim vardır; birisinde direkt oluşturursunuz yani `Instantiate();` yazarsınız veya gameobject türünde bir değişkene atayıp üzerinde işlem yaparsınız.
- İki türde de mutlaka GameObject tanımlanması yapılmalıdır, çünkü o tanımlanan GameObject değişkenine istenilen prefab sürüklenecek ve o değişken artık istenilen prefabı içinde tutacak. Ardından o oluşturmak istenilen prefabın sürüklendiği değişken `Instantiate();` parametresine yazılacak.
#### 1. Sadece oluşturmak istiyorsan (üret-bırak)
> Unity içinde asset’in Project penceresinde görünmesi yetmez. Scriptin o prefabı referans olarak alması gerekir.
>
> Önce assetteki prefab adında GameObject türünde bir değişken tanımlarız.
>
> "Git bir düşman oluştur" mantığındadır.
```
public GameObject dusman_tasarimi; // yaratılmak istenen prefab'ı buraya sürüklersin
```
> Sonra Inspector’dan prefabı sürükleyip bu alana bırakırız.
```
using UnityEngine;

public class Spawn : MonoBehaviour
{
    public GameObject dusman_tasarimi;

    void Start()
    {
        Instantiate(dusman_tasarimi);
    }
}
```
> oyun başladığı an sahnede Instantiate sayesinde bir düşman elde ederiz. Ve her seferinde istersek yine aynısından üretebiliriz bu kodda. Instantiate(dusman_tasarimi); yeniden aynı nesneyi üretebilir.
> 
> efekt particle tek kullanımlık obje gibi alanlarda kullanılabilir.

#### 2. Üzerinde işlem yapılan:
> sonradan o objeyle işlem yapacaksan kullanılır
>
> oyun objesine atama yapıldıktan sonra yine sahnede üretim yapar.
> 
> Instantiate(), oluşturduğu objeyi geri verir. GameObject türünde döndürür:
```
public GameObject prefab_adı; // burada atama yapılamaz, hata verir.

void Start()
{
    prefab_adı = Instantiate(prefab_adı); // üzerinde işlem yapılabilir hale gelir, ayrıca sahnede yine oluşur.
}
```
> sonra kod ile oluşturulan obje üzerinden işlem yapabilirsin => `yeniDusman.transform.position = new Vector3(5,0,0);`
>
> 1.'sinden tek fark üzerinde işlem yapabilme avantajı sağlar. 
>
> Uyarı: bu atama yapılsa bile yine **referans oluşturma/sürükleme** olmak zorundadır
---

- nesne oluşturulur tetiklenir ama oluşturulduktan sonra yöneticinin liste elementine veya değişkenine referans olarak girmez ve düşman yönetici scripti bu düşmanın üzerinde emir komut uygulayamaz. bunun bir çözümü vardır:
- Örnek:
```
public class SINIF_ADI : MonoBehaviour
{
    // Üretilecek prefab
    public GameObject degisken;

    // Oluşturulan objelerin scriptlerini tutan liste
    public List<SCRIPT_ADI> liste = new List<SCRIPT_ADI>();

    public void OLUSTUR()
    {
        // Prefabdan yeni obje üret
        GameObject degisken = Instantiate(degisken);

        // Oluşan objenin scriptini al
        SCRIPT_ADI script = yeniObje.GetComponent<SCRIPT_ADI>();

        // Listeye ekle
        liste.Add(script);
    }
}
```

- Obje oluşturulduktan sonra başka bir objenin child'İ olması için bir çözüm vardır.
- Örnek:
```
GameObject yeniDusman = Instantiate(dusmanPrefab);

yeniDusman.transform.SetParent(parentObje.transform); // parantez içindeki hangi objenin childi olacağı seçilmiştir.
```

---

## Bir mekana Rastgele Obje Oluşturma Yöntemi:
- Objelerin bir mekanın üstünde olmasını istersek ve o mekan içindeki herhangi bir yerde rastgele dağılım olması için belirli bir yöntem vardır:
```
            Vector3 DünyadakiKordinat = obje.transform.position;

            float xOffset = Random.Range(-obje.transform.localScale.x / 2f, obje.transform.localScale.x / 2f);
            float zOffset = Random.Range(-obje.transform.localScale.z / 2f, obje.transform.localScale.z / 2f);

            DünyadakiKordinat.x += xOffset;
            DünyadakiKordinat.y += 1.0f; // Odanın tabanından 1 birim yukarıda doğsunlar
            DünyadakiKordinat.z += zOffset;

            GameObject newEnemy = Instantiate(enemy, DünyadakiKordinat, obje.transform.rotation);
```

> Önce odanın dünyadaki konumunu alırız. (transform.position ile)
> 
> ardından nesnenin boyutunun yarısı kadar sağ ve sola rastgele alacak bir mesafe al. Hem x (sağ-sol) hem de z (ileri-geri) için
>
> Alınan bu rastgele mesafeleri odanın GERÇEK pozisyonunun üzerine **EKLİYORUZ**
> 
> Prefab referansını bozmamak için geçici 'newEnemy' değişkenine `Instantiate()` ataması yapıyoruz.
> 
> Böylece nesne, istenilen alanın içinde rastgele bir yerde oluşturulur
