# Takip sistemi
- Bir objenin bizi takip etmesi için belirli kullanılması gerekn bir sıra ve matotlar vardır.

## 1. Yöntem:
- Eğer oyuncu ile yabancı objenin rigidbody'si varsa kullanılacak yöntem mantığı ikisinin kodları da **FixedUpdate()** metodu içine yazılmalı ve **rb.position/rb.rotation** kullanılmalıdır.
- Genel Şablon:
```
            float mesafe = Vector3.Distance(rb.position, player.rb.position);// düşman ile oyuncu arasındaki mesafeyi hesapla 
            takip = Vector3.MoveTowards( // düşman pozisyonundan oyuncu pozisyonuna doğru hareket et
                rb.position, // düşman pozisyonu
                player.transform.position, // oyuncu pozisyonu
                speed * Time.fixedDeltaTime // hareket hızı ve zaman faktörü
            );

            rb.MovePosition(takip); // düşman pozisyonunu takip pozisyonuna güncelle
```
