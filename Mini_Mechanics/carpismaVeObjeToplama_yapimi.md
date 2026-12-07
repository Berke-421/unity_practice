# Çarpışma fiziği
- Çarpışma fiziği (collision physics), oyun motorlarında veya gerçek fizik simülasyonlarında iki veya daha fazla nesnenin temas etmesi, etkileşmesi ve bu temasın matematiksel olarak çözülmesi sürecidir.
- Çarpışma fiziği şunu belirler: "İki nesne aynı uzayda aynı anda bulunduğunda ne olur?"
- Çarpışma bileşenleri için: collider, rigidbody, physics engine
- Sistem şu adımları izler:
  - 1.Tespit (Detection): İki collider kesişiyor mu?
  - 2.Çözümleme (Resolution): Eğer kesişiyorsa, Ne kadar iç içeler? Nasıl ayrılmalı?
  - 3.Tepki (Response); Zıplama, Durma, Sürtünme, Sekme

---

## Çarpışma İçin Kullanılması Gereken Temel Yöntemler:
### OnTriggerEnter():
- bir çarpışma olayı (event callback) metodudur. Bir nesne, Trigger olarak işaretlenmiş **Collider** alanına ilk kez girdiğinde otomatik çalışır.
- Normal collider, fiziksel çarpışma yapar, engeller. Trigger collider'da ise içinden geçilir ama algılar.
- Eğer OnTriggerEnter() açıksa Sadece algılar, Fiziksel temas uygulamaz, İçinden geçilir. Yani eğer zemin ya da karakter üzerindeki tek collider’ı trigger yaptıysan, Unity artık “bunu katı yüzey saymaz”. usegravity açıksa ve iskinematic kapalıysa nesne aşağı düşer.
- Unity'de OnTriggerEnter olayının çalışabilmesi için çarpışan nesnelerden en az birinde Rigidbody bulunması gerekir. Bu yüzden mermiye Rigidbody eklemek mantıklıdır.
- Kapı açma alanı, checkpoint sistemi, coin toplama, düşman algılama bölgesi, tuzak tetikleme, bölgeye girince müzik değiştirme gibi alanlarda kullanılır.
```
    private void OnTriggerEnter(Collider other) // Hangi objeye yazılırsa onda aktif olur
    {
        if (other.CompareTag("dusman"))
        {
            gameObject.SetActive(false); // gameObject = 'GameObject' sınıfından nesne referansı
        }

        if (other.CompareTag("odul"))
        {
            puan += 1;
            other.gameObject.SetActive(false);
        }
    }
```

**Not:** isTrigger açık olan bir objede rigidbody çalışmaz.
