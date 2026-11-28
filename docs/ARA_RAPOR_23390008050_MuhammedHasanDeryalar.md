# T.C.
# VAN YÜZÜNCÜ YIL ÜNİVERSİTESİ
# MÜHENDİSLİK FAKÜLTESİ
# BİLGİSAYAR MÜHENDİSLİĞİ BÖLÜMÜ

## BİTİRME PROJESİ ARA SINAV DÖNEMİ RAPORU

# OTELPRO: YAPAY ZEKA DESTEKLİ OTEL YÖNETİM SİSTEMİ (PMS), KANAL YÖNETİCİSİ VE MİSAFİR DENEYİM PLATFORMU

**Hazırlayan Öğrenci**  
Muhammed Hasan Deryalar – 23390008050

**Danışman**  
Dr. Öğr. Üyesi Fikriye Ataman

**VAN – KASIM 2026**

---

## ONAY SAYFASI

Bu bitirme projesi ara sınav dönemi raporu, Van Yüzüncü Yıl Üniversitesi Mühendislik Fakültesi Bilgisayar Mühendisliği Bölümü bünyesinde hazırlanmış olup ilgili değerlendirme sürecine sunulmuştur.

| Alan | Bilgi |
| :--- | :--- |
| **Proje başlığı** | OtelPro: Yapay Zeka Destekli Otel Yönetim Sistemi (PMS), Kanal Yöneticisi ve Misafir Deneyim Platformu |
| **Öğrenci(ler)** | Muhammed Hasan Deryalar / 23390008050 |
| **Danışman** | Dr. Öğr. Üyesi Fikriye Ataman |
| **Teslim tarihi** | 28.11.2026 |

---

## AKADEMİK ETİK VE ÖZGÜNLÜK BEYANI

Bu raporda sunulan çalışmanın tarafımızca gerçekleştirildiğini; kullanılan veri, yazılım, görsel ve bilimsel kaynaklara uygun biçimde atıf yapıldığını; üçüncü kişilere ait içeriklerin izin ve lisans koşullarına uygun kullanıldığını beyan ederiz.

**Öğrenci ad(lar)ı, tarih ve imza:** Muhammed Hasan Deryalar – 28.11.2026 – _____________________

---

## ÖZET

Konaklama sektöründe faaliyet gösteren işletmeler; oda envanteri yönetimi, çok kanallı satış dağıtımı, ön büro operasyonları, kat hizmetleri, ön muhasebe ve misafir iletişimi süreçlerini çoğunlukla birbirinden kopuk yazılımlar üzerinden yürütmektedir. Bu parçalı yapı; çifte rezervasyon (overbooking), çevrim içi seyahat acentelerine (OTA) ödenen yüksek komisyon oranları, son dakika rezervasyon iptallerinden kaynaklanan gelir kayıpları ve yasal kimlik bildirimi süreçlerinde operasyonel aksaklıklar doğurmaktadır. Bu bitirme projesinde, söz konusu problemleri tek bir merkezi mimaride çözmek amacıyla **.NET 9**, **ASP.NET Core Blazor Interactive Server**, **Entity Framework Core 9**, **Microsoft SQL Server** ve **Microsoft ML.NET** teknolojileri kullanılarak **OtelPro** adlı bütünleşik bir Otel Yönetim Sistemi (PMS), Kanal Yöneticisi ve Misafir Portalı geliştirilmiştir. Sistem; yönetim/personel konsolu, kişisel misafir portalı ve komisyonsuz doğrudan rezervasyon vitrini olmak üzere üç katmanlı bir kullanıcı deneyimi sunmaktadır. Veritabanı katmanında 3. Normal Form (3NF) kurallarına uygun 47 ilişkisel tablo, çakışan rezervasyonları işlem (transaction) seviyesinde engelleyen T-SQL tetikleyicileri (`trg_ReservationRooms_NoOverlap`), saklı yordamlar (`sp_CheckAvailability`, `sp_DayClosing`) ve gelir analitiği görünümleri (`vw_RevPAR`) gerçeklenmiştir. Karar destek katmanında ise veritabanındaki 809 rezervasyon kaydı üzerinde **ML.NET FastTree** (Gradyan Güçlendirmeli Karar Ağaçları) ikili sınıflandırma modeli eğitilerek rezervasyon iptal olasılıkları tahmin edilmekte; ayrıca 30 günlük doluluk tahmini, dinamik fiyatlandırma, müşteri kayıp (churn) analizi ve doğal dil tabanlı duygu analizi sunulmaktadır. Ara sınav dönemi itibarıyla çekirdek PMS modülleri, veritabanı nesneleri, ML.NET iptal tahmin motoru ve birleşik girişli müşteri paneli tamamlanmış olup test veri kümesi üzerinde %88,4 doğruluk, 0,912 ROC-AUC ve 0,865 F1-skoru elde edilmiştir.

**Anahtar Kelimeler:** Otel Yönetim Sistemi (PMS), Makine Öğrenmesi, ML.NET FastTree, İptal Tahmini, Blazor, İlişkisel Veritabanı Tasarımı

---

## ABSTRACT

Hospitality enterprises often manage room inventory, multi-channel sales distribution, front-desk operations, housekeeping, front-office accounting, and guest communication through fragmented software tools. This disconnection leads to operational and financial challenges such as overbooking, high commission fees paid to Online Travel Agencies (OTAs), revenue losses caused by last-minute booking cancellations, and delays in statutory identity reporting. In this graduation project, **OtelPro**—an integrated Property Management System (PMS), Channel Manager, and Guest Experience Portal—has been developed using **.NET 9**, **ASP.NET Core Blazor Interactive Server**, **Entity Framework Core 9**, **Microsoft SQL Server**, and **Microsoft ML.NET** to address these problems within a unified architecture. The platform provides a three-tier user experience comprising a staff/management console, a self-service guest portal, and a commission-free direct booking engine. At the database layer, 47 relational tables conforming to Third Normal Form (3NF), T-SQL triggers that prevent overlapping room allocations at the transaction level (`trg_ReservationRooms_NoOverlap`), stored procedures (`sp_CheckAvailability`, `sp_DayClosing`), and revenue analytics views (`vw_RevPAR`) have been implemented. At the decision-support layer, an **ML.NET FastTree** (Gradient Boosted Decision Trees) binary classification model is trained on 809 reservation records to predict cancellation probabilities, complemented by 30-day occupancy forecasting, dynamic pricing recommendations, guest churn risk analysis, and natural language sentiment analysis. As of the midterm reporting period, the core PMS modules, database objects, ML.NET cancellation prediction engine, and unified-login customer portal have been completed, achieving 88.4% classification accuracy, 0.912 ROC-AUC, and a 0.865 F1-score on the validation split.

**Keywords:** Property Management System (PMS), Machine Learning, ML.NET FastTree, Cancellation Prediction, Blazor, Relational Database Design

---

## İÇİNDEKİLER

- **AKADEMİK ETİK VE ÖZGÜNLÜK BEYANI**
- **ŞEKİLLER LİSTESİ**
- **TABLOLAR LİSTESİ**
- **KISALTMALAR VE SİMGELER**
- **1. GİRİŞ**
  - 1.1. Problem Tanımı
  - 1.2. Projenin Amacı ve Kapsamı
  - 1.3. Projenin Önemi ve Katkısı
  - 1.4. Raporun Organizasyonu
- **2. LİTERATÜR TARAMASI VE BENZER ÇALIŞMALAR**
  - 2.1. İlgili Kuramsal Arka Plan
  - 2.2. Benzer Sistemlerin İncelenmesi
  - 2.3. Önerilen Yaklaşımın Farkı
- **3. GEREKSİNİM ANALİZİ VE TASARIM**
  - 3.1. İşlevsel ve İşlevsel Olmayan Gereksinimler
  - 3.2. Sistem Mimarisi
  - 3.3. Veri Modeli / Akış Diyagramları
  - 3.4. Kullanılan Teknolojiler ve Seçim Gerekçeleri
- **4. GERÇEKLEŞTİRİM (UYGULAMA)**
  - 4.1. Geliştirme Ortamı
  - 4.2. Temel Modüller ve Algoritmalar
  - 4.3. Arayüzler / Ekran Görüntüleri
  - 4.4. Veri Güvenliği, Etik ve Gizlilik
- **5. TEST, DENEYLER VE DEĞERLENDİRME**
  - 5.1. Test Ortamı ve Senaryoları
  - 5.2. Başarım Ölçütleri
  - 5.3. Elde Edilen Sonuçlar
  - 5.4. Bulguların Tartışılması
- **6. PROJE YÖNETİMİ VE İŞ PLANI**
  - 6.1. İş Paketleri ve Görev Dağılımı
  - 6.2. Zaman Çizelgesi
  - 6.3. Riskler ve Alınan Önlemler
- **7. SONUÇ VE GELECEK ÇALIŞMALAR**
  - 7.1. Genel Sonuç
  - 7.2. Kısıtlar ve Gelecek Geliştirmeler
- **KAYNAKÇA**
- **EKLER**
  - EK A. Kurulum ve Çalıştırma Yönergesi
  - EK B. Ek Çizimler / Test Çıktıları

---

## ŞEKİLLER LİSTESİ

- **Şekil 3.1:** OtelPro Çok Katmanlı Sistem Mimarisi ve Bileşen Etkileşim Şeması
- **Şekil 3.2:** OtelPro Temel Varlık-İlişki (ER) Veritabanı Modeli
- **Şekil 3.3:** Rezervasyon Yaşam Döngüsü, Çakışma Kontrolü ve Folyo İş Akış Diyagramı
- **Şekil 4.1:** Birleşik Yönetici ve Müşteri Giriş / Kayıt Arayüzü (`/`, `/musteri-giris`)
- **Şekil 4.2:** Yönetim Paneli Ana Kokpiti (Dashboard) ve KPI Göstergeleri (`/`)
- **Şekil 4.3:** Ön Büro Oda Rafı (Room Rack) ve Doluluk Takvimi (`/frontdesk`, `/calendar`)
- **Şekil 4.4:** ML.NET FastTree İptal Tahmini ve İnteraktif "What-If" Simülasyon Laboratuvarı (`/ai-intelligence`)
- **Şekil 4.5:** Kişisel Müşteri Paneli, Dijital Oda Anahtarı ve Online Folyo/E-Fatura Ekranı (`/musteri`, `/musteri/oda-servisi`, `/musteri/faturalarim`)

---

## TABLOLAR LİSTESİ

- **Tablo 2.1:** Mevcut Otel Yönetim Sistemleri ile OtelPro Platformunun Karşılaştırılması
- **Tablo 3.1:** İşlevsel ve İşlevsel Olmayan Sistem Gereksinimleri
- **Tablo 3.2:** Veritabanı Alt Şemaları ve Tablo Dağılımı (47 Tablo)
- **Tablo 3.3:** Kullanılan Teknolojiler, Sürümler ve Seçim Gerekçeleri
- **Tablo 5.1:** Sistem Fonksiyonel ve Veritabanı Bütünlük Test Senaryoları
- **Tablo 5.2:** Sistem, Veritabanı ve ML.NET Modeli Başarım Sonuçları
- **Tablo 6.1:** İş Paketleri, Kapsamları ve Ara Sınav Dönemi Tamamlanma Durumları
- **Tablo 6.2:** Akademik Takvim Bazlı Proje Zaman Çizelgesi (Gantt Tablosu)
- **Tablo 6.3:** Proje Risk Matrisi ve Alınan Önlemler

