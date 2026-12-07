- Bir Input girince tetiklenen mermi mantığı
- Örnek:
```
        if (Input.GetKey(KeyCode.Space) || Input.GetKeyDown(KeyCode.LeftShift)) 
        {
            Instantiate(bulletPlayer, transform.position, transform.rotation); // oyuncu pozisyonunda ve yönünde mermi oluştur
        }
```
