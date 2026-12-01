# 📝 BTK Akademi AI Blog

Yapay zekâ servisleriyle güçlendirilmiş bir blog platformu. Proje iki katmandan oluşur: veriyi yöneten **ASP.NET Core Web API** ve hem ziyaretçi sayfalarını hem de **Admin panelini** sunan **ASP.NET Core MVC Web UI**.

Admin panelinde makale üretimi, web araması, metni sese çevirme, canlı yapay zekâ sohbeti ve yapay zekâ ile e-posta yanıtı hazırlama gibi özellikler bulunur.

---

## 🤖 Yapay Zekâ ve Harici Servisler

| Servis | Projede ne için kullanılıyor? |
|---|---|
| **OpenAI** (`gpt-4o-mini`) | Admin panelinde girilen konuya göre makale üretimi |
| **Hugging Face** (`Meta-Llama-3-8B-Instruct`) | Gelen e-postalara yapay zekâ ile yanıt taslağı hazırlama ve Türkçe yorum metnini İngilizceye çevirme |
| **Tavily** | Admin panelinde web araması; soruya özet cevap ve skora göre filtrelenmiş kaynak listesi |
| **ElevenLabs** (`eleven_multilingual_v2`) | Girilen metni sese çevirme (Text to Speech), çıktı MP3 olarak döner |
| **Google Gemini** (`gemini-2.5-flash`) | SignalR üzerinden gerçek zamanlı yapay zekâ sohbet asistanı |
| **SMTP (MailKit)** | Yapay zekâ ile hazırlanan yanıtı e-posta olarak gönderme |

---

## ✨ Özellikler

### Ziyaretçi tarafı
- 📰 Makale listeleme, detay ve önceki / sonraki makale gezinmesi
- 🗂️ Kategorilere göre makaleler, son eklenenler ve rastgele makaleler
- 🎞️ Ana sayfa slider'ı ve öne çıkan video alanı
- 💬 Makalelere ziyaretçi yorumu
- 📬 İletişim formu ve ziyaretçi mesajları
- 👥 Yazarlar ve hakkında sayfaları
- 🔐 Kayıt ve giriş (ASP.NET Core Identity + cookie authentication)

### Admin paneli 
- ✍️ Makale yönetimi (ekleme, listeleme, güncelleme, silme)
- 🤖 **OpenAI ile makale üretimi**
- 🔎 **Tavily ile web araması**
- 🔊 **ElevenLabs ile metni sese çevirme**
- 💡 **Gemini destekli canlı sohbet** (SignalR)
- 📧 **Hugging Face ile e-posta yanıtı üretme** ve SMTP ile gönderme
- 🌐 **Hugging Face ile yorum çevirisi** (TR → EN)
- 💬 Yorum yönetimi ve durum değiştirme
- 📥 İletişim mesajları ve ziyaretçi mesajları
- 🎞️ Slider ve video yönetimi
- 👤 Kullanıcı yönetimi

---

## 🧱 Teknolojiler

| Katman | Teknoloji |
|---|---|
| Web API | ASP.NET Core Web API (.NET 8) |
| Web UI | ASP.NET Core MVC, Razor (.NET 10) |
| Gerçek zamanlı iletişim | SignalR |
| Veritabanı | Microsoft SQL Server |
| ORM | Entity Framework Core 8 |
| Kimlik | ASP.NET Core Identity, Cookie Authentication |
| Nesne eşleme | AutoMapper |
| E-posta | MailKit / MimeKit |
| JSON | Newtonsoft.Json, System.Text.Json |
| Dokümantasyon | Swagger (Swashbuckle) |

---

## 🏗️ Mimari

```
┌──────────────────────┐   HTTP / JSON   ┌──────────────┐   EF Core   ┌─────────────┐
│  WebUI (MVC)         │ ──────────────▶ │   Web API    │ ──────────▶ │ SQL Server  │
│  + Admin Area        │ ◀────────────── │  Controllers │ ◀────────── │             │
│  + SignalR (ChatHub) │                 └──────────────┘             └─────────────┘
└──────────┬───────────┘
           │ HttpClient
           ▼
   OpenAI · Hugging Face · Tavily · ElevenLabs · Gemini · SMTP
```

WebUI veritabanına doğrudan erişmez; veri işlemlerini `HttpClient` ile Web API üzerinden yapar. Yapay zekâ ve harici servis çağrıları ise WebUI tarafında yapılır.

---

## 📁 Proje Yapısı