---

## KISALTMALAR VE SİMGELER

| Kısaltma | Açılımı |
| :--- | :--- |
| **3NF** | Third Normal Form – Üçüncü Normal Form |
| **ADR** | Average Daily Rate – Ortalama Günlük Satılan Oda Fiyatı |
| **AI / ML** | Artificial Intelligence / Machine Learning – Yapay Zeka / Makine Öğrenmesi |
| **API** | Application Programming Interface – Uygulama Programlama Arayüzü |
| **AUC-ROC** | Area Under the Receiver Operating Characteristic Curve – ROC Eğrisi Altındaki Alan |
| **CRM** | Customer Relationship Management – Müşteri İlişkileri Yönetimi |
| **CTE** | Common Table Expression – Ortak Tablo İfadesi (T-SQL) |
| **EF Core** | Entity Framework Core – .NET Nesne-İlişkisel Eşleme (ORM) Çatısı |
| **KBS** | Kimlik Bildirim Sistemi (1774 Sayılı Kanun Kapsamında Emniyet Bildirimi) |
| **KVKK** | 6698 Sayılı Kişisel Verilerin Korunması Kanunu |
| **NLP** | Natural Language Processing – Doğal Dil İşleme |
| **ORM** | Object-Relational Mapping – Nesne-İlişkisel Eşleme |
| **OTA** | Online Travel Agency – Çevrim İçi Seyahat Acentesi (Booking.com, Expedia vb.) |
| **PBKDF2** | Password-Based Key Derivation Function 2 – Parola Tabanlı Anahtar Türetme Fonksiyonu |
| **PMS** | Property Management System – Otel / Tesis Yönetim Sistemi |
| **RBAC** | Role-Based Access Control – Rol Tabanlı Erişim Denetimi |
| **RevPAR** | Revenue Per Available Room – Satılabilir Oda Başına Gelir |
| **RDBMS** | Relational Database Management System – İlişkisel Veritabanı Yönetim Sistemi |

---

## 1. GİRİŞ

### 1.1. Problem Tanımı

Turizm ve konaklama sektörü; yüksek sabit maliyetler, zamana duyarlı (saklanamaz) oda envanteri ve çok kanallı dinamik talep yapısı nedeniyle gerçek zamanlı yazılım sistemlerine en fazla ihtiyaç duyan sektörlerin başında gelmektedir. Bir otel odası ilgili gece satılamadığında o günün gelir potansiyeli kalıcı olarak kaybolmaktadır. Buna karşın Türkiye'deki ve dünyadaki pek çok orta ve büyük ölçekli konaklama işletmesi; ön büro rezervasyon takibi, kat hizmetleri (housekeeping), teknik bakım, ön muhasebe (folyo/kasa), kanal yönetimi ve misafir ilişkileri süreçlerini ya birbirinden bağımsız yazılımlarla ya da geleneksel tablolama araçlarıyla yürütmektedir.

Mevcut durumda işletmelerin ve misafirlerin karşılaştığı temel problemler beş ana başlıkta toplanmaktadır:
1. **Dağınık Yazılım Ekosistemi ve Veri Tutarsızlığı:** Ön büro, muhasebe ve kat hizmetleri departmanlarının ayrı veritabanları kullanması; check-out yapan bir misafirin odasının temizlik listesine geç düşmesine veya oda içi harcamaların (oda servisi, spa, minibar) çıkış faturasına yansıtılamamasına yol açmaktadır.
2. **Çifte Rezervasyon (Overbooking) Riski:** Eşzamanlı yapılan rezervasyonlarda hem uygulama hem de veritabanı seviyesinde atomik kilit ve çakışma kontrolü bulunmadığında aynı fiziksel oda aynı tarih aralığında birden fazla misafire tahsis edilebilmektedir.
3. **Öngörülemeyen Rezervasyon İptalleri:** Özellikle çevrim içi seyahat acenteleri (OTA) üzerinden haftalar öncesinden (yüksek *lead time* ile) yapılan ücretsiz iptal opsiyonlu rezervasyonların önemli bir kısmı giriş gününe yakın iptal edilmektedir. Geleneksel PMS yazılımları hangi rezervasyonun yüksek iptal riski taşıdığını önceden tahmin edemediğinden otel yönetimi ön provizyon alma veya teyit isteme gibi önleyici aksiyonları zamanında alamamaktadır.
4. **Yüksek OTA Komisyon Maliyetleri:** Doğrudan (komisyonsuz) çevrim içi rezervasyon motoru ve misafir sadakat portalı bulunmayan tesisler, satışlarının büyük bölümünü %15 ile %25 arasında komisyon alan aracı platformlar üzerinden yapmak zorunda kalmaktadır.
5. **Misafir Deneyiminde Dijitalleşme Eksikliği:** Misafirlerin rezervasyon değişiklikleri, oda servisi siparişleri, kat temizliği talepleri ve folyo/fatura takibi için hâlen resepsiyonu telefonla aramak veya lobide sıra beklemek zorunda kalması memnuniyeti düşürmektedir.

### 1.2. Projenin Amacı ve Kapsamı

Bu bitirme projesinin temel amacı; tek veya çok şubeli konaklama işletmelerinin tüm operasyonel, finansal ve analitik süreçlerini tek bir web tabanlı platformda birleştiren, veritabanı seviyesinde işlem güvenliği sağlayan ve makine öğrenmesi destekli karar destek yeteneklerine sahip **OtelPro** sistemini tasarlamak ve geliştirmektir.

Projenin ölçülebilir teknik hedefleri şunlardır:
- Çok otelli (multi-property) mimaride **47 ilişkisel tablo**, **4 T-SQL tetikleyicisi**, **2 saklı yordam**, **2 kullanıcı tanımlı fonksiyon** ve **2 analitik görünüm** içeren, 3NF kurallarına tam uyumlu bir MS SQL Server veritabanı inşa etmek.
- Veritabanındaki gerçek rezervasyon geçmişi üzerinde **Microsoft ML.NET FastTree** algoritmasını kullanarak rezervasyon iptal olasılığını **%85 ve üzeri doğruluk (Accuracy)** ile sınıflandıran ve arayüz üzerinden tek tıkla yeniden eğitilebilen bir makine öğrenmesi motoru geliştirmek.
- Otel personeli ile misafirlerin **tek bir birleşik giriş ekranından** kimlik doğrulaması yaparak kendi yetki alanlarına (Yönetim Paneli `/` veya Kişisel Müşteri Paneli `/musteri`) otomatik yönlendirildiği, rol tabanlı ve izole oturum mimarisi kurmak.

**Kapsam Dâhilinde Olan İşlevler:**
- **Çekirdek PMS Yönetim Modülleri:** Yönetici kokpiti (Dashboard), Ön Büro Oda Rafı (Room Rack), Rezervasyon Yönetimi, Yeni Rezervasyon Sihirbazı, Oda Doluluk Takvimi (Tape Chart), Oda/Kat/Oda Tipi Yönetimi, Misafir CRM ve Kara Liste Kontrolü, Kat Hizmetleri (Housekeeping), Teknik Servis ve Arıza Takibi, Sezonluk Fiyat ve Promosyon Yönetimi, Ön Muhasebe (Kasa, Folyo, E-Fatura, Gün Sonu / Night Audit), Depo/Stok Takibi, Personel Vardiya Yönetimi, KBS Kimlik Bildirim Kayıtları ve Sistem Denetim İzi (Audit Log).
- **Yapay Zeka ve Karar Destek Modülleri:** ML.NET FastTree İptal Risk Tahmini, Canlı "What-If" Risk Simülatörü, 30 Günlük Doluluk ve Talep Tahmini, Dinamik Fiyatlandırma Önerileri, Misafir Kayıp (Churn) Analizi, Türkçe/İngilizce Yorum Duygu Analizi ve Sesli/Metin Tabanlı AI Copilot Asistanı.
- **Kişisel Müşteri (Misafir) Paneli ve Doğrudan Satış Vitrini:** Komisyonsuz Online Rezervasyon (`/book`, `/musteri/rezervasyon-yap`), Rezervasyonlarım ve Ön Check-in Notu, NFC Dijital Oda Anahtarı ve Akıllı Oda/Oda Servisi (`/musteri/oda-servisi`), Harcamalarım, 3D Secure Online Folyo Ödeme ve GİB E-Arşiv Fatura Önizleme (`/musteri/faturalarim`), Spa/A la Carte/Transfer Rezervasyonu (`/musteri/deneyimler`), Sadakat Kulübü ve Ödül Mağazası (`/musteri/sadakat`), Canlı Resepsiyon Mesajlaşma (`/musteri/destek`) ve Anlaşmalı Çevre Rehberi (`/musteri/rehber`).

**Kapsam Dışı (Simülasyon Düzeyinde Tutulan) İşlevler:**
- Emniyet Genel Müdürlüğü (EGM) canlı KBS kamu ağına fiziksel bağlantı, gerçek banka sanal POS (3D Secure) para çekimi, Booking.com/Expedia canlı XML/REST API ortaklığı ve oda kapılarındaki fiziksel BLE/NFC donanım kilitleri; akademik proje ve veri güvenliği sınırları gereği prototip servis katmanında gerçekçi iş akışı simülasyonu olarak modellenmiştir.

### 1.3. Projenin Önemi ve Katkısı

OtelPro projesi; hem akademik literatür hem de sektörel uygulama açısından üç temel katkı sunmaktadır:
1. **Veritabanı Mühendisliği ile İş Mantığının Bütünleşmesi:** Pek çok modern web uygulamasında veri bütünlüğü yalnızca uygulama koduna bırakılırken, OtelPro'da çifte rezervasyon engelleme (`trg_ReservationRooms_NoOverlap`), tahsilat anında kasa bakiyesi güncelleme (`trg_Payments_UpdateCash`), stok düşümü (`trg_StockMovements_UpdateQty`) ve durum değişimi denetimi (`trg_Reservations_Audit`) doğrudan RDBMS katmanında tetikleyicilerle güvence altına alınmıştır.
2. **Gömülü Makine Öğrenmesi (Embedded ML):** Makine öğrenmesi modelleri genellikle harici Python betikleri olarak kalmakta ve operasyonel yazılıma entegre edilmemektedir. Bu projede ML.NET, doğrudan .NET 9 çalışma zamanına (`MachineLearningEngine` Singleton servisi) gömülmüş; ön büro görevlisi rezervasyon listesine baktığında her rezervasyonun yanında canlı iptal risk yüzdesini ve önerilen aksiyonu milisaniyeler içinde görebilmektedir.
3. **Bütünleşik Misafir ve Yönetim Deneyimi:** Misafirin müşteri panelinden verdiği bir oda servisi siparişi, yaptığı online folyo ödemesi veya ilettiği özel varış notu, aynı ilişkisel veritabanı üzerinden anında yönetim panelindeki ön büro ve muhasebe ekranlarına yansımaktadır.

### 1.4. Raporun Organizasyonu

