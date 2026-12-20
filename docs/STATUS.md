# Durum

## Yapıldı
- TransportMongoDb: Slider admin paneli (liste, ekleme, güncelleme, silme)
- TransportMongoDb: Marka (Brand) admin ekranları
  - BrandList: arama, logo, Aktif/Pasif rozeti, güncelle ve sil butonları
  - CreateBrand ve UpdateBrand: marka adı, durum switch'i, logo URL ve canlı önizleme
  - Backend düzeltmeleri: `DeleteBrand` action adı, `IBrandService` DI kaydı, `BrandCollectionName` kullanımı, Brand mapping'leri

- TransportMongoDb: Teklif (Offer) admin ekranları
  - OfferList: arama, görsel, başlık, açıklama, Aktif/Pasif rozeti, güncelle ve sil butonları
  - CreateOffer ve UpdateOffer: başlık, durum switch'i, görsel URL ve önizleme, açıklama
  - Sidebar'a Offer Listesi bağlantısı
  - Backend düzeltmeleri: `OfferCollectionName` kullanımı, Offer mapping'leri
  - Ana sayfa teklif bölümü veritabanına bağlandı ve Türkçeleştirildi

- TransportMongoDb: Ana sayfa bölümleri ve admin ekranları (her biri için entity, DTO, servis, controller, liste/ekleme/güncelleme sayfaları, sidebar bağlantısı)
  - Hakkımızda (`About`): başlık, alt başlık, görsel, açıklama, satır satır maddeler; ana sayfada ilk kayıt gösterilir
  - İletişime Geçin (`GetInTouch`): başlık, açıklama, iki özellik; ana sayfada ilk kayıt gösterilir
  - Nasıl Çalışır (`HowItWorksStep`): adımlar sıra numarasına göre listelenir
  - Müşteri Yorumları (`Testimonial`): ad soyad, şirket, fotoğraf, yorum, 1-5 puan (yıldız)
  - Yaptıklarımız (`Project`): başlık, görsel, açıklama
  - Bölüm başlıkları ve sabit metinler Türkçeleştirildi
  - Şablondaki örnek içerik Türkçeye çevrilip bu 5 bölümün koleksiyonlarına eklendi (tek seferlik mongosh script'iyle)
- TransportMongoDb: Sıkça Sorulan Sorular (`Question`)
  - Soru, cevap, sıra ve durum alanları; admin liste/ekleme/güncelleme sayfaları ve sidebar bağlantısı
  - Ana sayfada sorular sıra numarasına göre açılır kapanır liste olarak gösterilir, ilki açık gelir
  - Şablondaki 5 soru Türkçeye çevrilip veritabanına eklendi

## Kalan
- Admin ekranlarının mobil görünüm kontrolü
- Ekleme, güncelleme ve silme akışlarının gerçek veriyle elle denenmesi

## Sırada
- Ana sayfadaki "Teklif Alın" ve "Bize Ulaşın" butonlarının şablondaki olmayan sayfalar yerine doğru yerlere bağlanması
