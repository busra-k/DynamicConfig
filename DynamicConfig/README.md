# DynamicConfig

DynamicConfig, uygulama ayarlarını merkezi bir PostgreSQL veritabanında yöneten ve çalışma sırasında güncelleyebilen bir .NET 8 kütüphanesidir.

Geleneksel `appsettings.json` yaklaşımından farklı olarak, konfigürasyonlar veritabanından okunur ve belirli aralıklarla otomatik olarak senkronize edilir. Böylece uygulamaları yeniden başlatmadan ayar değişiklikleri yapılabilir.

## Projeler

-DynamicConfig.Core– Konfigürasyon okuma kütüphanesi
-DynamicConfig.AdminWeb– Konfigürasyon yönetim paneli
-DynamicConfig.SampleApi– Kullanım örneği
-DynamicConfig.Core.Tests– Unit testler


## Kullanım

```csharp
var reader = new ConfigurationReader(
    "SERVICE-A",
    connectionString,
    5000);

var siteName = reader.GetValue<string>("SiteName");
```

## Çalıştırma

### Gereksinimler

- .NET 8 SDK
- PostgreSQL
- Docker (opsiyonel)

### Lokal

```bash
dotnet restore
dotnet build
dotnet test
```

Önce AdminWeb'i çalıştırın:

```bash
dotnet run --project src/DynamicConfig.AdminWeb
```

Ardından SampleApi'yi başlatın:

```bash
dotnet run --project src/DynamicConfig.SampleApi
```

### Docker

```bash
docker compose up --build
```

- Admin Panel: http://localhost:8080
- Sample API: http://localhost:8081

## Testler

```bash
dotnet test
```

Testlerde gerçek veritabanı kullanılmaz. Repository katmanı fake implementasyonlarla test edilir.

## Notlar

- Sadece `IsActive = true` kayıtlar yüklenir.
- Veritabanı erişilemezse son başarılı cache kullanılmaya devam edilir.
- Konfigürasyonlar arka planda periyodik olarak senkronize edilir.