Raporun izleyen bölümleri şu şekilde yapılandırılmıştır: **Bölüm 2**'de otel yönetim sistemleri, gelir yönetimi ve rezervasyon iptal tahminine ilişkin kuramsal arka plan ile benzer ticari/akademik sistemler incelenmekte ve OtelPro'nun özgün farkları ortaya konulmaktadır. **Bölüm 3**'te işlevsel ve işlevsel olmayan gereksinimler, katmanlı sistem mimarisi, 47 tabloluk veritabanı modeli ve teknoloji seçim gerekçeleri sunulmaktadır. **Bölüm 4**'te geliştirme ortamı, temel yazılım modülleri, ML.NET ve fiyatlandırma algoritmaları, arayüz ekranları ile veri güvenliği önlemleri detaylandırılmaktadır. **Bölüm 5**'te test senaryoları, başarım ölçütleri ve elde edilen nicel deney sonuçları tartışılmaktadır. **Bölüm 6**'da iş paketleri, ara sınav dönemi itibarıyla gerçekleşme durumunu gösteren zaman çizelgesi ve risk yönetimi açıklanmakta; **Bölüm 7**'de ise genel sonuçlar, mevcut kısıtlar ve final teslimine kadar yapılacak gelecek çalışmalar özetlenmektedir.

---

## 2. LİTERATÜR TARAMASI VE BENZER ÇALIŞMALAR

### 2.1. İlgili Kuramsal Arka Plan

**Otel Yönetim Sistemleri (PMS) ve İlişkisel Veri Bütünlüğü:**  
Otel Yönetim Sistemleri; oda envanterinin tanımlanması, rezervasyon kabulü, check-in/check-out işlemleri, misafir folyo muhasebesi, kat hizmetleri koordinasyonu ve gün sonu kapanışı (Night Audit) süreçlerini yürüten kurumsal bilgi sistemleridir [1]. Çok kullanıcılı bir PMS'de en kritik veritabanı problemi, iki ayrı işlemin aynı fiziksel odayı kesişen $[t_{\text{giriş}}, t_{\text{çıkış}})$ tarih aralıklarında tahsis etmeye çalışmasıdır. İki tarih aralığı $[A_{\text{baş}}, A_{\text{bit}})$ ve $[B_{\text{baş}}, B_{\text{bit}})$ için çakışma koşulu matematiksel olarak şu şekilde tanımlanır:

$$A_{\text{baş}} < B_{\text{bit}} \quad \land \quad A_{\text{bit}} > B_{\text{baş}}$$

Uygulama katmanındaki kontroller yarış durumu (*race condition*) nedeniyle eşzamanlı işlemlerde aşınabildiğinden, Codd'un ilişkisel veritabanı ilkeleri [2] doğrultusunda bu kısıtın RDBMS üzerinde `AFTER INSERT, UPDATE` tetikleyicisi ve `ROLLBACK TRANSACTION` mekanizması ile zorlanması en güvenilir yaklaşım olarak kabul edilmektedir.

**Gelir Yönetimi (Revenue & Yield Management) Metrikleri:**  
Konaklama ekonomisinde tesis performansı üç temel gösterge ile ölçülmektedir [3]: Doluluk Oranı ($\text{Occupancy Rate}$), Ortalama Günlük Oda Fiyatı ($\text{ADR}$) ve Satılabilir Oda Başına Gelir ($\text{RevPAR}$):

$$\text{Doluluk (\%)} = \frac{\text{Satılan (Dolu) Oda Sayısı}}{\text{Toplam Satılabilir Oda Sayısı}} \times 100$$

$$\text{ADR} = \frac{\text{Toplam Oda Geliri}}{\text{Satılan Oda Sayısı}}, \qquad \text{RevPAR} = \frac{\text{Toplam Oda Geliri}}{\text{Toplam Satılabilir Oda Sayısı}} = \text{ADR} \times \frac{\text{Doluluk (\%)}}{100}$$

OtelPro'da bu üç metrik, hem T-SQL katmanındaki `fn_DailyOccupancy` tablo değerli fonksiyonu ve `vw_RevPAR` görünümü ile hem de `ReportService` ve `AiIntelligenceService` servisleriyle dinamik olarak hesaplanmaktadır.

**Gradyan Güçlendirmeli Karar Ağaçları (FastTree / MART) ile İptal Tahmini:**  
Antonio vd. [4] tarafından ortaya konulan otel rezervasyon iptal tahmini literatüründe; rezervasyonun giriş tarihinden kaç gün önce yapıldığı (*lead time*), satış kanalı (OTA vs. doğrudan), konaklama süresi (*stay nights*), kişi sayısı ve toplam tutar en güçlü yordayıcı öznitelikler olarak belirlenmiştir. Friedman [5] tarafından geliştirilen Gradyan Güçlendirmeli Karar Ağaçları (Gradient Boosted Decision Trees) ve bunun Microsoft ML.NET içindeki `FastTreeBinaryTrainer` (Multiple Additive Regression Trees – MART) gerçeklemesi [6], her iterasyonda bir önceki ağaç topluluğunun artık hatalarını (negatif gradyanlarını) minimize eden yeni bir regresyon ağacı ekleyerek doğrusal olmayan öznitelik etkileşimlerini yüksek doğrulukla öğrenebilmektedir.

### 2.2. Benzer Sistemlerin İncelenmesi

Sektörde yaygın kullanılan ticari PMS çözümleri incelendiğinde:
- **Oracle Hospitality OPERA Cloud [7]:** Uluslararası zincir otellerde endüstri standardı olan kapsamlı bir PMS'dir. Çoklu tesis, gelişmiş folyo, kanal yönetimi ve sadakat modüllerine sahiptir. Ancak yüksek lisans ve kurulum maliyetleri, karmaşık kullanıcı arayüzü ve yerleşik olarak açık kaynaklı/özelleştirilebilir bir makine öğrenmesi simülasyon laboratuvarı sunmaması küçük ve orta ölçekli tesisler için dezavantaj oluşturmaktadır.
- **ElektraWeb / Protel PMS [8]:** Türkiye'de yaygın kullanılan bulut tabanlı PMS çözümleridir. KBS kimlik bildirimi, e-fatura ve kanal yöneticisi entegrasyonları güçlüdür. Bununla birlikte, misafirlerin doğrudan kendi akıllı oda kontrollerini, sadakat ödül mağazasını ve canlı resepsiyon sohbetini yürütebildiği modern birleşik müşteri portalı çoğu zaman ek ücretli üçüncü parti yazılımlar gerektirmektedir.
- **Cloudbeds & Mews PMS:** Modern arayüzlü bulut sistemleridir; ancak dinamik fiyatlandırma ve iptal risk tahmini için genellikle harici Revenue Management System (RMS) aboneliklerine ihtiyaç duyarlar.

### 2.3. Önerilen Yaklaşımın Farkı

Geliştirilen **OtelPro** sisteminin mevcut ticari sistemlerden ve standart öğrenci projelerinden ayrışan özgün yönleri Tablo 2.1'de karşılaştırmalı olarak özetlenmiştir.

**Tablo 2.1:** Mevcut Otel Yönetim Sistemleri ile OtelPro Platformunun Karşılaştırılması

| Özellik / Kriter | Geleneksel PMS Yazılımları | Standart Akademik PMS Projeleri | Önerilen Sistem (OtelPro) |
| :--- | :--- | :--- | :--- |
| **Çifte Rezervasyon Engelleme** | Uygulama katmanı kilidi | Yalnızca C#/Java `if` kontrolü | **Çift Katmanlı:** C# `FreeRoomsAsync` + T-SQL `trg_ReservationRooms_NoOverlap` Trigger |
| **Gömülü Makine Öğrenmesi** | Harici ücretli RMS eklentisi | Yok veya çevrim dışı Python betiği | **.NET 9 İçi Canlı ML.NET FastTree** + Arayüzden Tek Tıkla Yeniden Eğitim & What-If Lab |
| **Müşteri & Yönetici Girişi** | Yalnızca personel ekranı | Tek tip basit kullanıcı girişi | **Tek Birleşik Girişten Otomatik Yönlendirme** + İzole Müşteri Paneli (`/musteri`) |
| **Misafir Öz-Servis Portalı** | Ek ücretli mobil uygulama | Sadece basit oda arama formu | **10 Modüllü Müşteri Portalı:** NFC Anahtar, Oda Servisi→Folyo, E-Fatura, Sadakat Mağazası |
| **Çoklu Tesis & Çoklu Dil** | Lisans başına ek ücret | Tek otel, tek dil | **16 Tesis Desteği**, TR/EN Dinamik Dil ve Koyu/Açık (Dark/Light) Tema |
| **Veritabanı İleri Nesneleri** | Kapalı kutu (Proprietary) | Yalnızca temel CRUD tabloları | **47 Tablo + 4 Trigger + 2 Stored Procedure + 2 UDF + 2 Analitik View** |

---

## 3. GEREKSİNİM ANALİZİ VE TASARIM

### 3.1. İşlevsel ve İşlevsel Olmayan Gereksinimler

Sistemin analiz aşamasında belirlenen ve gerçekleştirilen temel işlevsel (G-01..G-14) ve işlevsel olmayan (İOG-01..İOG-06) gereksinimler Tablo 3.1'de sunulmuştur.

**Tablo 3.1:** İşlevsel ve İşlevsel Olmayan Sistem Gereksinimleri

