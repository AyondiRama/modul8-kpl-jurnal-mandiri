# 🎓 PENJELASAN KONSEP AKADEMIS DAN TEKNIS

**Untuk Pemahaman Mendalam tentang Runtime Configuration dan Pattern Design**

---

## 📚 DAFTAR ISI

1. [Pengenalan Runtime Configuration](#pengenalan-runtime-configuration)
2. [Pola Desain yang Digunakan](#pola-desain-yang-digunakan)
3. [Penjelasan Teknis Mendalam](#penjelasan-teknis-mendalam)
4. [Best Practices dalam Development](#best-practices-dalam-development)
5. [Analogi Dunia Nyata](#analogi-dunia-nyata)
6. [Diagram dan Visualisasi](#diagram-dan-visualisasi)

---

## 🔧 PENGENALAN RUNTIME CONFIGURATION

### Apa itu Runtime Configuration?

**Definisi Formal:**
Runtime Configuration adalah teknik dalam software engineering di mana konfigurasi (pengaturan) aplikasi dibaca dan dimuat saat program berjalan (runtime), bukan di-hardcode atau di-compile ke dalam kode sumber.

**Definisi Sederhana:**
Alih-alih menulis nilai tetap langsung di kode, kita membaca nilai dari file eksternal saat program start.

### Perbandingan: Hardcoded vs Runtime Configuration

#### Pendekatan 1: Hardcoded (❌ Tidak Bagus)

```csharp
public class BankTransferConfig
{
    public string Lang = "en";              // Hardcoded
    public long Threshold = 25000000;       // Hardcoded
    public long LowFee = 6500;              // Hardcoded
    public long HighFee = 15000;            // Hardcoded
}

// Jika ingin ganti ke bahasa Indonesia:
// 1. Edit kode → Lang = "id"
// 2. Recompile
// 3. Deploy ulang
// 4. Restart aplikasi
```

**Masalah:**
- ❌ Perubahan setting memerlukan code change
- ❌ Setiap perubahan butuh recompile & redeploy
- ❌ Non-developer tidak bisa ganti setting
- ❌ Testing multiple configurations kompleks
- ❌ Production downtime untuk perubahan simple

---

#### Pendekatan 2: Runtime Configuration (✅ Bagus)

```csharp
public class BankTransferConfig
{
    public string Lang { get; private set; }              // Dibaca dari file
    public long Threshold { get; private set; }           // Dibaca dari file
    public long LowFee { get; private set; }              // Dibaca dari file
    public long HighFee { get; private set; }             // Dibaca dari file

    public BankTransferConfig()
    {
        // Baca dari bank_transfer_config.json
        LoadConfigurationFromJson();
    }
}

// Jika ingin ganti ke bahasa Indonesia:
// 1. Edit bank_transfer_config.json → "lang": "id"
// 2. Save file (tanpa recompile!)
// 3. Restart aplikasi
// 4. Selesai!
```

**Keuntungan:**
- ✅ Setting bisa diubah tanpa code change
- ✅ Tidak perlu recompile atau redeploy
- ✅ Non-developer bisa ubah dengan text editor
- ✅ Testing berbagai configuration mudah
- ✅ Zero downtime deployment
- ✅ Environment-specific config (dev, staging, prod)

---

### Use Cases Real-World

**Contoh 1: Bank Indonesia Ubah Biaya Transfer**

Skenario hardcoded:
```
"Pak, kita mau ubah biaya transfer dari 6.500 → 10.000"
├─ Developer: "Baik, tunggu..."
├─ Edit kode
├─ Recompile (5 menit)
├─ Test (10 menit)
├─ Deploy (5 menit)
├─ Wait restart aplikasi (2 menit)
└─ Total: 22 menit, dan ada downtime!
```

Skenario Runtime Configuration:
```
"Pak, kita mau ubah biaya transfer dari 6.500 → 10.000"
├─ Ops: "Baik, tunggu sebentar..."
├─ Edit bank_transfer_config.json (30 detik)
├─ Save (5 detik)
├─ Restart aplikasi (30 detik)
└─ Total: ~2 menit, dengan atau tanpa downtime!
```

**Contoh 2: E-Commerce Ubah Diskon Per Region**

```
Config untuk region Jawa:
{
  "discount": 0.10,
  "tax": 0.10
}

Config untuk region Sumatera:
{
  "discount": 0.15,
  "tax": 0.08
}

Tanpa code change!
```

---

## 🏗️ POLA DESAIN YANG DIGUNAKAN

### 1. Configuration Pattern (aka Settings Pattern)

**Tujuan:**
Memisahkan konfigurasi dari logic aplikasi.

**Struktur:**
```
┌─────────────────────────────────────┐
│ Configuration File                  │
│ (bank_transfer_config.json)         │
│ - Berisi: data eksternal            │
│ - Format: JSON, XML, YAML, dll      │
│ - Di-manage: Ops/Admin              │
└────────────┬────────────────────────┘
             │ Load saat startup
             ▼
┌─────────────────────────────────────┐
│ Configuration Class                 │
│ (BankTransferConfig)                │
│ - Berisi: parsing logic             │
│ - Read dari file                    │
│ - Expose properties                 │
└────────────┬────────────────────────┘
             │ Diakses
             ▼
┌─────────────────────────────────────┐
│ Application                         │
│ (Program.cs)                        │
│ - Menggunakan config                │
│ - Business logic                    │
└─────────────────────────────────────┘
```

---

### 2. Dependency Injection (Simplified)

Dalam program ini kita tidak menggunakan full DI framework, tapi konsepnya mirip:

```csharp
// Traditional way (tightly coupled)
public class Program
{
    BankTransferConfig config = new BankTransferConfig();
    // Program langsung create dan depend on BankTransferConfig
}

// Dependency Injection way (loosely coupled)
public class Program
{
    private BankTransferConfig config;

    public Program(BankTransferConfig configDependency)
    {
        config = configDependency;  // Menerima dari luar
    }
}
```

**Keuntungan DI:**
- ✅ Mudah di-test
- ✅ Mudah di-mock
- ✅ Loosely coupled
- ✅ Flexible

---

### 3. Factory Pattern

File JSON bisa dianggap sebagai "configuration factory":

```csharp
// Factory: Create object berdasarkan config
JsonDocument.Parse(jsonContent) → Extract values → Create BankTransferConfig

// Input: JSON file
// Process: Parse & validate
// Output: BankTransferConfig object dengan data ter-populate
```

---

### 4. Singleton-like Pattern

Meskipun tidak explicit singleton, biasanya configuration object di-create sekali dan di-reuse:

```csharp
// Create sekali di awal
BankTransferConfig config = new BankTransferConfig();

// Reuse di seluruh program (sepanjang program berjalan)
Console.WriteLine(config.Lang);
Console.WriteLine(config.Threshold);
// ... dll
```

---

## 💡 PENJELASAN TEKNIS MENDALAM

### Deep Dive 1: JSON Parsing dengan System.Text.Json

#### Konsep: Document Object Model (DOM)

Ketika kita parse JSON, kita transform dari:

**Format Text (String):**
```json
{
  "lang": "en",
  "transfer": {
    "threshold": 25000000
  }
}
```

**Menjadi: Object Structure di Memory**

```
JsonDocument
├── RootElement (JsonElement)
│   ├── ["lang"] → JsonElement("en") → string
│   ├── ["transfer"] → JsonElement (object)
│   │   ├── ["threshold"] → JsonElement(25000000) → long
│   │   ├── ["low_fee"] → JsonElement(6500) → long
│   │   └── ...
│   └── ["methods"] → JsonElement (array)
│       ├── [0] → JsonElement("RTO") → string
│       ├── [1] → JsonElement("SKN") → string
│       └── ...
```

**Visualisasi Memory:**

```
Text File                           Memory (Program)
┌──────────────────┐              ┌──────────────────────┐
│ {                │              │ JsonDocument         │
│  "lang": "en"    │─ Parse ─→   │  ├─ RootElement      │
│  ...             │              │  │  ├─ ["lang"]      │
│ }                │              │  │  ├─ ["transfer"]  │
└──────────────────┘              │  │  └─ ["methods"]   │
                                  │  └─ ...              │
                                  └──────────────────────┘
```

#### Cara Akses Element:

```csharp
// Level 1: Akses root
JsonElement root = doc.RootElement;

// Level 2: Akses property
root.TryGetProperty("lang", out JsonElement langElement);

// Level 3: Extract value
string langValue = langElement.GetString();

// Untuk nested (Level 4+)
root.TryGetProperty("transfer", out JsonElement transferElement);
transferElement.TryGetProperty("threshold", out JsonElement thresholdElement);
long thresholdValue = thresholdElement.GetInt64();
```

**Analogi:**
```
Seperti navigasi folder di File Explorer:

File Explorer:
C:\ → Users → Documents → config.json

C# Code:
root → "transfer" → "threshold"
```

---

#### Safe Access: TryGetProperty vs GetProperty

```csharp
// UNSAFE (bisa throw exception)
string value = root.GetProperty("lang").GetString();
//  ❌ Jika "lang" tidak ada → JsonException
//  ❌ Jika GetString() fail → exception

// SAFE (exception-proof)
if (root.TryGetProperty("lang", out JsonElement element))
{
    // Hanya di-execute jika property ada
    string value = element.GetString();
}
// Jika tidak ada → if block tidak di-execute, program lanjut
```

**Flowchart:**

```
TryGetProperty("lang", ...)
    │
    ├─→ Property ada?
    │   ├─ YES → out parameter terisi → return true
    │   └─ NO  → out parameter = default → return false
    │
    ▼
if (return value)
    ├─ TRUE  → Execute block
    └─ FALSE → Skip block, lanjut

RESULT: Exception-safe!
```

---

### Deep Dive 2: Exception Handling Strategy

#### Konsep: Defense in Depth

Program kita menggunakan multiple layers of defense:

```
Layer 1: Pre-check
└─ File.Exists(path) → Check file ada sebelum baca

Layer 2: Safe API
└─ TryGetProperty() → API yang exception-safe

Layer 3: Null Checking
└─ !string.IsNullOrEmpty() → Validasi value tidak kosong

Layer 4: Try-Catch
└─ catch(Exception) → Last resort untuk unexpected errors

Hasil: Aplikasi extremely robust!
```

#### Exception Hierarchy

```csharp
try
{
    // Ini bisa throw berbagai exception:
    // - JsonException: JSON malformed
    // - IOException: File read error
    // - OutOfMemoryException: File terlalu besar
    // - ... dan lainnya
}
catch (JsonException)
{
    // Specific: handle JSON parsing error
}
catch (IOException)
{
    // Specific: handle file I/O error
}
catch (Exception)
{
    // Generic: handle any other exception
    // Ini adalah fallback terakhir
}
```

**Mengapa specific catch lebih dulu?**

```
Exception Type Hierarchy:
┌──────────────────────────────────────┐
│ Exception (base class)               │
├──────────────────────────────────────┤
│ ├─ JsonException                     │
│ ├─ IOException                       │
│ ├─ FormatException                   │
│ ├─ ArgumentException                 │
│ └─ ... (lebih spesifik)              │
└──────────────────────────────────────┘

Jika kita catch Exception terlebih dahulu:
try { ... }
catch (Exception) { }        // Ketangkap semua! ← SALAH
catch (JsonException) { }    // Tidak akan pernah execute

Yang benar:
try { ... }
catch (JsonException) { }    // Catch yang lebih spesifik dulu
catch (IOException) { }
catch (Exception) { }        // Fallback terakhir
```

---

### Deep Dive 3: Input Validation Loop

#### Konsep: Guard Clause vs Validation Loop

```csharp
// ❌ Guard Clause (hanya sekali check)
string input = Console.ReadLine();
if (!int.TryParse(input, out int value))
{
    Console.WriteLine("Error!");
    // Program lanjut dengan nilai tidak valid
}

// ✅ Validation Loop (ulang sampai valid)
bool isValid = false;
while (!isValid)
{
    string input = Console.ReadLine();
    if (int.TryParse(input, out int value))
    {
        isValid = true;  // Break loop
    }
    else
    {
        Console.WriteLine("Error! Try again.");
        // Loop ulang
    }
}
```

**State Diagram:**

```
┌─────────────────────────┐
│ Input Validation Loop   │
└────────────┬────────────┘
             │
             ▼
    ┌────────────────┐
    │ isValid=false  │
    └────────┬───────┘
             │
    ┌────────▼──────────┐
    │ while (!isValid)  │
    └────────┬──────────┘
             │
             ▼
    ┌────────────────────┐
    │ Read user input    │
    └────────┬───────────┘
             │
             ▼
    ┌────────────────────────────┐
    │ Validate input format      │
    └────┬───────────────┬───────┘
         │               │
      (Valid)         (Invalid)
         │               │
         ▼               ▼
    [isValid=true] [Show error]
         │               │
         │               │
         └───────┬───────┘
                 │
        (isValid == true?)
         /              \
       YES              NO
        │                │
     [Exit]          [Loop ulang]
        │                │
        └───────┬────────┘
                ▼
        ┌────────────────┐
        │ Nilai valid!   │
        │ Lanjut program │
        └────────────────┘
```

---

### Deep Dive 4: Null-Coalescing Operator (??)

#### Konsep: Null Safety

```csharp
// Masalah: Console.ReadLine() bisa return null
string userInput = Console.ReadLine();  // Bisa null jika user Ctrl+Z

// Solusi: Gunakan ?? untuk provide default value
string userInput = Console.ReadLine() ?? "";

// Artinya:
// - Jika Console.ReadLine() return null → gunakan ""
// - Jika Console.ReadLine() return value → gunakan value

Contoh:
Input "hello" → ReadLine() return "hello" → userInput = "hello"
Input Ctrl+Z  → ReadLine() return null    → userInput = ""
```

**Value Coalescing Chain:**

```csharp
string value = obj1?.property1 ?? obj2?.property2 ?? "default";

Artinya:
1. Coba obj1.property1
2. Jika null, coba obj2.property2
3. Jika masih null, gunakan "default"
```

---

## 📋 BEST PRACTICES DALAM DEVELOPMENT

### Best Practice 1: Configuration File Organization

**❌ BAD - Hardcoded in code:**
```csharp
public class BankTransferConfig
{
    public string Lang = "en";           // Hardcoded ❌
    public long Threshold = 25000000;    // Hardcoded ❌
}
```

**✅ GOOD - External configuration:**
```csharp
public class BankTransferConfig
{
    public string Lang { get; private set; }       // Dari file
    public long Threshold { get; private set; }    // Dari file

    public BankTransferConfig()
    {
        // Baca dari file eksternal
        LoadConfigurationFromJson();
    }
}
```

---

### Best Practice 2: Error Handling

**❌ BAD - Throw exception to caller:**
```csharp
public class BankTransferConfig
{
    public void LoadFromJson()
    {
        // Jika error, exception akan throw ke caller
        string content = File.ReadAllText(path);
        JsonDocument doc = JsonDocument.Parse(content);  // Bisa throw!
    }
}

// Caller harus handle exception
try
{
    config = new BankTransferConfig();
}
catch (JsonException)
{
    // Error handling di caller
}
```

**✅ GOOD - Handle internally (Graceful Degradation):**
```csharp
public class BankTransferConfig
{
    public BankTransferConfig()
    {
        // Set default values dulu
        Lang = "en";

        // Coba load dari file
        LoadConfigurationFromJson();  // Handle exception internally
    }

    private void LoadConfigurationFromJson()
    {
        try
        {
            // Baca file
            string content = File.ReadAllText(path);
            JsonDocument doc = JsonDocument.Parse(content);
        }
        catch (Exception)
        {
            // Handle here, jangan throw ke caller
            // Default values tetap digunakan
        }
    }
}

// Caller tidak perlu handle exception
BankTransferConfig config = new BankTransferConfig();  // Safe!
```

**Alasan:**
- ✅ Application lebih robust
- ✅ Caller code lebih simple
- ✅ Fail gracefully dengan default value

---

### Best Practice 3: Encapsulation

**❌ BAD - Public setter:**
```csharp
public class BankTransferConfig
{
    public string Lang { get; set; }  // Bisa diubah dari mana saja
}

// Di program
config.Lang = "invalid";  // ❌ Tidak ada validasi!
```

**✅ GOOD - Private setter:**
```csharp
public class BankTransferConfig
{
    public string Lang { get; private set; }  // Hanya bisa diset dari dalam class
}

// Jika ingin ubah, harus via method dengan validasi
public void SetLanguage(string lang)
{
    if (lang == "en" || lang == "id")
    {
        Lang = lang;  // Validated
    }
}
```

**Keuntungan:**
- ✅ Controlled access
- ✅ Validation dimungkinkan
- ✅ Internal state terlindungi

---

### Best Practice 4: Resource Management

**❌ BAD - Manual resource management:**
```csharp
JsonDocument doc = JsonDocument.Parse(jsonContent);
// Gunakan doc
doc.Dispose();  // Mudah lupa!
```

**✅ GOOD - Using statement:**
```csharp
using (JsonDocument doc = JsonDocument.Parse(jsonContent))
{
    // Gunakan doc
}
// Automatically dispose setelah selesai
```

**Bahkan lebih baik (C# 8+):**
```csharp
using JsonDocument doc = JsonDocument.Parse(jsonContent);
// Gunakan doc
// Automatically dispose di akhir scope
```

---

### Best Practice 5: Input Validation

**❌ BAD - Minimal validation:**
```csharp
long amount = long.Parse(userInput);  // Bisa throw jika invalid
```

**✅ GOOD - Multi-level validation:**
```csharp
// Level 1: Format check
if (!long.TryParse(userInput, out long amount))
{
    Console.WriteLine("Invalid format");
    return;
}

// Level 2: Range check
if (amount <= 0)
{
    Console.WriteLine("Amount must be positive");
    return;
}

// Level 3: Business logic check
if (amount > MAX_TRANSFER_AMOUNT)
{
    Console.WriteLine("Exceeds maximum transfer amount");
    return;
}

// All passed, process
ProcessTransfer(amount);
```

---

## 🎭 ANALOGI DUNIA NYATA

### Analogi 1: Restoran Configuration

**Hardcoded (Buruk):**
```
Menu restoran di-hardcode di kode program:
- Nasi Goreng: Rp 50.000
- Mie Goreng: Rp 40.000

Jika ingin ubah harga:
1. Call programmer
2. Tunggu programmer edit kode
3. Recompile dan deploy
4. Restart sistem POS
5. Downtime!
```

**Runtime Configuration (Bagus):**
```
Menu restoran di-simpan di file eksternal:
menu.json:
{
  "items": [
    {"name": "Nasi Goreng", "price": 50000},
    {"name": "Mie Goreng", "price": 40000}
  ]
}

Jika ingin ubah harga:
1. Edit menu.json
2. Save
3. Sistem baca config baru
4. Harga langsung berubah
5. Tidak perlu downtime!
```

---

### Analogi 2: Mobil vs Hardcoded Settings

**Hardcoded Settings (Seperti mobil dengan fitur tetap):**
```
Kalau setting sensitivity brake hardcoded:
- Didesain untuk road type "highway"
- Kalau mau pindah ke "city", harus modifikasi car
- Biaya besar, waktu lama

Tidak practical!
```

**Runtime Configuration (Seperti mobil modern):**
```
Mobil modern punya mode:
- Highway mode
- City mode
- Off-road mode
- Sport mode

Tinggal pilih mode, semua setting otomatis berubah:
- Brake sensitivity
- Suspension
- Engine power
- Transmission behavior

Tanpa modifikasi hardware!
```

---

### Analogi 3: Restoran Chain

**Hardcoded (Tidak scalable):**
```
Hardcoded bias per restaurant:
- Jakarta restaurant: Nasi Goreng Rp 50.000
- Surabaya restaurant: Nasi Goreng Rp 40.000
- Medan restaurant: Nasi Goreng Rp 45.000

Kalau ada 100 restaurant, butuh 100 different apps!
Maintenance nightmare!
```

**Runtime Configuration (Scalable):**
```
Satu aplikasi yang sama, tapi multiple config:
- config_jakarta.json: {"price": 50000}
- config_surabaya.json: {"price": 40000}
- config_medan.json: {"price": 45000}

App automatically read local config!
Maintenance simple, sama untuk semua!
```

---

## 📊 DIAGRAM DAN VISUALISASI

### Diagram 1: Request Flow dalam Program

```
┌──────────────────────────┐
│ User jalankan program    │
└────────────┬─────────────┘
             │
             ▼
┌──────────────────────────────────────┐
│ Program Load                         │
│ - Read bank_transfer_config.json     │
│ - Parse JSON                         │
│ - Create BankTransferConfig object   │
└────────────┬─────────────────────────┘
             │
             ▼
┌──────────────────────────────────────┐
│ Prompt user untuk input amount       │
└────────────┬─────────────────────────┘
             │ User input
             ▼
┌──────────────────────────────────────┐
│ Validate & Parse input               │
│ - TryParse() untuk convert string    │
│ - Check range/format                 │
└────────────┬─────────────────────────┘
             │
       ┌─────┴─────┐
       │           │
    (Valid)    (Invalid)
       │           │
       ▼           ▼
    [Lanjut]  [Show error]
       │           │
       │           └─── Loop ke input
       │
       ▼
┌──────────────────────────────────────┐
│ Calculate transfer fee               │
│ - Compare amount vs Threshold config │
│ - Apply LowFee atau HighFee          │
└────────────┬─────────────────────────┘
             │
             ▼
┌──────────────────────────────────────┐
│ Display transfer method options      │
│ - Loop through Methods list          │
│ - Print dengan nomor 1, 2, 3, 4      │
└────────────┬─────────────────────────┘
             │ User select method
             ▼
┌──────────────────────────────────────┐
│ Request confirmation                 │
│ - Show confirmation text dari config │
│ - Perform case-insensitive compare   │
└────────────┬─────────────────────────┘
             │ User input
             ▼
┌──────────────────────────────────────┐
│ Display result                       │
│ - "Completed" atau "Cancelled"       │
│ - Depend on confirmation & config    │
└────────────┬─────────────────────────┘
             │
             ▼
┌──────────────────────────────────────┐
│ Program Exit                         │
└──────────────────────────────────────┘
```

---

### Diagram 2: Configuration Loading Sequence

```
File system                     Memory                 Variables

bank_transfer_
config.json
    │
    │ File.ReadAllText()
    ▼
"{\"lang\":\"en\",...}"  ────→  string jsonContent

    │ JsonDocument.Parse()
    ▼
JsonDocument
    │
    │ RootElement
    └─→ JsonElement ──────→ Extracted to properties
        │
        ├─ ["lang"]
        │   │ GetString()
        │   └──────→ string Lang = "en"
        │
        ├─ ["transfer"]
        │   ├─ ["threshold"]
        │   │  │ GetInt64()
        │   │  └──────→ long Threshold = 25000000
        │   └─ ["low_fee"]
        │      │ GetInt64()
        │      └──────→ long LowFee = 6500
        │
        └─ ["methods"]
            │ EnumerateArray()
            ├─ [0] "RTO (real-time)" ──→ Methods.Add()
            ├─ [1] "SKN"             ──→ Methods.Add()
            └─ [2] "RTGS"            ──→ Methods.Add()

Result: BankTransferConfig object dengan semua properties ter-populate!
```

---

### Diagram 3: Exception Handling Path

```
LoadConfigurationFromJson()
        │
        ▼
    Try Block
        │
        ├─→ File.ReadAllText()
        │   │
        │   ├─→ SUCCESS: Continue
        │   └─→ FILE NOT FOUND: IOException thrown
        │
        ├─→ JsonDocument.Parse()
        │   │
        │   ├─→ SUCCESS: Continue
        │   └─→ INVALID JSON: JsonException thrown
        │
        └─→ Extract properties
            │
            ├─→ SUCCESS: Values assigned
            └─→ TYPE ERROR: Exception thrown

Exception thrown?
    │
    ├─→ JsonException
    │   └─→ catch (JsonException)
    │       │ Handle JSON error
    │       └─→ Use default values
    │
    ├─→ IOException
    │   └─→ catch (IOException)
    │       │ Handle I/O error
    │       └─→ Use default values
    │
    └─→ Other Exception
        └─→ catch (Exception)
            │ Handle generic error
            └─→ Use default values

Result: Default values remain unchanged
Program continues without crash! ✅
```

---

### Diagram 4: Ternary Operator Flow

```
config.Lang == "en" ? "English text" : "Indonesian text"

    │
    ▼
Condition evaluation
    │
    ├─ YES (config.Lang == "en")
    │   │
    │   └─→ Return "English text"
    │
    └─ NO (config.Lang != "en")
        │
        └─→ Return "Indonesian text"

Result: String di-select based on condition
String tersimpan dalam variable
Variable di-print ke console
```

---

### Diagram 5: Object Lifecycle

```
Timeline dari program start hingga selesai:

Program Start
    │
    ▼
┌──────────────────────────────────────┐
│ BankTransferConfig config = new...   │
│                                      │
│ Constructor executed:                │
│ 1. Default values set                │
│ 2. LoadConfigurationFromJson() call  │
│ 3. File JSON dibaca & parsed         │
│ 4. Properties di-populate            │
└──────────────┬───────────────────────┘
               │
               ▼ Config object ready
┌──────────────────────────────────────┐
│ Program Logic                        │
│                                      │
│ config.Lang used      (accessed)     │
│ config.Threshold used (accessed)     │
│ config.Methods used   (accessed)     │
│ ... multiple times                   │
└──────────────┬───────────────────────┘
               │
               ▼ Program selesai
┌──────────────────────────────────────┐
│ Program Cleanup                      │
│                                      │
│ config object destroyed              │
│ Memory released                      │
│ Resources closed                     │
└──────────────┬───────────────────────┘
               │
               ▼
Program End
```

---

## 🎯 KESIMPULAN KONSEP

Runtime Configuration adalah teknik essential dalam modern software development:

1. **Flexibility** - Settings dapat diubah tanpa recompile
2. **Maintainability** - Mudah di-manage dan di-update
3. **Scalability** - Dapat support multiple environments/configurations
4. **Robustness** - Program tetap jalan meski ada masalah dengan config
5. **Professional** - Industry standard practice

**Dengan memahami konsep ini, Anda sudah siap untuk:**
- ✅ Build scalable applications
- ✅ Implement professional development practices
- ✅ Handle real-world business requirements
- ✅ Manage complex system configurations

**Terus belajar dan practice! 🚀**

---

**Document Status:** ✅ Complete  
**Version:** 1.0  
**Difficulty Level:** ⭐⭐⭐ (Intermediate)

---
