# YMH 219 — LLM ile Sohbet Botu (Chatbot)

**YMH 219 — Nesne Tabanlı Programlama** dersi kapsamında geliştirilmiş, **C# (.NET 8.0) Windows Forms** tabanlı ve **Büyük Dil Modellerine (LLM)** asenkron HTTP **POST + JSON** istekleriyle bağlanan masaüstü sohbet botu (Chatbot) uygulamasıdır.

---

## Öğrenci Bilgileri

- **Ad Soyad:** Abdullah Gümüş (`agumusfu`)
- **Öğrenci Numarası:** `250542016`
- **Ders:** YMH 219 — Nesne Tabanlı Programlama

---

## Kullanılan Teknolojiler ve LLM Sağlayıcı Tercihi

- **Platform & Dil:** C# 12, .NET 8.0 (`net8.0-windows`), Windows Forms
- **Ağ ve JSON İşleme:** `System.Net.Http.HttpClient` (`POST` + `application/json`) ve `System.Text.Json` (**harici NuGet bağımlılığı yoktur**)
- **Asenkron Programlama:** `async/await` ve `CancellationTokenSource` (yanıt beklenirken kullanıcı arayüzü kesinlikle donmaz, istek anlık iptal edilebilir)
- **Mimari & OOP Tasarımı:**
  - `Models/ChatModels.cs` — `ChatMessage`, `ChatResponse`, `BotRolePreset`, `LlmProviderType`
  - `Services/ChatServisi.cs` — HTTP POST + JSON iletişimini, son 20 mesajlık konuşma bağlamını (`List<ChatMessage>`), hata durumunda geri almayı (*rollback*) ve güvenlik doğrulamalarını kapsülleyen servis sınıfı
  - `Services/ChatHistoryStorage.cs` — Sohbet geçmişini atomik JSON olarak kaydetme/yükleme ve UTF-8 `.txt` dışa aktarma servisi
  - `Services/LocalSecretStore.cs` — API anahtarını koda veya Git deposuna yazmadan yalnızca yerel kullanıcı profilinden (`%AppData%\YMH219-Chatbot\.env` veya `OPENROUTER_API_KEY`) okuyan/kaydeden yardımcı sınıf
  - `MainForm.cs` / `MainForm.Designer.cs` — `TableLayoutPanel` ve `FlowLayoutPanel` tabanlı, font taşması ve kontrol çakışması olmayan duyarlı arayüz

### LLM Sağlayıcı Tercihi ve Tavsiye Edilen Model