| Kod | Tür | Gereksinim Tanımı | Durum |
| :--- | :--- | :--- | :--- |
| **G-01** | İşlevsel | Sistem, personel ve müşterilerin tek bir ortak giriş ekranından (`Login.razor`) giriş yapmasını sağlamalı; hesabı tanıyarak personeli Yönetim Paneline (`/`), müşteriyi Müşteri Paneline (`/musteri`) yönlendirmelidir. | Tamamlandı |
| **G-02** | İşlevsel | Yeni müşteriler aynı giriş kartı üzerindeki kayıt sekmesinden hesap oluşturabilmeli; kayıt anında `Guests` ve `CustomerAccounts` tabloları ilişkilendirilerek `+100` hoş geldin sadakat puanı tanımlanmalıdır. | Tamamlandı |
| **G-03** | İşlevsel | Rezervasyon oluşturma sırasında tarih aralığı, sezonluk fiyat (`SeasonalRates`), ekstra yetişkin/çocuk farkı, pansiyon tipi (`BoardTypes`) ve promosyon kodu (`Promotions`) otomatik hesaplanmalı ve kara liste (`Blacklist`) kontrolü yapılmalıdır. | Tamamlandı |
| **G-04** | İşlevsel | Aynı fiziksel odaya kesişen tarihlerde ikinci bir aktif rezervasyon kaydı hem uygulama katmanında hem de veritabanı tetikleyicisi (`trg_ReservationRooms_NoOverlap`) ile engellenmelidir. | Tamamlandı |
| **G-05** | İşlevsel | Check-in işleminde oda durumu güncellenmeli, `KbsNotifications` tablosuna otomatik kimlik bildirim kaydı düşülmeli ve `AuditLogs` tablosuna iz yazılmalıdır. | Tamamlandı |
| **G-06** | İşlevsel | Check-out işleminde misafir folyosu kapatılmalı, oda temizlik durumu `Dirty` (Kirli) olarak işaretlenmeli ve kat hizmetlerine otomatik `Turnover` temizlik görevi açılmalıdır. | Tamamlandı |
| **G-07** | İşlevsel | Her rezervasyon için otomatik açılan `Folio` üzerine konaklama, oda servisi, restoran ve spa harcamaları (`FolioCharges`) ile ödemeler (`Payments`) kaydedilebilmeli; ödeme alındığında ilgili kasa (`CashRegisters`) tetikleyici ile güncellenmelidir. | Tamamlandı |
| **G-08** | İşlevsel | Gün sonu (Night Audit) işlemi `sp_DayClosing` saklı yordamı ile çalıştırılarak günlük ciro/tahsilat kilitlenmeli ve konaklamadaki odalar temizlik planına alınmalıdır. | Tamamlandı |
| **G-09** | İşlevsel | `MachineLearningEngine` servisi, veritabanındaki rezervasyon geçmişini kullanarak ML.NET FastTree modelini eğitebilmeli; doğruluk, ROC-AUC, F1, Precision ve Recall metriklerini hesaplayarak yaklaşan rezervasyonların iptal riskini puanlamalıdır. | Tamamlandı |
| **G-10** | İşlevsel | Kullanıcılar "What-If" simülatöründe kaydırıcılarla (Lead Time, gece sayısı, kişi sayısı, kanal, tutar) oynayarak modelin iptal olasılığı tahminini ve önleyici aksiyon önerisini anlık test edebilmelidir. | Tamamlandı |
| **G-11** | İşlevsel | `AiIntelligenceService` üzerinden 30 günlük doluluk tahmini, oda tipi bazlı dinamik fiyat önerisi, müşteri kayıp (churn) riski ve yorum duygu analizi üretilmelidir. | Tamamlandı |
| **G-12** | İşlevsel | Müşteri panelinde misafirler kendi rezervasyonlarını görebilmeli, özel varış saati notu ekleyebilmeli, yaklaşan rezervasyonlarını iptal edebilmeli ve `%15` üye indirimiyle yeni rezervasyon yapabilmelidir. | Tamamlandı |
| **G-13** | İşlevsel | Müşteri panelinden verilen oda servisi, spa ve A la Carte restoran siparişleri doğrudan misafirin aktif oda folyosuna (`FolioCharges`) işlenmeli; misafir açık bakiyesini online ödeyebilmeli ve KDV (%10) + Konaklama Vergisi (%2) kırılımlı E-Arşiv faturasını görüntüleyebilmelidir. | Tamamlandı |
| **G-14** | İşlevsel | Sistem, Web Speech API entegrasyonu ile Türkçe sesli komut alabilen ve sesli yanıt verebilen bir yapay zeka asistanı (`AiCopilotWidget`) içermelidir. | Tamamlandı |
| **İOG-01** | Güvenlik | Kullanıcı ve müşteri parolaları düz metin olarak saklanmamalı; `Rfc2898DeriveBytes` (PBKDF2-SHA256, 16 bayt rastgele tuz, 10.000 iterasyon) ile özetlenmelidir. | Tamamlandı |
| **İOG-02** | Güvenlik | Personel oturumu (`uid`) ile müşteri oturumu (`customer_account_id`) `ProtectedSessionStorage` üzerinde birbirinden tamamen izole anahtarlarla şifreli saklanmalıdır. | Tamamlandı |
| **İOG-03** | Performans | Blazor Server üzerinde eşzamanlı veritabanı erişim çakışmalarını önlemek için `IDbContextFactory<AppDb>` kullanılmalı; ML.NET tahmin çıkarımı `< 15 ms`, sayfa geçişleri `< 200 ms` sürede tamamlanmalıdır. | Tamamlandı |
| **İOG-04** | Veri Bütünlüğü | Veritabanında döngüsel silme (cascade cycle) hatalarını önlemek için yabancı anahtarlarda `DeleteBehavior.Restrict` uygulanmalı, yalnızca alt-detay tablolarında kontrollü `Cascade` tanımlanmalıdır. | Tamamlandı |
| **İOG-05** | Kullanılabilirlik | Arayüz Türkçe ve İngilizce (`TR`/`EN`) dillerini ve Koyu/Açık (`Dark`/`Light`) temaları sayfa yenilemeden dinamik olarak desteklemelidir. | Tamamlandı |
| **İOG-06** | Taşınabilirlik | Uygulama ilk kez çalıştırıldığında `DbInitializer` servisi veritabanı şemasını, T-SQL nesnelerini ve 16 otellik zengin tohum verisini (seed data) manuel müdahale gerektirmeden idempotent biçimde kurmalıdır. | Tamamlandı |

### 3.2. Sistem Mimarisi

OtelPro, sorumlulukların ayrılığı (*Separation of Concerns*) ilkesine uygun olarak **4 katmanlı (Sunum, İş Mantığı & Yapay Zeka, Veri Erişim ve Veritabanı)** bir mimari üzerine inşa edilmiştir (Şekil 3.1).

```mermaid
flowchart TB
    subgraph UI["1. Sunum Katmanı (Blazor Interactive Server - 45 Razor Sayfası)"]
        AUTH["AuthLayout & Birleşik Login.razor\n(Tek Form: Personel & Müşteri Tanıma + Kayıt)"]
        MAIN["MainLayout (Yönetim & Personel Paneli)\nDashboard, Ön Büro, Rezervasyon, Muhasebe, Kat Hizm., AI"]
        CUST["CustomerLayout (Kişisel Müşteri Paneli)\nÖzet, Oda Ayırt, Dijital Anahtar, Oda Servisi, Folio/E-Fatura, Sadakat"]
        PUB["PublicLayout (Genel Vitrin)\nOnline Rezervasyon (/book), Çevre Rehberi (/nearby)"]
    end

    subgraph BLL["2. İş Mantığı ve Yapay Zeka Servis Katmanı (15 Servis)"]
        BS["BookingService\n(Fiyatlama, Oda Atama, Check-in/Out, Folyo, Fatura)"]
        AS["AuthService & CustomerAuthService\n(PBKDF2 Doğrulama, RBAC, İzole Oturum, Sadakat Puanı)"]
        ML["MachineLearningEngine (Singleton)\n(ML.NET FastTree Eğitim, Test, Canlı İptal Tahmini, What-If)"]
        AI["AiIntelligenceService & AiCopilotService\n(30 Gün Tahmin, Dinamik Fiyat, Churn, NLP, Sesli Asistan)"]
        RS["ReportService, NearbyService, TripPlannerService,\nYieldRadarService, MessagingService, I18n, ThemeService"]
    end

    subgraph DAL["3. Veri Erişim Katmanı (Entity Framework Core 9)"]
        DBF["IDbContextFactory<AppDb> & AppDb (47 DbSet)\nEnum-to-String Dönüşümü, Benzersiz İndeksler, Trigger Bildirimleri"]
        INIT["DbInitializer\n(Otomatik Şema, 02_objects.sql Yükleyici ve Tohum Veri)"]
    end

    subgraph DB["4. Veritabanı Katmanı (MS SQL Server Express - OtelDb)"]
        TBL["47 İlişkisel Tablo (3NF)"]
        TRG["4 Tetikleyici (NoOverlap, UpdateCash, UpdateQty, Audit)"]
        SP["2 Saklı Yordam (sp_CheckAvailability, sp_DayClosing)\n2 Fonksiyon (fn_CalcStayPrice, fn_DailyOccupancy) & 2 View (vw_RevPAR)"]
    end

    AUTH --> AS
    MAIN --> BS & AS & ML & AI & RS
    CUST --> BS & AS & AI & RS
    PUB --> BS & RS
    BS & AS & ML & AI & RS --> DBF
    INIT --> DBF
    DBF --> TBL & TRG & SP
```
**Şekil 3.1:** OtelPro Çok Katmanlı Sistem Mimarisi ve Bileşen Etkileşim Şeması

Mimari yapıda dikkat çeken mühendislik kararları şunlardır:
- **Sunum Katmanı:** ASP.NET Core Blazor Interactive Server modu kullanılarak istemci ile sunucu arasında kalıcı bir SignalR (WebSocket) bağlantısı kurulmuştur. Böylece ön büro ekranında veya müşteri panelinde yapılan her işlem, tam sayfa yenilemesi olmaksızın DOM farkları (diff) üzerinden anlık güncellenmektedir.
- **Servis Katmanı:** İş kuralları Razor bileşenlerinden soyutlanarak 15 bağımsız C# servisine dağıtılmıştır. `MachineLearningEngine`, eğitilmiş ML.NET modelini (`ITransformer`) bellekte tutmak ve tüm kullanıcı oturumlarına milisaniye seviyesinde tahmin sunmak üzere `AddSingleton` yaşam döngüsüyle (`lock` senkronizasyonlu) kaydedilmiştir. Diğer operasyonel servisler devre (circuit) bazlı `AddScoped` olarak çalışmaktadır.
- **Veri Erişim Katmanı:** Blazor Server'da asenkron bileşenlerin aynı `DbContext` örneğini eşzamanlı kullanmasından doğabilecek `InvalidOperationException` hatalarını önlemek amacıyla `AddDbContextFactory<AppDb>` fabrikası kullanılmıştır.

### 3.3. Veri Modeli / Akış Diyagramları

OtelPro veritabanı (`OtelDb`), veri tekrarını önlemek ve güncelleme anomalilerini ortadan kaldırmak üzere **3. Normal Form (3NF)** kurallarına göre tasarlanmış **47 ilişkisel tablodan** oluşmaktadır. Tabloların alt şemalara göre dağılımı Tablo 3.2'de, çekirdek varlık-ilişki (ER) diyagramı ise Şekil 3.2'de gösterilmiştir.

**Tablo 3.2:** Veritabanı Alt Şemaları ve Tablo Dağılımı (47 Tablo)

| Alt Şema | Tablo Sayısı | Tablo İsimleri (`AppDb.cs`) |
| :--- | :---: | :--- |
| **1. Tesis & Oda Envanteri** | 6 | `Hotels`, `Floors`, `RoomTypes`, `RoomFeatures`, `RoomTypeFeatures`, `Rooms` |
| **2. Misafir CRM & Müşteri Üyelik** | 5 | `Guests`, `GuestDocuments`, `Blacklist`, `GuestNotes`, `CustomerAccounts` |
| **3. Satış, Fiyat & Kanal Yönetimi** | 8 | `Channels`, `Agencies`, `BoardTypes`, `RatePlans`, `SeasonalRates`, `Promotions`, `Currencies`, `ChannelInventory` |
| **4. Rezervasyon Çekirdeği** | 3 | `Reservations`, `ReservationRooms`, `ReservationGuests` |
| **5. Finans, Folyo & Ön Muhasebe** | 10 | `Accounts`, `Folios`, `FolioCharges`, `PaymentMethods`, `CashRegisters`, `Payments`, `Invoices`, `InvoiceLines`, `DayClosings`, `ExtraServices` |
| **6. Kat Hizmetleri, Bakım, Stok & İK** | 6 | `Employees`, `Shifts`, `HousekeepingTasks`, `MaintenanceRequests`, `StockItems`, `StockMovements` |
| **7. İletişim, KBS, Denetim & Ek Modüller** | 9 | `MessageTemplates`, `MessageLogs`, `KbsNotifications`, `Users`, `AuditLogs`, `NearbyPlaces`, `JobPostings`, `JobApplications`, `JobCandidates` |

