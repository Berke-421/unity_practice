# Plan
- Bileşenler (Components)
  - CharacterController veya Rigidbody => zaten var
  - CapsuleCollider (Rigidbody kullanıyorsan) => zaten var
  - Animator => zaten var ama new machine lazım olur
  - Transform (Ground Check / Head Check noktaları) => zaten var
  - Camera (opsiyonel, kamera yüksekliğini değiştirmek için) => zaten var
 
- Karakter için lazım olacaklar
  - Çömelme animasyonları lazım
  - bir adet çömelme için new machine lazım
  - çömelme için kod dosyası (.cs) lazım
  - eğililrken çarpışma alanı küçülmeli
 
- Animasyon bağlantıları
  - idle <=> crouch
  - fall <=> crouch
  - crouch <=> crouchMove