```
BTKAkademiAiBlog/
├── BTKAkademiAi.WebApi/
│   ├── Controllers/     # Blog, Categories, Comment, Contacts, Login, Registers, Writers ...
│   ├── Data/            # BlogAiContext
│   ├── Dtos/
│   ├── Extensions/      # Servis ve middleware extension'ları
│   ├── Mapping/         # AutoMapper profili
│   ├── Models/          # Article, Category, Comment, AppUser ...
│   └── Program.cs
│
└── BTKAkademiAi.WebUI/
    ├── Areas/Admin/     # Admin paneli (OpenAI, Tavily, ElevenLabs, e-posta, yorumlar ...)
    ├── Controllers/     # Ziyaretçi sayfaları
    ├── Hubs/            # ChatHub (SignalR + Gemini)
    ├── Services/        # OpenAiService, AiEmailReplyService, SmtpMailSender
    ├── ViewComponents/
    ├── Views/
    └── Program.cs
```

---

## ⚙️ Gereksinimler

- .NET 10 SDK (WebUI) ve .NET 8 SDK (Web API)
- Microsoft SQL Server (LocalDB, SQL Express veya Docker)
- Kullanmak istediğiniz servisler için API anahtarları: OpenAI, Hugging Face, Tavily, ElevenLabs, Google Gemini
- E-posta göndermek için bir SMTP hesabı
- `dotnet-ef` aracı:
  ```bash
  dotnet tool install --global dotnet-ef
  ```

---

## 🚀 Kurulum

### 1. Projeyi klonlayın

```bash
git clone https://github.com/Sara538112/BTKAkademiAiBlog.git
cd BTKAkademiAiBlog
```

### 2. Veritabanı bağlantısını ayarlayın

`BTKAkademiAi.WebApi/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=BlogAi;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### 3. Migration'ları uygulayın

```bash
cd BTKAkademiAi.WebApi
dotnet ef database update
```

### 4. API anahtarlarını ekleyin

Anahtarları **asla `appsettings.json` içine yazıp git'e göndermeyin**. WebUI projesi için User Secrets kullanın:

```bash
cd BTKAkademiAi.WebUI
dotnet user-secrets set "OpenAI:ApiKey" "<anahtar>"
dotnet user-secrets set "HuggingFace:ApiKey" "<anahtar>"
dotnet user-secrets set "Tavily:ApiKey" "<anahtar>"
dotnet user-secrets set "ElevenLabs:ApiKey" "<anahtar>"
dotnet user-secrets set "Gemini:ApiKey" "<anahtar>"

dotnet user-secrets set "Email:FromName" "<gönderen adı>"
dotnet user-secrets set "Email:UserName" "<e-posta adresi>"
dotnet user-secrets set "Email:Password" "<uygulama şifresi>"
dotnet user-secrets set "Email:SmtpHost" "<smtp sunucusu>"
dotnet user-secrets set "Email:SmtpPort" "587"
```

İsteğe bağlı: `Gemini:Model` ile model adı değiştirilebilir (varsayılan `gemini-2.5-flash`).

### 5. Web API adresini kontrol edin

`BTKAkademiAi.WebUI/appsettings.json` içindeki adres, API'nin çalıştığı adresle aynı olmalıdır:

```json
{
  "ApiBaseUrl": "https://localhost:5035/"
}
```

### 6. Çalıştırın

İki projeyi ayrı terminallerde başlatın:

```bash
# Terminal 1
cd BTKAkademiAi.WebApi
dotnet run

# Terminal 2
cd BTKAkademiAi.WebUI
dotnet run
```

Swagger arayüzü geliştirme ortamında API adresinin `/swagger` yolunda açılır.

---

## 🔌 Web API Kaynakları

`/api/Blog`, `/api/Categories`, `/api/Comment`, `/api/Contacts`, `/api/VisitorMessages`, `/api/About`, `/api/SliderCarousel`, `/api/TradingVideo`, `/api/Writers`, `/api/Registers`, `/api/Login`, `/api/User`

Örnek: Blog uç noktaları

| Metot | Endpoint | Açıklama |
|---|---|---|
| GET | `/api/Blog` | Tüm makaleler |
| GET | `/api/Blog/{id}` | Makale detayı |
| POST | `/api/Blog` | Makale oluşturur |
| PUT | `/api/Blog` | Makaleyi günceller |
| DELETE | `/api/Blog/{id}` | Makaleyi siler |
| GET | `/api/Blog/GetSliderArticles` | Slider makaleleri |
| GET | `/api/Blog/GetRecentArticles` | Son eklenen makaleler |
| GET | `/api/Blog/GetPrevNext/{id}` | Önceki ve sonraki makale |

---

## 👤 Geliştirici

**Sara538112** · [GitHub](https://github.com/Sara538112)
