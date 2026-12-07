# Fizik Motoruna Bağlı Düşman algılaması:
- Fizik hesaplamalarına bağlı kalarak hareket eden NPC algoritması için mutlaka istrigger kullanılmamalı onun yerine oncolliderenter kullanılmalıdır.
- Ve NPC'ler Hareket ederken de mutlaka rigidbody sınıfından özellikler ve metotlar kullanılmalı.
- Fizik kurallarına bağlı kalarak çarpışma algılayan metot => `private void OnCollisionEnter(Collision collision)`