> [!IMPORTANT]
> **Tavsiye Edilen Model (`openrouter/free`) ve API Anahtarı Gereksinimi:**
> Uygulama için tavsiye edilen varsayılan model **`openrouter/free`** (OpenRouter Ücretsiz Otomatik Yönlendirici) modelidir; her istekte o an boşta olan ücretsiz modellere otomatik yönlendirme yapar. Ancak bu modelin kullanılabilmesi için **ücretsiz bir OpenRouter API Key (`sk-or-v1-...`) gereklidir**. Güvenlik kuralları gereği projede ve GitHub deposunda hiçbir API anahtarı bulunmamaktadır; kendi ücretsiz anahtarınızı [openrouter.ai/keys](https://openrouter.ai/keys) adresinden (kredi kartı gerekmeden) alıp uygulama içindeki maskeli kutuya girerek kullanabilirsiniz.

Uygulama esnek kullanım için dört farklı sağlayıcı modunu destekler:

1. **OpenRouter Ücretsiz Otomatik Router (`openrouter/free` — Varsayılan & Tavsiye Edilen):**
   - `https://openrouter.ai/api/v1/chat/completions` adresine standart OpenAI-uyumlu `POST` + JSON isteği gönderir.
   - `openrouter/free` yönlendiricisi, her istekte o an boşta ve erişilebilir olan ücretsiz modellere (`Llama 3.3`, `Gemma 3`, `Mistral` vb.) otomatik yönlendirme yapar; gelen yanıtta hangi modelin cevap verdiği gösterilir.
   - Kullanım için ücretsiz **OpenRouter API Key** gerekir; anahtar uygulama içindeki maskeli alandan girilir ve istenirse **Yerel Kaydet** ile yalnızca kullanıcının bilgisayarındaki `%AppData%\YMH219-Chatbot\.env` dosyasına kaydedilir (**Git deposuna kesinlikle yazılmaz**).
2. **Yerel Ollama (`http://localhost:11434/api/chat` — Ücretsiz & Çevrimdışı):**
   - Bilgisayarınızda yerel olarak çalışan Ollama sunucusuna bağlanır; `/api/tags` üzerinden kurulu modelleri otomatik listeler (`llama3.2`, `gemma2:2b`, `qwen2.5:3b`, `mistral` vb.). İnternet veya API anahtarı gerektirmez.
3. **Ücretsiz Bulut LLM (Pollinations — Anahtarsız):**
   - API anahtarı gerektirmeden deneme amaçlı anonim OpenAI-uyumlu `POST` isteği gönderir.
4. **Özel OpenAI-Uyumlu API (Groq / Gemini / OpenAI vb.):**
   - İsteyen kullanıcılar kendi HTTPS uç noktası ve çalışma zamanı anahtarıyla herhangi bir OpenAI-uyumlu servise bağlanabilir.

---

## Temel Özellikler

- **Bağlam (Context) Yönetimi:** Konuşma geçmişi `List<ChatMessage>` koleksiyonunda saklanır ve her `POST` isteğinde sistem rolü ile birlikte son 20 mesaj gönderilerek modelin önceki mesajları hatırlaması sağlanır.
- **Sistem Rolü (System Prompt) Şablonları:**
  - *YMH 219 OOP Ders Asistanı*
  - *Genel Yardımcı Asistan*
  - *C# Kod İnceleyici*
  - *İngilizce Pratik Öğretmeni*
  - Ayrıca sistem istemi arayüzden anlık olarak özelleştirilebilir.
- **Sohbet Geçmişi Yönetimi:**
  - Mesaj kutusuna `/temizle` (veya `/clear`) yazarak ya da **Geçmişi Temizle** düğmesiyle bağlamı sıfırlama
  - Konuşma geçmişini `.json` olarak kaydetme ve sonradan bağlam korunarak tekrar yükleme
  - Sohbet dökümünü okunabilir `.txt` dosyası olarak dışa aktarma
- **Duyarlı ve Güvenli Hata Yönetimi:**
  - Ollama kapalıysa, internet kesikse, kota/hız sınırı (`HTTP 402` / `429`) veya yetki hatası (`HTTP 401`) oluşursa uygulama çökmez; kullanıcıya anlaşılır Türkçe uyarı verir ve yanıtlanamayan son kullanıcı mesajını bağlamdan geri alır (*rollback*).
  - Mesaj uzunluğu üst sınırı (4000 karakter) ve özel API'ler için **HTTPS veya localhost** zorunluluğu bulunur.

---

## Kurulum ve Çalıştırma

### Seçenek 1 — Hazır Sürüm (`.exe`)
1. GitHub **Releases** sayfasından `ChatbotApp.exe` (veya `ChatbotApp-v1.0.0-windows-x64.zip`) dosyasını indirin.
2. Windows 10/11 üzerinde `.NET 8.0 Desktop Runtime` kuruluysa doğrudan çift tıklayarak çalıştırın.
3. Tavsiye edilen **`openrouter/free`** modelini kullanmak için üst çubuktaki **Ücretsiz Anahtar Al** butonundan ([openrouter.ai/keys](https://openrouter.ai/keys)) ücretsiz API anahtarınızı oluşturup maskeli kutuya yapıştırın ve **Yerel Kaydet** butonuna basın.

### Seçenek 2 — Kaynak Koddan Derleme
```bash
git clone https://github.com/agumusfu/YMH219-Chatbot.git
cd YMH219-Chatbot
dotnet build ChatbotApp/ChatbotApp.csproj
dotnet run --project ChatbotApp/ChatbotApp.csproj
```

### İsteğe Bağlı: Yerel Ollama Kurulumu
Yerel, sınırsız ve çevrimdışı kullanım için [ollama.com](https://ollama.com) üzerinden Ollama'yı kurup bir model indirmeniz yeterlidir:
```bash
ollama run llama3.2
```
Ardından uygulamada **Sağlayıcı** menüsünden **Yerel Ollama (localhost:11434)** seçeneğini seçin.

---

## Ekran Görüntüleri

### 1. Çok Turlu ve Bağlam Korumalı Sohbet
![Çok Turlu Bağlam Korumalı Sohbet](docs/screenshots/chatbot_conversation.png)

### 2. Servis Erişilemediğinde Güvenli Hata Yönetimi (Çökmeden Uyarı ve Rollback)
![Servis Hatası Yönetimi](docs/screenshots/chatbot_error_handling.png)

---

## Güvenlik, Bilinen Sınırlamalar ve Kapsam Notları

- **API Anahtarı Güvenliği:** Kaynak kodda, yapılandırma dosyalarında veya Git geçmişinde **hiçbir API anahtarı veya gizli bilgi bulunmamaktadır**. `.env`, `appsettings.local.json`, `secrets.json` ve `*.key` dosyaları `.gitignore` ile hariç tutulmuştur. OpenRouter anahtarı kullanıcı isterse yalnızca repo dışındaki `%AppData%\YMH219-Chatbot\.env` konumunda saklanır veya `OPENROUTER_API_KEY` ortam değişkeninden okunur.
- **Ücretsiz Katman Sınırları:** `openrouter/free` o an boşta olan ücretsiz modellere otomatik yönlendirme yapar; yoğun kullanımda sağlayıcı dakika/günlük hız sınırı (`HTTP 429`) uygularsa uygulama çökmeden uyarı verir. Sınırsız ve çevrimdışı kullanım için **Yerel Ollama** önerilir.
- **Bağlam Penceresi:** Bellek ve token tasarrufu için modele her istekte sistem istemine ek olarak en fazla son 20 mesaj gönderilir.
- **Etik ve Yasal Kullanım:** Bu uygulama yalnızca YMH 219 dersi kapsamında eğitim ve masaüstü yazılım geliştirme amaçlıdır.
