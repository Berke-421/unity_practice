# Sağ sol gidiş:
## 1. Yöntem
- Sadece sağ ve sol gidebilen bir sistem (1)
- bilgiyi tutacak verileri float'ı ve vector'ü tanımla sonra Yön bilgisini al (klayveden tuş girerek) sonra oluşturulan vector'a yeni vector atarken o yeni vector'ün içine alınan yön bilgisini koy ve kullan.
```
    public Rigidbody _rb;
    public float speed = 3f;
    public float z;

    void Update()
    {
        z = Input.GetAxis("Horizontal"); // a tuşuna basılırsa -1, d tuşuna basılırsa +1, onun dışında hepsinde 0 döner
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        moveZ = new Vector3(0, 0, -z);
        _rb.MovePosition(_rb.position + moveZ * speed * Time.fixedDeltaTime);
    }
```

---

## 2. Yöntem 
- Sadece sağ ve sol gidebilen bir sistem (2)
```
    public Rigidbody _rb;
    public float speed = 3f;

    void FixedUpdate()
    {
        Vector3 move = Vector3.zero;

        if (Input.GetKey(KeyCode.Space))
        {
            _rb.AddForce(Vector3.up * 1f, ForceMode.Impulse);
        }

        if (Input.GetKey(KeyCode.A))
        {
            move = Vector3.forward;
        }

        if (Input.GetKey(KeyCode.D))
        {
            move = Vector3.back;
        }

        _rb.MovePosition(_rb.position + move * speed * Time.fixedDeltaTime);

    }
```

---

## 3. Yöntem
- Objenin baktığı yöne göre, kamera arkadan takip ediyorsa velocity kullanımı

```
void Update()
{
    moveX = Input.GetAxis("Horizontal"); // A-D
    moveZ = Input.GetAxis("Vertical");   // W-S
}

void FixedUpdate()
{
    Vector3 move = transform.forward * moveZ + transform.right * moveX; // moveX ve moveZ sayıları hatırlanırsa 1, -1 veya 0 gelirdi buna göre
    rb.linearVelocity = move * speed;
}

```
## 4. Yöntem
- dünyaya göre, kamera uzaktan izliyorsa velocity kullanımı
```
public class PlayerMovement : MonoBehaviour
{
    private float moveX;
    private float moveZ;

    void Update()
    {
        moveX = Input.GetAxis("Horizontal"); // A-D
        moveZ = Input.GetAxis("Vertical");   // W-S
    }

    void FixedUpdate()
    {
        Vector3 move = new Vector3(moveX, 0, moveZ);
        rb.linearVelocity = move * speed;
    }
}
```

## 5. Yöntem
- Objenin sağ sol dönebilen ve baktığı yöne göre giden kontrolü
```
    void Update()
    {
        z = Input.GetAxis("Vertical"); // W - S
        h = Input.GetAxis("Horizontal"); // A - D
    }
    void FixedUpdate()
    {
        // ileri - geri gitmek
        move = transform.forward * z; // yön bilgisini alır (+1 mi -1 mi)
        rb.MovePosition(rb.position + move * speed * Time.fixedDeltaTime); // mevcut pozisyona girilen yön bilgisi eklenir

        // sağ - sol bakmak
        float turn = h * rotationSpeed * Time.fixedDeltaTime; // derece sayısı elde edilir
        Quaternion rot = Quaternion.Euler(0f, turn, 0f); // derece sayısı, yön bilgisine aktarılır
        rb.MoveRotation(rb.rotation * rot); // yön bilgisi, objenin mevcut yönüne eklenir
    }
```
---

# Zıpla:
## 1.yöntem
```
        bool isGrounded = Physics.SphereCast(transform.position, 0.3f, Vector3.down, out RaycastHit hit, 0.2f);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            _rb.AddForce(Vector3.up * 12f, ForceMode.Impulse);
            isground = false;
        }

```
