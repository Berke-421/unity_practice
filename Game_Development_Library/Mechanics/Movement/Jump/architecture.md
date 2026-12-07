# Sistem Mimarisi
- Zıplama mekaniği doğrudan input, sound ve animator ile ilişikili olmalıdır.
- Bu durumu **kod ve unity arayüzü** olarak ikiye bölüyorum


## 1. önce karakter zıpladığı zaman bir kez daha havada zıplayamaz bunun için yerde mi diye kontrol mekanizması lazım. bunun için ya pyhsics ya da collission gerekli ama ben pyhsics yolunu seçiyorum

## 2. Input için new system olanını seçtim ve orada ayarlamayı yaptım

## 3. Sound için ayrı bir scripte bu işi halledip bir tane ses dosyası yükledim

## Şimdi önce unity arayüzünden bakalım

---

# Unity

## 1. Animator controlleri açınca karşımda idle ve move arasında bir state ilişkisi çıktı. Burada iki ihtimal var: ya idle iken zıplar ya da move iken zıplar. iki state de jump durumuna bağlı olup ikisinin geçiş şartları aynı olmalı. bunun için bool seçip jump true dedim. daha öncesinde trigger denedim ama saapıttığı için bool tercih ettim

## 2. olay sadece jump ile sınırlı kalmamalı. çünkü jump sadece zıplama animasyonudur, havada kaldığında fall animasyonu çalışmalıdır. jump'tan hemen fall animasyonuna geçişi ayarladım ve jump'ı has exit time open yaptım. fall true olduğu an jump false oluyor

## 3. yere indiğimde fall'dan normal duruma geçmek gerek ama iki durum var: ya hareket halinde değilken yere inerse idle'a geçmeli, ya da hareket halindeyken move'a geçmeli. bu iki geçiş için iki ayır trigger oluşturdum.

---

# C#
## 1. inputtan bu tuş bilgisini alan değişkeni yazdım ve sadece 1 frame içinde algılayan ve bool döndüren bir metodu bu değişkene atadım update içinde

## 2. eğer tuşa basarsa zıplama metodunu çalıştıran şartı movement içine yazdım. bu zıplama metodu içinde gerekli işlemler var ve en önemlisi jump animasyonunu başlatır. bu metot içinde şart var => eğer yerdeyse çalışır, aksi takdirde çalışmaz

## 3. zıplamanın olduğu frame'de iki farklı senaryo vardır: yerdeyse ve yerde değilse. havaya çıkarsa havada olduğu bilgisini tutan ayrı bir değişken çok yardımcı olacaktır. zıplayınca bu havada mı bilgisi true olur ve fall animasyonu çalışır

## yere indiğinde yerde mi sorusu false olur ve ikinci durumu kontrol eder: 

## Aynı zamanda PlayerJump oluşturup zıplama içini onu yazarken PllayerAnimatorController.cs'ye jump'in animasyon yönetimini aktardım



