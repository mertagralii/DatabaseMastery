# Durum

## Yapıldı
- TransportMongoDb: Slider admin paneli (liste, ekleme, güncelleme, silme)
- TransportMongoDb: Marka (Brand) admin ekranları
  - BrandList: arama, logo, Aktif/Pasif rozeti, güncelle ve sil butonları
  - CreateBrand ve UpdateBrand: marka adı, durum switch'i, logo URL ve canlı önizleme
  - Backend düzeltmeleri: `DeleteBrand` action adı, `IBrandService` DI kaydı, `BrandCollectionName` kullanımı, Brand mapping'leri

## Kalan
- Marka ekranlarının mobil görünüm kontrolü
- Ekleme, güncelleme ve silme akışlarının gerçek veriyle elle denenmesi

## Sırada
- Markaların ana sayfada gösterilmesi
