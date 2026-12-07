# InteractionSystem
- Interactable, İngilizce bir kelime olup Türkçe karşılığı "etkileşime geçilebilir" veya "etkileşimli" demektir.
- Unity’de Interactable (etkileşimli), oyuncunun oyun dünyasındaki bir nesneyle etkileşime girebilmesi demektir.
- Unity’de Interaction (etkileşim), oyuncunun oyun dünyasındaki nesnelerle veya karakterlerle etkileşime girmesini sağlayan mekaniklerin genel adıdır.
- Örneğin oyuncunun bir kapının önüne gelip E tuşuna basarak kapıyı açması, yerdeki bir eşyayı alması veya bir NPC ile konuşması birer interaction örneğidir.
- Örneğin oyuncu bir nesnenin yanına gelir ve:
  - E tuşuna basınca kapıyı açar
  - Bir düğmeye basınca ışığı açar/kapatır
  - Bir sandığı açınca içindeki eşyaları gösterir
  - Bir silahı alınca envantere ekler
  - Bir bilgisayara yaklaşınca ekranını kullanır
  - Bir kolu çekince mekanizma çalışır
  - Bir NPC ile konuşmayı başlatır
- Unity'de Interactable, bir nesnenin kullanıcı etkileşimine yanıt verip veremeyeceğini belirleyen ayardır. Yazılışı genelde interactable şeklindedir.
- Interaction, tek başına bir Unity sınıfı veya bileşeni değildir. Oyun geliştirmede belirli bir işlevi ve mekanik grubunu ifade eder. Bu mekanikleri C# scriptleri ve Unity bileşenleri kullanarak oluşturabilirsin.
```
Oyuncu
   ↓
Etkileşilebilir nesneyi algılar
   ↓
"Bu nesneyle etkileşebilir miyim?"
   ↓
Evet
   ↓
E tuşuna bas
   ↓
Interact()
   ↓
Nesne kendi davranışını gerçekleştirir
```
> Burada Door, Interactable bir nesne gibi davranıyor. Oyuncunun interaction sistemi Interact() metodunu çağırıyor ve kapı açılıyor.

- Daha genel bir sistemde ise Interactable, doğrudan "kapı" anlamına gelmez. Etkileşim kurulabilen herhangi bir oyun nesnesini temsil eden bir kavramdır.
- Mantık şu: kameranın tam ortasından ileriye görünmez bir ışın (Raycast) atarsın. Işın bir nesneye çarparsa ve o nesne "interactable" ise etkileşim yapılır.
- Interaction, kapı açma veya eşya toplama gibi birbirinden bağımsız mekanikleri ortak bir etkileşim altyapısı üzerinden yönetmeni sağlayabilir. Böylece her nesne için oyuncunun etkileşim algılama sistemini baştan yazmak yerine aynı altyapıyı farklı nesnelerde kullanabilirsin.