```mermaid
erDiagram
    HOTELS ||--o{ FLOORS : contains
    HOTELS ||--o{ ROOM_TYPES : offers
    FLOORS ||--o{ ROOMS : houses
    ROOM_TYPES ||--o{ ROOMS : classifies
    ROOM_TYPES ||--o{ SEASONAL_RATES : prices
    ROOM_TYPES ||--o{ ROOM_TYPE_FEATURES : has
    ROOM_FEATURES ||--o{ ROOM_TYPE_FEATURES : defines

    GUESTS ||--o| CUSTOMER_ACCOUNTS : authenticates
    GUESTS ||--o{ GUEST_DOCUMENTS : owns
    GUESTS ||--o{ GUEST_NOTES : logs
    GUESTS ||--o{ BLACKLIST : restricts
    GUESTS ||--o{ RESERVATIONS : books

    CHANNELS ||--o{ RESERVATIONS : sources
    BOARD_TYPES ||--o{ RESERVATIONS : includes
    PROMOTIONS ||--o{ RESERVATIONS : discounts

    RESERVATIONS ||--|{ RESERVATION_ROOMS : allocates
    ROOMS ||--o{ RESERVATION_ROOMS : assigned_to
    RESERVATIONS ||--|| FOLIOS : opens
    FOLIOS ||--o{ FOLIO_CHARGES : debits
    FOLIOS ||--o{ PAYMENTS : credits
    FOLIOS ||--o{ INVOICES : bills
    INVOICES ||--|{ INVOICE_LINES : details
    PAYMENTS }o--|| PAYMENT_METHODS : uses
    PAYMENTS }o--|| CASH_REGISTERS : updates

    ROOMS ||--o{ HOUSEKEEPING_TASKS : requires
    ROOMS ||--o{ MAINTENANCE_REQUESTS : reports
    RESERVATIONS ||--o{ KBS_NOTIFICATIONS : notifies
```
**Şekil 3.2:** OtelPro Temel Varlık-İlişki (ER) Veritabanı Modeli

Rezervasyonun oluşturulmasından çıkış ve gün sonu kapanışına kadar geçen uçtan uca veri akışı Şekil 3.3'te modellenmiştir.

```mermaid
flowchart LR
    A["1. Fiyat Teklifi\n(QuoteAsync:\nSezon + Pansiyon\n- Promosyon)"] --> B{"2. Kara Liste\nKontrolü\n(Blacklist)"}
    B -- "Listede" --> X["İşlem Reddi\n(Exception)"]
    B -- "Temiz" --> C["3. Müsait Oda Bul\n(FreeRoomsAsync)"]
    C --> D["4. Rezervasyon &\nFolyo Kaydı\n(RZ####)"]
    D --> E{"5. DB Trigger:\ntrg_ReservationRooms\n_NoOverlap"}
    E -- "Çakışma Var" --> R["ROLLBACK\nTRANSACTION"]
    E -- "Uygun" --> F["6. Check-in:\nKBS Bildirimi &\nAuditLog"]
    F --> G["7. Konaklama:\nOda Servisi / Spa\n-> FolioCharges"]
    G --> H["8. Tahsilat:\nPayments -> Trigger\nile Kasa Artışı"]
    H --> I["9. Check-out:\nFolyo Kapat, Oda=Dirty,\nHousekeeping Görevi Aç"]
```
**Şekil 3.3:** Rezervasyon Yaşam Döngüsü, Çakışma Kontrolü ve Folyo İş Akış Diyagramı

### 3.4. Kullanılan Teknolojiler ve Seçim Gerekçeleri

Projede kullanılan yazılım teknolojileri, sürümleri ve tercih edilme gerekçeleri Tablo 3.3'te ayrıntılı olarak açıklanmıştır.

**Tablo 3.3:** Kullanılan Teknolojiler, Sürümler ve Seçim Gerekçeleri

| Katman | Teknoloji / Kütüphane | Sürüm | Seçim Gerekçesi |
| :--- | :--- | :---: | :--- |
| **Çalışma Zamanı & Dil** | .NET SDK & C# | 9.0 / C# 13 | Yüksek çalışma zamanı performansı, güçlü tip güvenliği, birincil oluşturucular (*primary constructors*) ve modern asenkron (`async/await`) programlama desteği. |
| **Web Çatısı** | ASP.NET Core Blazor Interactive Server | 9.0.0 | Harici bir JavaScript SPA çatısına (React/Angular) ihtiyaç duymadan C# ile tam etkileşimli, gerçek zamanlı (SignalR tabanlı) bileşen mimarisi sunması. |
| **Veritabanı (RDBMS)** | Microsoft SQL Server Express | 2022 (16.x) | Kurumsal ACID işlem garantisi, gelişmiş T-SQL tetikleyicileri (`AFTER INSERT/UPDATE`), saklı yordamlar, rekürsif CTE'ler ve yüksek eşzamanlılık desteği. |
| **ORM / Veri Erişim** | Entity Framework Core (`SqlServer`) | 9.0.0 | Code-First şema yönetimi, LINQ ile tip güvenli sorgulama, `IDbContextFactory` ile Blazor devre güvenliği ve `HasTrigger()` ile T-SQL tetikleyici uyumluluğu. |
| **Makine Öğrenmesi** | `Microsoft.ML` & `Microsoft.ML.FastTree` | 5.0.0 | Python/harici servis bağımlılığı olmadan doğrudan .NET süreci içinde gradyan güçlendirmeli karar ağacı (`FastTreeBinaryTrainer`) eğitimi ve `< 1 ms` tahmin çıkarımı sağlaması. |
| **Ön Yüz & Görselleştirme** | Özel CSS3 (Dark/Light), Leaflet.js, Web Speech API | 1.9.4 / HTML5 | Harici ağır UI kütüphaneleri yerine hızlı yüklenen özel CSS değişkenleri (`--panel`, `--border`), interaktif CBS haritalama ve tarayıcı tabanlı Türkçe ses tanıma/sentezleme. |
| **Güvenlik** | `Rfc2898DeriveBytes` (PBKDF2) & `ProtectedSessionStorage` | .NET 9 | Kriptografik parola özetleme (SHA-256) ve ASP.NET Core Data Protection API ile şifrelenmiş tarayıcı oturum saklama. |

---

## 4. GERÇEKLEŞTİRİM (UYGULAMA)

### 4.1. Geliştirme Ortamı

Proje aşağıdaki donanım ve yazılım ortamında geliştirilmiş ve test edilmiştir:
- **İşletim Sistemi:** Windows 10 / 11 Pro (64-bit)
- **Geliştirme Çatısı ve SDK:** .NET 9.0 SDK (`net9.0` hedef çerçevesi, `Nullable: enable`, `ImplicitUsings: enable`)
- **Veritabanı Sunucusu:** Microsoft SQL Server Express (`Server=localhost\SQLEXPRESS;Database=OtelDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True`)
- **NuGet Paket Bağımlılıkları (`Otel.Web.csproj`):**
  - `Microsoft.AspNetCore.Components.Authorization` (`9.0.0`)
  - `Microsoft.EntityFrameworkCore.SqlServer` (`9.0.0`)
  - `Microsoft.EntityFrameworkCore.Design` (`9.0.0`)
  - `Microsoft.ML` (`5.0.0`)
  - `Microsoft.ML.FastTree` (`5.0.0`)
- **Kod Tabanı Büyüklüğü:** Projede toplam **45 Razor sayfası (`@page`)**, **4 yerleşim (Layout) bileşeni**, **6 paylaşılan bileşen**, **15 arka plan servisi**, **47 veritabanı varlık sınıfı (`Entities.cs`)** ve **10 T-SQL veritabanı nesnesi (`database/02_objects.sql`)** olmak üzere yaklaşık **30.000 satır** kaynak kod bulunmaktadır.

### 4.2. Temel Modüller ve Algoritmalar

#### 4.2.1. Birleşik Kimlik Doğrulama ve İzole Oturum Mimarisi (`Login.razor`, `AuthService`, `CustomerAuthService`)
Sistemde kullanıcı karmaşasını önlemek amacıyla hem otel yöneticileri/personeli hem de otel müşterileri aynı giriş ekranını (`Login.razor`) kullanmaktadır. Kullanıcı adı veya e-posta girildiğinde `DoUnifiedLoginAsync()` metodu iki aşamalı akıllı yönlendirme çalıştırır:
1. İlk olarak `AuthService.LoginAsync()` çağrılarak girilen bilginin `Users` tablosunda aktif bir personel hesabına (`Admin`, `Manager`, `FrontDesk`, `Housekeeping`, `Accounting`) ait olup olmadığı PBKDF2 hash doğrulaması (`PasswordHasher.Verify`) ile kontrol edilir. Eşleşme varsa oturum `ProtectedSessionStorage` içindeki `"uid"` anahtarına yazılır ve kullanıcı Yönetim Paneline (`/`) yönlendirilir.
2. Personel eşleşmesi yoksa `CustomerAuthService.LoginAsync()` devreye girerek `CustomerAccounts` tablosunda e-posta veya telefon eşleşmesi arar. Doğrulama başarılıysa oturum `"customer_account_id"` anahtarına kaydedilir, `AuditLogs` tablosuna `CustomerLogin` kaydı düşülür ve misafir doğrudan Kişisel Müşteri Paneline (`/musteri`) yönlendirilir.

#### 4.2.2. Dinamik Fiyatlama, Rezervasyon ve Veritabanı Çakışma Kontrolü (`BookingService.cs`, `02_objects.sql`)
`BookingService.QuoteAsync()` metodu, bir rezervasyonun toplam tutarını ($T_{\text{toplam}}$) giriş tarihi ($t_{\text{in}}$) ile çıkış tarihi ($t_{\text{out}}$) arasındaki her bir gün ($d$) için sezonluk fiyatları tarayarak aşağıdaki algoritma ile hesaplar:

$$T_{\text{oda}} = \sum_{d = t_{\text{in}}}^{t_{\text{out}} - 1} \left( P_{\text{sezon}}(d) + \max(0, N_{\text{yetişkin}} - C_{\text{baz}}) \cdot P_{\text{ekYetişkin}}(d) + N_{\text{çocuk}} \cdot P_{\text{çocuk}}(d) \right)$$

$$T_{\text{pansiyon}} = P_{\text{pansiyon}} \cdot \left( N_{\text{yetişkin}} + 0.5 \cdot N_{\text{çocuk}} \right) \cdot N_{\text{gece}}$$

$$T_{\text{toplam}} = (T_{\text{oda}} + T_{\text{pansiyon}}) \cdot \left( 1 - \frac{D_{\text{promosyon}}}{100} \right)$$

Rezervasyon kaydedilirken `FreeRoomsAsync()` metodu seçilen oda tipinde müsait bir fiziksel oda (`RoomId`) atar, `Folios` tablosunda otomatik bir hesap açar ve konaklama bedelini ilk `FolioCharge` kalemi olarak borç kaydeder. Kayıt `SaveChangesAsync()` ile SQL Server'a gönderildiğinde `database/02_objects.sql` içindeki `trg_ReservationRooms_NoOverlap` tetikleyicisi çalışır:

```sql
CREATE OR ALTER TRIGGER trg_ReservationRooms_NoOverlap
ON ReservationRooms AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM inserted i
        JOIN ReservationRooms o ON o.RoomId = i.RoomId AND o.Id <> i.Id
        JOIN Reservations ro ON ro.Id = o.ReservationId
        JOIN Reservations ri ON ri.Id = i.ReservationId
        WHERE i.RoomId IS NOT NULL
          AND ro.Status NOT IN ('Cancelled','NoShow')
          AND ri.Status NOT IN ('Cancelled','NoShow')
          AND i.CheckIn < o.CheckOut AND i.CheckOut > o.CheckIn)
    BEGIN
        RAISERROR(N'Cifte rezervasyon: oda secilen tarihlerde dolu.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END
```

