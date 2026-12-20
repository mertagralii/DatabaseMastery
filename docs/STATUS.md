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

## Kalan
- Marka ve teklif ekranlarının mobil görünüm kontrolü
- Ekleme, güncelleme ve silme akışlarının gerçek veriyle elle denenmesi

## Sırada
- Markaların ana sayfada gösterilmesi
