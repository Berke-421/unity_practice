# Birden Fazla Tag Toplamak:
- Birden fazla tag toplamak için GameObject sınıfı kullanılır. Bu sınıfın aynı zamanda dizisi vardır:
```
1.adım:
public GameObject[] allenemy; // en üstte tanımlama olur

2.adım:
allenemy = GameObject.FindGameObjectsWithTag("dusman"); // void start() içine yazılır atama yapılır

3.adım:
foreach(GameObject a in allenemy) { a.SetActive(false); } hepsini siler aynı anda
```
