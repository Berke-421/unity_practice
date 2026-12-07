- Mermi oluşturulduğunda dümdüz lineer bir şekilde hızlıca ilerlemeli herhangi bir objeye çarptığında yok olmalıdır:
- Mermi'nin OnTrigger olması gerekir ancak yok olması gerektiği için ona bir rigidbody bağlayıp iskinamtic = true yaparsak bir sorun olmaz ve daha az maliyet olur.
- Örnek:
```
    void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("player")) // oyuncu mermisi, oyuncu dışında bir şeye çarparsa
        {
            Destroy(transform.root.gameObject); // mermiyi yok et
        }
    }
    void Update()
    {
        transform.position += transform.forward * 30f * Time.deltaTime; // mermi olduğu gibi gitsin
    }
```
