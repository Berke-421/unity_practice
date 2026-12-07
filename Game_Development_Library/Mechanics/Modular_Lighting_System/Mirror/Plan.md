# Plan
```
Ana Kamera
    ↓
Sahneyi görür

Mirror Camera
    ↓
Ana kameranın aynaya göre yansıması
    ↓
Render Texture
    ↓
Mirror Material
    ↓
Ayna yüzeyi
```
- Yani aynanın kendisi aslında dünyayı doğrudan “görmüyor”. Ayrı bir kamera, aynanın arkasından bakıyormuş gibi sahnenin yansımasını render ediyor ve bu görüntü bir Render Texture üzerine çiziliyor.
