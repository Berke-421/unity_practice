# Başka Objelerin Mermi Kullanması
- Bir objenin düzenli arayla mermi kullanması veya bir duruma göre sıklıkla mermi kullanması gerekir. düzenli arayla mermi kullanması için Time sınıfı kullanılmalıdır.

## Yöntem 1:
- zamana göre iki saniyede bir, bir saniyede bir gibi mermi kullanımı için algoritma:
```
            // zaman sayacı
            zaman += Time.fixedDeltaTime; // zaman sayacı

            if (zaman >= 2f) // zaman iki olursa
            {
                zaman = 0; // zamanı sıfırla
                Instantiate(bullet, transform.position, transform.rotation); // mermi düşman posizyonundan ve rotasyonundan oluşsun
            }
```