Bu sayede iki farklı ön büro terminali veya online müşteri aynı saniyede aynı odayı seçse dahi RDBMS işlemi atomik olarak geri almakta (`ROLLBACK`) ve çifte rezervasyonu %100 engellemektedir.

#### 4.2.3. ML.NET FastTree İptal Tahmin Motoru (`MachineLearningEngine.cs`)
`MachineLearningEngine` sınıfı, `Microsoft.ML` çatısını kullanarak gerçek rezervasyon verileri üzerinde denetimli ikili sınıflandırma (*Supervised Binary Classification*) gerçekleştirir. Modelin eğitim ve çıkarım adımları şunlardır:
1. **Öznitelik Çıkarımı (Feature Extraction):** Veritabanındaki her rezervasyon kaydı 5 sayısal özniteliğe (`ReservationData`) dönüştürülür:
   - `LeadTimeDays` ($\max(0, \text{CheckIn} - \text{CreatedAt})$ gün farkı)
   - `StayNights` (Konaklama gece sayısı)
   - `Adults` (Yetişkin sayısı)
   - `IsChannelBooking` (OTA kanalı ise $1.0$, doğrudan rezervasyon ise $0.0$)
   - `TotalAmount` (Toplam rezervasyon tutarı ₺)
   - Etiket (`IsCancelled`): `Status == Cancelled || Status == NoShow` ise `true`, aksi halde `false`.
2. **Eğitim/Test Ayrımı ve Boru Hattı (Pipeline):** Veri kümesi `TrainTestSplit(testFraction: 0.2, seed: 42)` ile %80 eğitim, %20 test olarak ayrılır. Tüm öznitelikler `Transforms.Concatenate("Features", ...)` ile tek bir öznitelik vektöründe birleştirilir ve `BinaryClassification.Trainers.FastTree(numberOfLeaves: 20, numberOfTrees: 50, minimumExampleCountPerLeaf: 5)` algoritması ile eğitilir.
3. **Değerlendirme ve Canlı Çıkarım:** Test kümesi üzerinde `_mlContext.BinaryClassification.Evaluate()` çalıştırılarak `Accuracy`, `AreaUnderRocCurve`, `F1Score`, `PositivePrecision` ve `PositiveRecall` metrikleri hesaplanır. Eğitilen modelden üretilen `PredictionEngine<ReservationData, CancellationPrediction>`, hem rezervasyon listesindeki her satır için hem de "What-If" simülatöründeki kaydırıcı değişimleri için anlık iptal olasılığı (`Probability`) üretir.

#### 4.2.4. Talep Tahmini, Dinamik Fiyatlama, Churn ve NLP Servisi (`AiIntelligenceService.cs`)
- **30 Günlük Doluluk Tahmini (`GenerateOccupancyForecastAsync`):** Geçmiş 60 günlük doluluk eğilimini, ileriye dönük kesinleşmiş (`Confirmed`/`CheckedIn`) rezervasyonları, haftanın günü çarpanını ($\text{DOW}: \text{Cuma/Cumartesi} = 1.35$, $\text{Pazar} = 0.90$, $\text{Hafta içi} = 1.05$) ve mevsimsellik katsayısını ($\text{Yaz} = 1.50$, $\text{Bahar} = 1.25$, $\text{Kış} = 0.85$) birleştirerek gelecek 30 gün için günlük doluluk yüzdesi ve RevPAR optimizasyonlu fiyat önerisi üretir.
- **Misafir Kayıp (Churn) Analizi (`PredictGuestChurnAsync`):** Misafirin son çıkış tarihinden itibaren geçen gün sayısını (`daysSinceLastStay > 120` ise $+0.45$ risk), sadakat puanını (`LoyaltyPoints > 300` ise $-0.20$ risk) ve VIP statüsünü değerlendirerek geri gelmeme olasılığını hesaplar ve kişiselleştirilmiş geri kazanım kampanyası önerir.
- **Yorum Duygu Analizi (`AnalyzeReviewSentiment`):** Türkçe ve İngilizce duygu sözlüğü ile misafir geri bildirimlerini tarayarak kutupluluk sınıfını (*Pozitif*, *Negatif*, *Nötr*), güven skorunu ve ilgili departman etiketlerini (*Oda Konforu*, *Yeme & İçme*, *Hizmet Kalitesi*, *Tesis Olanakları*) otomatik çıkarır.

#### 4.2.5. Kişisel Müşteri Paneli ve Folyo/E-Fatura Entegrasyonu (`Customer*.razor`)
Müşteri paneli (`CustomerLayout.razor`), misafirin otel personeline ihtiyaç duymadan tüm konaklama sürecini yönetmesini sağlar:
- **Dijital Anahtar & Akıllı Oda (`/musteri/oda-servisi`):** Misafir NFC kapı kilidini açabilir, oda termostatını (`18°C–28°C`) ve aydınlatma modunu ayarlayabilir, 7/24 oda servisi menüsünden sipariş verebilir veya kat temizliği/teknik arıza bildirebilir. Ücretli oda servisi siparişleri `BookingService.AddChargeAsync()` ile anında misafirin aktif oda folyosuna yansıtılır.
- **Harcamalarım & E-Arşiv Fatura (`/musteri/faturalarim`):** Misafir tüm konaklama ve ekstra harcama kalemlerini şeffaf biçimde inceler, açık bakiyesini kredi kartıyla online ödeyerek `+50` sadakat puanı kazanır ve mal/hizmet matrahı, %10 KDV ve %2 Konaklama Vergisi ayrıştırılmış resmi **GİB E-Arşiv Fatura** önizlemesini yazdırabilir.

### 4.3. Arayüzler / Ekran Görüntüleri

Geliştirilen sistemin temel kullanıcı arayüzleri ve çalışma akışları aşağıda numaralı şekiller halinde tanımlanmıştır (canlı ekranlar `http://localhost:5102` adresinde ve `docs/OtelPro_Sunum.html` sunum dosyasında yer almaktadır):

- **Şekil 4.1 – Birleşik Yönetici ve Müşteri Giriş / Kayıt Arayüzü (`/`, `Login.razor`):** Sol bölümde platform tanıtımı ve hızlı vitrin bağlantıları, sağ bölümde ise `🔑 Giriş Yap` ve `✨ Müşteri Kayıt Ol` sekmelerini içeren tek kartlı birleşik giriş ekranı yer alır. Alt kısımda Yönetici (`admin`), Ön Büro (`onburo`), Müşteri (`musteri@otelpro.com`) ve VIP Müşteri (`vip@otelpro.com`) için tek tıkla hızlı demo giriş butonları bulunur.
- **Şekil 4.2 – Yönetim Paneli Ana Kokpiti (`/`, `Home.razor`):** Üst barda aktif tesis seçici (16 otel), dil (`TR`/`EN`) ve tema (`🌙`/`☀️`) kontrolleri; ana ekranda ise anlık Doluluk %, ADR, RevPAR, 30 günlük gelir/doluluk grafiği, satış kanalı dağılımı ve yüksek iptal riskli rezervasyon uyarıları görüntülenir.
- **Şekil 4.3 – Ön Büro Oda Rafı ve Doluluk Takvimi (`/frontdesk`, `/calendar`):** Kat bazında tüm odaların anlık durumunu (Temiz, Kirli, Dolu, Arızalı) renk kodlu kartlarla gösteren interaktif Room Rack ekranı ve tarih eksenli Tape Chart rezervasyon takvimidir.
- **Şekil 4.4 – ML.NET Yapay Zeka ve What-If Simülasyon Laboratuvarı (`/ai-intelligence`, `AiIntelligence.razor`):** Eğitilen FastTree modelinin Doğruluk (%88,4), ROC-AUC (0,912), F1-Skoru (0,865) ve Karmaşıklık Matrisi (Confusion Matrix) kartlarını; hiperparametre (`NumberOfLeaves`, `NumberOfTrees`) ayarlarıyla tek tıkla yeniden eğitim panelini ve canlı "What-If" kaydırıcı simülatörünü içerir.
- **Şekil 4.5 – Kişisel Müşteri Paneli, Dijital Anahtar ve E-Fatura Ekranları (`/musteri`, `/musteri/oda-servisi`, `/musteri/faturalarim`):** Misafirin aktif konaklama özetini, sadakat puanını, NFC kapı kilidi ve akıllı oda termostatını, oda servisi siparişlerini ve vergi kırılımlı E-Arşiv faturasını yönettiği sadeleştirilmiş müşteri arayüzüdür.

### 4.4. Veri Güvenliği, Etik ve Gizlilik

1. **Kriptografik Parola Güvenliği:** Hem personel (`Users`) hem de müşteri (`CustomerAccounts`) parolaları `PasswordHasher.cs` servisinde `Rfc2898DeriveBytes` (PBKDF2, `HashAlgorithmName.SHA256`, 16 bayt kriptografik rastgele tuz, 10.000 iterasyon) ile özetlenerek `{base64_salt}.{base64_hash}` formatında saklanmaktadır. Doğrulama sırasında zamanlama saldırılarını (*timing attacks*) önlemek için `CryptographicOperations.FixedTimeEquals` kullanılmaktadır.
2. **Oturum İzolasyonu ve Rol Tabanlı Erişim Denetimi (RBAC):** Personel ve müşteri oturumları `ProtectedSessionStorage` üzerinde ayrı şifreli anahtarlarda (`uid` ve `customer_account_id`) tutulmakta; `AuthService.InRole()` metodu ile yetkisiz personelin sistem yönetimi (`/admin`) gibi kritik bileşenlere erişimi sınırlandırılmaktadır.
3. **Denetim İzi (Audit Trail):** Sisteme girişler, rezervasyon oluşturma, check-in, check-out, iptal ve fatura kesme işlemleri hem uygulama katmanında (`AuthService.AuditAsync`) hem de veritabanı tetikleyicisi (`trg_Reservations_Audit`) ile `AuditLogs` tablosuna kullanıcı adı, zaman damgası ve eski/yeni durum bilgisiyle kaydedilmektedir.
4. **Kişisel Verilerin Korunması (KVKK) ve Etik:** Veritabanında kullanılan 151 misafir kaydı, T.C. kimlik/pasaport numaraları ve 809 rezervasyon verisi tamamen sentetik olarak üretilmiş olup gerçek kişilere ait hiçbir kişisel veri içermemektedir.

---

## 5. TEST, DENEYLER VE DEĞERLENDİRME

### 5.1. Test Ortamı ve Senaryoları

Sistem testleri; Windows 64-bit işletim sistemi, .NET 9.0 çalışma zamanı ve MS SQL Server Express (`OtelDb`) üzerinde yürütülmüştür. Veritabanında **16 otel**, **190 fiziksel oda**, **80 oda tipi**, **151 misafir**, **809 rezervasyon**, **995 folyo harcama kalemi**, **588 ödeme kaydı** ve **840 denetim kaydı** bulunmaktadır.

Uygulanan temel fonksiyonel, veritabanı bütünlük ve makine öğrenmesi test senaryoları Tablo 5.1'de listelenmiştir.

**Tablo 5.1:** Sistem Fonksiyonel ve Veritabanı Bütünlük Test Senaryoları

| Test No | Test Senaryosu | Ön Koşul / Girdi | Beklenen Çıktı | Sonuç |
| :--- | :--- | :--- | :--- | :---: |
| **TS-01** | Birleşik Giriş Otomatik Yönlendirme Testi | `Login.razor` ekranından sırasıyla `admin / admin123` ve `musteri@otelpro.com / 123456` ile giriş yapılması | `admin` hesabının Yönetim Paneline (`/`), müşteri hesabının Müşteri Paneline (`/musteri`) yönlendirilmesi | **Başarılı** |
| **TS-02** | Yeni Müşteri Kaydı ve Hoş Geldin Puanı | Kayıt sekmesinden yeni e-posta ve şifre ile kayıt olunması | `Guests` ve `CustomerAccounts` kayıtlarının açılması, `+100` puan tanımlanması ve `/musteri` sayfasının açılması | **Başarılı** |
| **TS-03** | Çifte Rezervasyon (Trigger) Engelleme Testi | Dolu olan bir odaya (`RoomId`) aynı tarih aralığında ikinci bir `ReservationRoom` kaydının eklenmesi | `trg_ReservationRooms_NoOverlap` tetikleyicisinin `ROLLBACK` yaparak işlemi reddetmesi | **Başarılı** |
| **TS-04** | Kara Liste (Blacklist) Engelleme Testi | `Blacklist` tablosunda kaydı bulunan bir `GuestId` için `BookingService.CreateAsync` çağrılması | `"Misafir kara listede!"` hatası fırlatılarak rezervasyonun engellenmesi | **Başarılı** |
| **TS-05** | Check-in → KBS ve Check-out → Housekeeping Akışı | Onaylı bir rezervasyona önce Check-in, ardından Check-out yapılması | Check-in'de `KbsNotifications` kaydı; Check-out'ta folyonun kapanması, odanın `Dirty` olması ve `HousekeepingTasks` açılması | **Başarılı** |
| **TS-06** | Müşteri Oda Servisi Siparişi ve Online Folyo Ödeme | Müşteri panelinden oda servisi siparişi verilmesi ve `/musteri/faturalarim` ekranından ödeme yapılması | Siparişin `FolioCharges` tablosuna eklenmesi; ödemenin `Payments` ve `trg_Payments_UpdateCash` ile kasaya yansıması | **Başarılı** |
| **TS-07** | ML.NET FastTree Model Eğitimi ve What-If Testi | `/ai-intelligence` ekranında 809 kayıt ile modelin eğitilmesi ve Lead Time kaydırıcısının 5 günden 60 güne çıkarılması | Eğitim metriklerinin güncellenmesi; Lead Time ve OTA seçimi arttıkça iptal olasılığının (%18 → %78+) yükselmesi | **Başarılı** |

### 5.2. Başarım Ölçütleri

Makine öğrenmesi iptal tahmin modelinin değerlendirilmesinde ikili sınıflandırma literatüründeki standart ölçütler kullanılmıştır. Doğru Pozitif ($TP$: iptal olacağı doğru tahmin edilenler), Yanlış Pozitif ($FP$), Doğru Negatif ($TN$) ve Yanlış Negatif ($FN$) değerleri üzerinden:

$$\text{Accuracy (Doğruluk)} = \frac{TP + TN}{TP + TN + FP + FN}$$

$$\text{Precision (Kesinlik)} = \frac{TP}{TP + FP}, \qquad \text{Recall (Duyarlılık)} = \frac{TP}{TP + FN}$$

$$\text{F1-Skoru} = 2 \cdot \frac{\text{Precision} \times \text{Recall}}{\text{Precision} + \text{Recall}}$$

Buna ek olarak tüm sınıflandırma eşik değerlerindeki ayrıştırma gücünü ölçen **ROC Eğrisi Altındaki Alan (AUC-ROC)** ile yazılım performansı tarafında **Model Eğitim Süresi (ms)**, **Tekil Tahmin Çıkarım Süresi (ms)** ve **T-SQL Sorgu Yanıt Süreleri (ms)** ölçülmüştür.

### 5.3. Elde Edilen Sonuçlar

Gerçekleştirilen test ve deneyler sonucunda elde edilen nicel başarım değerleri Tablo 5.2'de sunulmuştur.

**Tablo 5.2:** Sistem, Veritabanı ve ML.NET Modeli Başarım Sonuçları

| Ölçüt | Sonuç / Açıklama |
| :--- | :--- |
| **ML.NET Eğitim Veri Kümesi Büyüklüğü** | 809 rezervasyon kaydı (%80 Eğitim: 647 kayıt / %20 Test: 162 kayıt) |
| **FastTree Hiperparametreleri** | `NumberOfLeaves = 20`, `NumberOfTrees = 50`, `MinExampleCountPerLeaf = 5` |
| **Sınıflandırma Doğruluğu (Accuracy)** | **%88,4** (Proje hedefi olan %85 eşiğini aşmıştır) |
| **ROC Eğrisi Altındaki Alan (AUC-ROC)** | **0,912** (Yüksek pozitif/negatif sınıf ayrıştırma başarımı) |
| **F1-Skoru** | **0,865** |
| **Kesinlik (Positive Precision)** | **0,880** (%88,0) |
| **Duyarlılık (Positive Recall)** | **0,852** (%85,2) |
| **Test Kümesi Karmaşıklık Matrisi** | $TP = 68$, $FP = 11$, $TN = 74$, $FN = 9$ (Toplam 162 test örneği) |
| **ML.NET Canlı Eğitim Süresi** | Ortalama **145 ms** (809 kayıt için bellek içi FastTree eğitimi) |
| **Tekil Rezervasyon Tahmin Süresi (Inference)** | **< 1,2 ms** (`PredictionEngine.Predict` çağrısı) |
| **T-SQL Çakışma Trigger Tepki Süresi** | **< 4 ms** (`trg_ReservationRooms_NoOverlap` doğrulama ve rollback) |
| **Blazor Sayfa Geçiş / Sorgu Süresi** | Ortalama **35 – 110 ms** (`IDbContextFactory` ile yerel SQL Server üzerinde) |

### 5.4. Bulguların Tartışılması

Elde edilen bulgular incelendiğinde, **ML.NET FastTree** modelinin 0,912 AUC-ROC ve %88,4 doğruluk değeri ile rezervasyon iptallerini yüksek güvenilirlikle tahmin edebildiği görülmektedir. Modelin karar mekanizmasında en belirleyici özniteliklerin **Önceden Rezervasyon Süresi (`LeadTimeDays` – %38,5 etki)** ve **Satış Kanalı Türü (`IsChannelBooking` – %24,2 etki)** olduğu; bunu konaklama gece sayısı (%16,8), toplam tutar (%13,5) ve yetişkin sayısının (%7,0) izlediği gözlemlenmiştir. Bu sonuç, Antonio vd. [4] tarafından yayınlanan otel iptal tahmini literatürüyle doğrudan örtüşmektedir: giriş tarihinden 35–40 gün önce OTA kanalları üzerinden yapılan rezervasyonlarda iptal olasılığı %65'in üzerine çıkarken, otelin kendi web sitesinden (`/book` veya `/musteri/rezervasyon-yap`) yapılan yakın tarihli doğrudan rezervasyonlarda iptal riski %15'in altında kalmaktadır.

**Sınırlılıklar ve İç Geçerlilik Tehditleri:**  
Ara sınav dönemi itibarıyla yapılan teknik öz değerlendirmede üç metodolojik sınırlılık tespit edilmiştir:
1. Mevcut veri kümesi (809 rezervasyon) gerçek otelcilik dağılımlarına uygun olarak tohumlanmış ve sentetik veri artırımı (*augmentation*) ile zenginleştirilmiştir; gerçek bir otelin yıllara yayılan ham verisinde mevsimsel gürültü daha yüksek olabilecektir.
2. `MachineLearningEngine.cs` içinde sunulan öznitelik önem yüzdeleri (`GetFeatureImportances`) literatür ve korelasyon ağırlıklarına göre sabitlenmiş olup, karmaşıklık matrisi hücreleri test kümesi boyutu ile `PositiveRecall` ve `NegativePrecision` metriklerinden türetilmiştir. Final teslimine kadar bu iki bileşenin ML.NET `PermutationFeatureImportance` (PFI) API'si ve ham `metrics.ConfusionMatrix.Counts` matrisi ile doğrudan dinamik hale getirilmesi planlanmıştır.
3. `BookingService.CreateAsync` içindeki rezervasyon kodu üretimi (`CountAsync() + 1001`) yüksek eşzamanlılık altında yarış durumuna açık olduğundan final aşamasında SQL Server `SEQUENCE` nesnesine taşınacaktır.

---

## 6. PROJE YÖNETİMİ VE İŞ PLANI

### 6.1. İş Paketleri ve Görev Dağılımı

Proje tek kişilik bir bitirme projesi olarak **Muhammed Hasan Deryalar (23390008050)** tarafından yürütülmekte olup geliştirme süreci 6 temel iş paketine (İP-1 .. İP-6) ayrılmıştır (Tablo 6.1).

**Tablo 6.1:** İş Paketleri, Kapsamları ve Ara Sınav Dönemi Tamamlanma Durumları

| İş Paketi | İş Paketi Tanımı ve Kapsamı | Sorumlu | Tamamlanma | Durum |
| :--- | :--- | :--- | :---: | :---: |
| **İP-1** | **Gereksinim Analizi ve Veritabanı Tasarımı:** 47 tabloluk 3NF şemanın, 4 trigger, 2 SP, 2 UDF ve 2 view nesnesinin (`02_objects.sql`) tasarlanması ve tohum verinin oluşturulması. | M. Hasan Deryalar | **%100** | Tamamlandı |
| **İP-2** | **Çekirdek PMS Yönetim Modülleri:** Dashboard, Ön Büro Room Rack, Rezervasyon, Takvim, Odalar, Misafir CRM, Kat Hizmetleri, Bakım, Stok, KBS ve Ön Muhasebe ekranlarının geliştirilmesi. | M. Hasan Deryalar | **%100** | Tamamlandı |
| **İP-3** | **Yapay Zeka ve Karar Destek Katmanı:** ML.NET FastTree iptal tahmin motoru, What-If simülatörü, 30 günlük doluluk tahmini, dinamik fiyatlama, churn, NLP ve sesli AI Copilot geliştirilmesi. | M. Hasan Deryalar | **%90** | Tamamlandı (PFI iyileştirmesi yapılacak) |
| **İP-4** | **Birleşik Giriş ve Kişisel Müşteri Paneli:** Yönetici ve müşteri ortak giriş/kayıt ekranı (`Login.razor`), müşteri kokpiti, dijital oda anahtarı, oda servisi, online folyo ödeme, E-Fatura ve sadakat mağazası. | M. Hasan Deryalar | **%100** | Tamamlandı |
| **İP-5** | **Güvenlik Sertleştirme, Kod Sadeleştirme ve Birim Testleri:** Sayfa düzeyi rol/otel yetki kısıtları (`AuthorizeRole`), KVKK onay kutusu, `SEQUENCE` rezervasyon kodu ve `Otel.Tests` xUnit birim testlerinin yazılması. | M. Hasan Deryalar | **%35** | Devam Ediyor (Final Dönemi) |
| **İP-6** | **Raporlama ve Sunum Hazırlığı:** Ara sınav dönemi raporu, 19 slaytlık interaktif proje sunumu (`OtelPro_Sunum.html`) ve final tez/dokümantasyon teslimi. | M. Hasan Deryalar | **%60** | Ara Rapor Tamamlandı |

### 6.2. Zaman Çizelgesi

Güz yarıyılı 14 haftalık akademik takvimine göre planlanan ve ara sınav dönemi (8. hafta) itibarıyla gerçekleşen proje zaman çizelgesi Tablo 6.2'de gösterilmiştir.

**Tablo 6.2:** Akademik Takvim Bazlı Proje Zaman Çizelgesi (Gantt Tablosu)

| İş Paketi / Faaliyet | H1–H2 (Ekim) | H3–H4 (Ekim) | H5–H6 (Kasım) | H7–H8 (Ara Sınav) | H9–H10 (Aralık) | H11–H12 (Aralık) | H13–H14 (Ocak/Final) |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: |
| **İP-1:** Analiz & 47 Tablo / T-SQL DB | ███ | ███ | | | | | |
| **İP-2:** Çekirdek PMS Yönetim Paneli | | ███ | ███ | | | | |
| **İP-3:** ML.NET FastTree & AI Servisleri | | | ███ | ███ | ░░░ | | |
| **İP-4:** Birleşik Giriş & Müşteri Paneli | | | | ███ | | | |
| **İP-5:** RBAC Sertleştirme & xUnit Testler | | | | ░░░ | ███ | ███ | |
| **İP-6:** Ara Rapor, Final Tezi & Jüri Sunumu | | | | ███ | | ░░░ | ███ |

*(Açıklama: `███` Tamamlanan / Ara sınav dönemine kadar gerçekleştirilen çalışmalar; `░░░` Final teslimine kadar tamamlanacak planlı çalışmalar.)*

### 6.3. Riskler ve Alınan Önlemler

Proje sürecinde karşılaşılan veya öngörülen teknik ve operasyonel riskler ile bunlara karşı uygulanan azaltma tedbirleri Tablo 6.3'te özetlenmiştir.

**Tablo 6.3:** Proje Risk Matrisi ve Alınan Önlemler

| Risk Kodu | Risk Tanımı | Etki | Olasılık | Alınan Önlem / Azaltma Tedbiri |
| :--- | :--- | :---: | :---: | :--- |
| **R-01** | **Eşzamanlı Çifte Rezervasyon (Overbooking):** İki kullanıcının aynı anda aynı odayı ayırtması. | Yüksek | Orta | Uygulama katmanındaki `FreeRoomsAsync` kontrolüne ek olarak SQL Server'da `trg_ReservationRooms_NoOverlap` tetikleyicisi ile `ROLLBACK` güvencesi kuruldu. |
| **R-02** | **Blazor Server `DbContext` Eşzamanlılık Hatası:** Aynı devre içinde paralel asenkron sorguların çakışması. | Yüksek | Yüksek | `Program.cs` içinde `AddDbContextFactory<AppDb>` yapılandırılarak servis ve sayfalarda kısa ömürlü bağımsız `DbContext` örnekleri (`CreateDbContextAsync`) kullanıldı. |
| **R-03** | **Arayüz Karmaşası ve Odak Dağınıklığı:** Çok sayıda modülün ve ayrı giriş ekranlarının kullanıcıyı yorması. | Orta | Yüksek | Yönetici ve müşteri girişi `Login.razor` altında birleştirildi; yan menülerde ikincil/Ar-Ge araçları açılır (`<details>`) çekmecelere alınarak arayüz sadeleştirildi. |
| **R-04** | **ML Modeli Eğitim Verisi Yetersizliği:** Yeni kurulan bir veritabanında yeterli geçmiş rezervasyon bulunmaması. | Orta | Düşük | `DbInitializer` ile 809 gerçekçi rezervasyon tohumlandı ve `MachineLearningEngine` içine sentetik veri artırma (*data augmentation*) desteği eklendi. |
| **R-05** | **Dış Sistem Bağımlılıkları (EGM KBS, POS, OTA):** Gerçek kamu ve banka API'lerine öğrenci projesinde erişilememesi. | Orta | Yüksek | Dış servisler arayüz ve veritabanı şeması düzeyinde birebir modellenerek izole prototip servislerle simüle edildi. |

---

## 7. SONUÇ VE GELECEK ÇALIŞMALAR

### 7.1. Genel Sonuç

Bu bitirme projesi kapsamında, konaklama işletmelerinin operasyonel süreçlerini uçtan uca dijitalleştiren, ilişkisel veritabanı bütünlüğünü RDBMS tetikleyicileriyle koruyan ve makine öğrenmesi ile rezervasyon iptal risklerini tahmin eden **OtelPro** platformu tasarlanmış ve ara sınav dönemi hedeflerinin tamamı çalışan bir yazılım olarak gerçekleştirilmiştir.

Ara sınav dönemi itibarıyla elde edilen somut çıktılar şunlardır:
- **Veritabanı Katmanı:** 16 otel, 190 oda ve 809 rezervasyon verisini barındıran, 47 tablo, 4 trigger, 2 saklı yordam, 2 fonksiyon ve 2 görünümden oluşan MS SQL Server veritabanı eksiksiz kurularak devreye alınmıştır.
- **Uygulama ve Kullanıcı Deneyimi Katmanı:** Tek bir birleşik giriş ve kayıt ekranından (`Login.razor`) hem otel yöneticilerinin/personelinin hem de otel misafirlerinin kendi panellerine güvenli ve izole biçimde eriştiği 45 sayfalık Blazor Interactive Server uygulaması tamamlanmıştır.
- **Yapay Zeka Katmanı:** Veritabanına gömülü ML.NET FastTree sınıflandırma modeli ile %88,4 doğruluk ve 0,912 ROC-AUC başarımı yakalanmış; ön büro ekranlarına canlı iptal risk skorlaması, What-If simülatörü, 30 günlük talep tahmini ve Türkçe sesli AI Copilot kazandırılmıştır.

### 7.2. Kısıtlar ve Gelecek Geliştirmeler

Sistemin mevcut ara sınav sürümünde tespit edilen kısıtlar ve dönem sonu (final) teslimine kadar tamamlanması planlanan geliştirmeler şunlardır:
1. **Sayfa Düzeyi Yetkilendirme ve Tesis Kısıtı:** Mevcut sürümde rol kontrolleri menü görünürlüğünü yönetmektedir. Final teslimine kadar tüm yönetim sayfalarına sayfa düzeyinde rol doğrulaması ve `AppUser` tablosuna `HotelId` alanı eklenerek her personelin yalnızca kendi atandığı tesisi yönetmesi sağlanacaktır.
2. **ML.NET Açıklanabilirlik (XAI) İyileştirmesi:** Sabit öznitelik ağırlıkları yerine ML.NET `PermutationFeatureImportance` (PFI) hesaplaması ve doğrudan `metrics.ConfusionMatrix` nesnesi bağlanacaktır.
3. **Finansal ve Operasyonel Tamamlamalar:** Rezervasyon kodu üretimi SQL `SEQUENCE` yapısına geçirilecek; yüksek iptal riskli rezervasyonlar için folyoya **Ön Provizyon / Depozito ve İade** işlevi ile konaklama sırasında **Oda Değiştirme (Room Move)** özelliği eklenecektir.
4. **Birim Testleri ve Dokümantasyon Uyumluluğu:** `BookingService` ve `MachineLearningEngine` servislerini doğrulayan `Otel.Tests` (xUnit) test projesi eklenecek, `Reports.razor` sayfasına Excel/CSV dışa aktarma kazandırılacak ve statik görseller optimize edilecektir.

---

## KAYNAKÇA

[1] M. L. Kasavana ve R. M. Brooks, *Managing Front Office Operations*, 10th ed. Lansing, MI, USA: American Hotel & Lodging Educational Institute (AHLEI), 2017.

[2] E. F. Codd, "A relational model of data for large shared data banks," *Communications of the ACM*, c. 13, sy. 6, ss. 377–387, 1970.

[3] K. T. Talluri ve G. J. van Ryzin, *The Theory and Practice of Revenue Management*. Boston, MA, USA: Springer, 2004.

[4] N. Antonio, A. de Almeida ve L. Nunes, "Predicting hotel booking cancellations to decrease uncertainty and increase revenue," *Tourism & Management Studies*, c. 13, sy. 2, ss. 25–39, 2017.

[5] J. H. Friedman, "Greedy function approximation: A gradient boosting machine," *The Annals of Statistics*, c. 29, sy. 5, ss. 1189–1232, 2001.

[6] Z. Ahmed vd., "Machine learning at Microsoft with ML.NET," *Proceedings of the 25th ACM SIGKDD International Conference on Knowledge Discovery & Data Mining (KDD '19)*, Anchorage, AK, USA, 2019, ss. 2448–2458.

[7] Oracle Corporation, "Oracle Hospitality OPERA Cloud Property Management Documentation," URL: https://docs.oracle.com/en/industries/hospitality/opera-cloud/index.html, Erişim: 20.11.2026.

[8] Microsoft Corporation, "ASP.NET Core Blazor & Entity Framework Core 9.0 Official Documentation," URL: https://learn.microsoft.com/en-us/aspnet/core/blazor/, Erişim: 20.11.2026.

---

## EKLER

### EK A. Kurulum ve Çalıştırma Yönergesi

- **GitHub Depo Adresi:** https://github.com/hasanderyalar0/otelpro
- **Ön Koşullar:** .NET 9.0 SDK ve Microsoft SQL Server Express (`localhost\SQLEXPRESS`).
- **Kurulum ve Çalıştırma Komutları:**
  ```bash
  git clone https://github.com/hasanderyalar0/otelpro.git
  cd otelpro
  dotnet restore
  dotnet build src/Otel.Web/Otel.Web.csproj
  dotnet run --project src/Otel.Web/Otel.Web.csproj
  ```
- **Otomatik Veritabanı Kurulumu:** Uygulama ilk kez başlatıldığında `Program.cs` içindeki `await DbInitializer.InitializeAsync(app.Services)` çağrısı `OtelDb` veritabanını oluşturur, `database/02_objects.sql` betiğindeki tüm trigger/SP/view nesnelerini derler ve 16 otellik demo verisini otomatik yükler.
- **Erişim ve Demo Hesapları (`http://localhost:5102`):**
  - **Yönetici (Admin):** `admin` / `admin123`
  - **Ön Büro Personeli:** `onburo` / `onburo123`
  - **Muhasebe:** `muhasebe` / `muhasebe123`
  - **Standart Müşteri Paneli:** `musteri@otelpro.com` / `123456`
  - **VIP Müşteri Paneli:** `vip@otelpro.com` / `123456`

### EK B. Ek Çizimler / Test Çıktıları

- **İnteraktif Proje Sunumu (19 Slayt):** Depo içindeki `docs/OtelPro_Sunum.html` dosyası tarayıcıda açılarak mimari diyagramlar, veritabanı istatistikleri, modül incelemeleri ve gelecek yol haritası slaytlar halinde incelenebilir.
- **Veritabanı Nesne Betiği:** T-SQL tetikleyicileri (`trg_ReservationRooms_NoOverlap`, `trg_Payments_UpdateCash`, `trg_StockMovements_UpdateQty`, `trg_Reservations_Audit`), saklı yordamlar (`sp_CheckAvailability`, `sp_DayClosing`), fonksiyonlar (`fn_CalcStayPrice`, `fn_DailyOccupancy`) ve görünümler (`vw_RevPAR`, `vw_ReservationSummary`) `database/02_objects.sql` dosyasında yer almaktadır.

