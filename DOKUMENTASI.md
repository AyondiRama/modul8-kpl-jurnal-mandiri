# 📚 DOKUMENTASI LENGKAP PROGRAM SISTEM TRANSFER BANK BILINGUAL

**Tugas Praktikum:** Modul 8 - Runtime Configuration  
**Mata Kuliah:** Informatika, Universitas Telkom  
**Topik:** Implementasi Runtime Configuration menggunakan C# .NET  
**Tanggal Pembuatan:** 2024

---

## 📖 DAFTAR ISI

1. [Ringkasan Program](#ringkasan-program)
2. [Arsitektur dan Desain](#arsitektur-dan-desain)
3. [Struktur File Proyek](#struktur-file-proyek)
4. [Penjelasan Teknis Kode](#penjelasan-teknis-kode)
5. [Panduan Instalasi dan Setup](#panduan-instalasi-dan-setup)
6. [Cara Menjalankan Program](#cara-menjalankan-program)
7. [Contoh Output dan Skenario](#contoh-output-dan-skenario)
8. [Modifikasi dan Kustomisasi](#modifikasi-dan-kustomisasi)
9. [Troubleshooting](#troubleshooting)
10. [Konsep Pembelajaran](#konsep-pembelajaran)
11. [FAQ (Pertanyaan Umum)](#faq-pertanyaan-umum)

---

## 🎯 RINGKASAN PROGRAM

### Deskripsi Singkat

Program ini adalah **simulasi sistem transfer bank** yang diimplementasikan sebagai **console application** di .NET 10. Program menerapkan konsep **Runtime Configuration**, di mana semua pengaturan aplikasi dibaca dari file konfigurasi JSON eksternal saat program berjalan, bukan hardcoded di dalam kode.

### Fitur Utama

| Fitur | Deskripsi |
|-------|-----------|
| **Bilingual** | Mendukung bahasa Inggris (en) dan Indonesia (id) |
| **Input Transfer** | User dapat memasukkan jumlah uang yang akan di-transfer |
| **Perhitungan Biaya** | Biaya dinamis berdasarkan threshold yang dikonfigurasi |
| **Pilihan Metode** | User dapat memilih metode transfer dari list yang tersedia |
| **Konfirmasi Transaksi** | Proses konfirmasi dengan validasi input case-insensitive |
| **Konfigurasi Eksternal** | Semua pengaturan di-manage melalui file JSON |
| **Error Handling** | Program tidak crash meski file konfigurasi tidak ditemukan |

### Use Case / Alur Umum

```
1. User jalankan program
   ↓
2. Program membaca file konfigurasi JSON
   ↓
3. User memasukkan jumlah transfer
   ↓
4. Program menampilkan biaya transfer berdasarkan konfigurasi
   ↓
5. User memilih metode transfer
   ↓
6. User mengkonfirmasi transaksi
   ↓
7. Program menampilkan hasil (berhasil/dibatalkan)
```

---

## 🏗️ ARSITEKTUR DAN DESAIN

### Pola Desain yang Digunakan

#### 1. **Runtime Configuration Pattern**
```
┌─────────────────────────────────────┐
│   bank_transfer_config.json         │
│   (File Eksternal - Settings)       │
└────────────────┬────────────────────┘
                 │ Dibaca saat runtime
                 ▼
┌─────────────────────────────────────┐
│   BankTransferConfig                │
│   (Kelas Pengelola Konfigurasi)     │
└────────────────┬────────────────────┘
                 │ Menyediakan properti
                 ▼
┌─────────────────────────────────────┐
│   Program.cs                        │
│   (Logika Aplikasi Utama)           │
└─────────────────────────────────────┘
```

**Keuntungan:**
- Perubahan setting tanpa recompile
- Maintenance mudah
- Flexible untuk multiple environment

#### 2. **Separation of Concerns (SoC)**

| Tanggung Jawab | Komponen |
|---|---|
| Pengelolaan Konfigurasi | `BankTransferConfig.cs` |
| UI & Alur Program | `Program.cs` |
| Data Konfigurasi | `bank_transfer_config.json` |

#### 3. **Encapsulation**

```csharp
public class BankTransferConfig
{
    // Property hanya bisa dibaca dari luar (public get)
    // Hanya bisa diubah dari dalam class (private set)
    public string Lang { get; private set; }

    // Ini mencegah modifikasi yang tidak terkontrol
}
```

#### 4. **Graceful Degradation**

```
File JSON tidak ada?
    ↓
    └─→ Gunakan nilai default
        └─→ Program tetap jalan tanpa crash
```

---

## 📁 STRUKTUR FILE PROYEK

```
modul8-kpl-jurnal-mandiri/
│
├── Program.cs                          [Logika utama aplikasi]
├── BankTransferConfig.cs               [Kelas pengelola konfigurasi]
├── bank_transfer_config.json           [File konfigurasi eksternal]
├── modul8-kpl-jurnal-mandiri.csproj    [Konfigurasi project]
├── .gitignore                          [Pengabaian Git]
├── DOKUMENTASI.md                      [File ini]
│
├── bin/
│   └── Debug/net10.0/
│       ├── bank_transfer_config.json   [Copy dari source]
│       └── [executable files]
│
└── obj/
    └── [file build kompilasi]
```

### Penjelasan Setiap File

#### `Program.cs` (≈ 100 baris)
- **Fungsi:** Logika utama program
- **Konten:** Input user, perhitungan, tampilan output
- **Karakteristik:** Menggunakan top-level statements (.NET 10)

#### `BankTransferConfig.cs` (≈ 200 baris)
- **Fungsi:** Mengelola pembacaan file JSON
- **Konten:** Class dengan 7 properti public dan 1 private method
- **Karakteristik:** XML documentation comments, exception handling

#### `bank_transfer_config.json` (≈ 13 baris)
- **Fungsi:** File konfigurasi eksternal
- **Format:** JSON terstruktur
- **Lokasi:** Dikopy ke `bin/Debug/net10.0/` saat build

#### `modul8-kpl-jurnal-mandiri.csproj`
- **Fungsi:** Konfigurasi project Visual Studio
- **Isi:** Target framework, dependencies, copy directives
- **Penting:** Ada bagian `<ItemGroup>` untuk copy file JSON

#### `.gitignore`
- **Fungsi:** Memberitahu Git file mana yang tidak di-commit
- **Isi:** `bin/`, `obj/`, `.vs/`, file `.user`, dll

#### `DOKUMENTASI.md`
- **Fungsi:** File dokumentasi lengkap (Anda sedang membacanya)
- **Format:** Markdown untuk readability di GitHub, VS Code, dll

---

## 💻 PENJELASAN TEKNIS KODE

### Part 1: Class BankTransferConfig.cs

#### Bagian 1.1 - Import dan Class Declaration

```csharp
using System.Text.Json;

/// <summary>
/// Class BankTransferConfig bertugas untuk membaca dan mengelola konfigurasi 
/// sistem transfer bank dari file JSON eksternal (bank_transfer_config.json).
/// </summary>
public class BankTransferConfig
```

**Penjelasan:**
- `using System.Text.Json;` → Import namespace untuk parsing JSON (built-in .NET)
- `/// <summary>` → XML documentation (tampil di IntelliSense)
- `public` → Dapat diakses dari mana saja

**Alasan Teknis:**
- `System.Text.Json` lebih ringan & cepat dibanding Newtonsoft.Json
- Tidak perlu install NuGet package tambahan
- Native support di .NET 6+

---

#### Bagian 1.2 - Property Declarations

```csharp
public string Lang { get; private set; }
```

**Anatomis Property:**
```
public      ← Akses modifier: dapat diakses dari luar
string      ← Tipe data: text
Lang        ← Nama property
{ get; }    ← Getter: mengambil nilai
private set ← Setter: hanya bisa diubah dari dalam class
;
```

**Contoh Penggunaan:**
```csharp
BankTransferConfig config = new BankTransferConfig();

// Ini diizinkan (get)
string bahasa = config.Lang;  // ✅ OK
Console.WriteLine(bahasa);    // Output: "en"

// Ini TIDAK diizinkan (private set)
config.Lang = "fr";           // ❌ ERROR: Tidak bisa set dari luar

// Ini diizinkan (set dari dalam class saja, di constructor/method)
// Lihat di method LoadConfigurationFromJson() bagian setter
```

**Properti yang Dideklarasikan:**

```csharp
/// Menyimpan bahasa aplikasi ("en" atau "id")
public string Lang { get; private set; }

/// Batas nilai transfer yang menentukan kategori biaya (dalam Rp)
public long Threshold { get; private set; }

/// Biaya transfer untuk jumlah kecil (≤ Threshold)
public long LowFee { get; private set; }

/// Biaya transfer untuk jumlah besar (> Threshold)
public long HighFee { get; private set; }

/// Daftar metode transfer yang tersedia
public List<string> Methods { get; private set; }

/// Teks konfirmasi bahasa Inggris ("yes" atau "Yeah", dll)
public string ConfirmationEn { get; private set; }

/// Teks konfirmasi bahasa Indonesia ("ya" atau "iya", dll)
public string ConfirmationId { get; private set; }
```

**Mengapa `long` bukan `int`?**
- `int` range: -2.147.483.648 sampai 2.147.483.647 (±2 miliar)
- `long` range: -9.223.372.036.854.775.808 sampai 9.223.372.036.854.775.807 (±9 triliun)
- Transfer bank bisa jutaan/miliaran, lebih aman pakai `long`

---

#### Bagian 1.3 - Constructor

```csharp
public BankTransferConfig()
{
    // Langkah 1: Inisialisasi nilai default
    Lang = "en";
    Threshold = 25000000;
    LowFee = 6500;
    HighFee = 15000;
    Methods = new List<string> { "RTO (real-time)", "SKN", "RTGS", "BI FAST" };
    ConfirmationEn = "yes";
    ConfirmationId = "ya";

    // Langkah 2: Coba membaca file konfigurasi
    LoadConfigurationFromJson();
}
```

**Alur Eksekusi:**

1. **Langkah 1 - Set Default Values**
   ```csharp
   Lang = "en";  // Set bahasa default ke Inggris
   ```
   - Semua properti diinisialisasi dengan nilai aman
   - Jika file JSON tidak ada, nilai default ini yang dipakai

2. **Langkah 2 - Load dari File**
   ```csharp
   LoadConfigurationFromJson();
   ```
   - Memanggil method untuk membaca file JSON
   - Jika file ditemukan dan valid, overwrite nilai default
   - Jika file tidak ditemukan/error, tetap pakai default (tidak crash)

**Diagram Alur Constructor:**

```
┌─────────────────────────────────────────┐
│ new BankTransferConfig()                │
└────────────────┬────────────────────────┘
                 │
                 ▼
    ┌────────────────────────────┐
    │ Set Nilai Default:         │
    │ - Lang = "en"              │
    │ - Threshold = 25000000     │
    │ - LowFee = 6500            │
    │ - dll...                   │
    └────────────────┬───────────┘
                     │
                     ▼
        ┌────────────────────────────┐
        │ Panggil                    │
        │ LoadConfigurationFromJson()│
        └────────────────┬───────────┘
                         │
                 ┌───────┴────────┐
                 │                │
            (File Ada)         (Tidak Ada)
                 │                │
                 ▼                ▼
           [Parse JSON]    [Gunakan Default]
                 │                │
                 └───────┬────────┘
                         │
                         ▼
        ┌────────────────────────────┐
        │ Constructor Selesai        │
        │ Config siap digunakan      │
        └────────────────────────────┘
```

---

#### Bagian 1.4 - Private Method LoadConfigurationFromJson()

```csharp
private void LoadConfigurationFromJson()
{
    try
    {
        // Tentukan path file
        string configPath = Path.Combine(
            Directory.GetCurrentDirectory(), 
            "bank_transfer_config.json"
        );
```

**Penjelasan `Directory.GetCurrentDirectory()`:**

```
Saat run di Visual Studio:
  ↓ (Debug mode)
  C:\Users\YONDEV\source\repos\modul8-kpl-jurnal-mandiri\bin\Debug\net10.0\

Saat run executable langsung:
  ↓
  [Folder tempat .exe berada]
```

**Alasan menggunakan ini:**
- Relatif terhadap execution folder, tidak hardcoded absolute path
- Program dapat dipindah ke folder lain tanpa error
- File JSON harus di folder yang sama dengan executable

```csharp
        if (!File.Exists(configPath))
        {
            return;  // Tidak ada file, pakai default
        }
```

**Penjelasan:**
- `File.Exists()` → Cek apakah file ada tanpa throw exception
- `!` (negation) → Jika file TIDAK ada...
- `return` → Exit method, gunakan nilai default

**Diagram Logika:**

```
File ada? 
├─ YA  → Lanjut baca file
└─ TIDAK → return (gunakan default)
```

```csharp
        string jsonContent = File.ReadAllText(configPath);
```

**Apa yang terjadi:**
```
File: bank_transfer_config.json
│
├─ Berisi:
│  {
│    "lang": "en",
│    "transfer": {
│      "threshold": 25000000,
│      ...
│    }
│  }
│
▼
File.ReadAllText()
│
▼
string jsonContent = 
  "{\"lang\": \"en\", \"transfer\": {...}}"

(Seluruh file menjadi satu string)
```

```csharp
        using (JsonDocument doc = JsonDocument.Parse(jsonContent))
        {
            JsonElement root = doc.RootElement;
```

**Penjelasan `using` Statement:**

```csharp
using (ResourceType variable = new ResourceType())
{
    // Gunakan resource di sini
}
// Setelah block selesai, resource otomatis di-dispose (bersihkan)
```

**Keuntungan `using`:**
- Otomatis cleanup memory
- Tidak perlu manual `.Dispose()`
- Best practice untuk resource management

**Penjelasan `JsonDocument.Parse()`:**

```
Input: string jsonContent (raw JSON text)
  ↓
JsonDocument.Parse(jsonContent)
  ↓
Parse menjadi struktur terorganisir
  ↓
Output: JsonDocument object

Dari sini kita bisa akses:
- doc.RootElement → Object root dari JSON
  ├─ RootElement["lang"] → Nilai "lang"
  ├─ RootElement["transfer"] → Object "transfer"
  │  ├─ ["threshold"]
  │  ├─ ["low_fee"]
  │  └─ ["high_fee"]
  ├─ RootElement["methods"] → Array
  └─ RootElement["confirmation"]
```

```csharp
            if (root.TryGetProperty("lang", out JsonElement langElement))
            {
                string langValue = langElement.GetString();
                if (!string.IsNullOrEmpty(langValue))
                {
                    Lang = langValue;
                }
            }
```

**Penjelasan Baris per Baris:**

| Baris | Penjelasan |
|-------|-----------|
| `root.TryGetProperty("lang", ...)` | Cek apakah property "lang" ada di root |
| `out JsonElement langElement` | Jika ada, tampung nilainya di variable `langElement` |
| `langElement.GetString()` | Extract value sebagai string |
| `!string.IsNullOrEmpty(langValue)` | Cek string tidak kosong/null |
| `Lang = langValue` | Assign ke property (via setter dalam method ini) |

**Mengapa `TryGetProperty` bukan `GetProperty`?**

```csharp
// Cara SALAH (akan crash jika property tidak ada)
string value = root.GetProperty("lang").GetString();
// ❌ Jika "lang" tidak ada → JsonException → program crash

// Cara BENAR (aman, tidak crash)
if (root.TryGetProperty("lang", out JsonElement element))
{
    string value = element.GetString();
    // ✅ Hanya dieksekusi jika "lang" ada
}
```

```csharp
            if (root.TryGetProperty("transfer", out JsonElement transferElement))
            {
                if (transferElement.TryGetProperty("threshold", out JsonElement thresholdElement))
                {
                    Threshold = thresholdElement.GetInt64();
                }
                // ... dan seterusnya untuk low_fee, high_fee
            }
```

**Penjelasan Nested Property:**

JSON structure:
```json
{
  "transfer": {
    "threshold": 25000000,
    "low_fee": 6500
  }
}
```

Cara akses di C#:
```csharp
// Langkah 1: Akses object "transfer"
root.TryGetProperty("transfer", out JsonElement transferElement)

// Langkah 2: Dari transferElement, akses "threshold"
transferElement.TryGetProperty("threshold", out JsonElement thresholdElement)

// Langkah 3: Extract value sebagai long (64-bit integer)
Threshold = thresholdElement.GetInt64();
```

```csharp
            if (root.TryGetProperty("methods", out JsonElement methodsElement))
            {
                if (methodsElement.ValueKind == JsonValueKind.Array)
                {
                    Methods.Clear();
                    foreach (JsonElement method in methodsElement.EnumerateArray())
                    {
                        string methodValue = method.GetString();
                        if (!string.IsNullOrEmpty(methodValue))
                        {
                            Methods.Add(methodValue);
                        }
                    }
                }
            }
```

**Penjelasan Handle Array JSON:**

JSON array:
```json
{
  "methods": ["RTO (real-time)", "SKN", "RTGS", "BI FAST"]
}
```

Cara process di C#:

```csharp
// Langkah 1: Cek apakah "methods" adalah array
if (methodsElement.ValueKind == JsonValueKind.Array)
{
    // Langkah 2: Kosongkan list default
    Methods.Clear();

    // Langkah 3: Loop setiap item dalam array
    foreach (JsonElement method in methodsElement.EnumerateArray())
    {
        // Langkah 4: Extract string value
        string methodValue = method.GetString();

        // Langkah 5: Validasi tidak kosong
        if (!string.IsNullOrEmpty(methodValue))
        {
            // Langkah 6: Tambah ke list
            Methods.Add(methodValue);
        }
    }
}
```

**Output hasil:**
```csharp
Methods = new List<string> 
{
    "RTO (real-time)",
    "SKN", 
    "RTGS",
    "BI FAST"
}
```

```csharp
        catch (JsonException)
        {
            // JSON format tidak valid, gunakan default
        }
        catch (IOException)
        {
            // Error saat membaca file, gunakan default
        }
        catch (Exception)
        {
            // Error lainnya, gunakan default
        }
```

**Exception Handling Strategy:**

```
Exception terjadi?
    ├─ JsonException    → JSON malformed → gunakan default
    ├─ IOException      → File error → gunakan default
    └─ Exception lain   → Unknown error → gunakan default

Hasil: Program TIDAK crash, tetap jalan dengan nilai default
```

**Alasan Penting:**
- Aplikasi robust dan user-friendly
- Tidak membuat user frustrated dengan crash
- Business continuity terjaga

---

### Part 2: Program.cs - Logika Aplikasi Utama

#### Bagian 2.1 - Inisialisasi dan Input Jumlah Transfer

```csharp
BankTransferConfig config = new BankTransferConfig();
```

**Apa yang terjadi:**
1. Constructor dipanggil
2. Nilai default di-set
3. File JSON dibaca (jika ada)
4. Instance `config` siap dengan semua setting

```csharp
string promptTransferAmount = config.Lang == "en"
    ? "Please insert the amount of money to transfer:"
    : "Masukkan jumlah uang yang akan di-transfer:";

Console.WriteLine(promptTransferAmount);
```

**Penjelasan Ternary Operator:**

```csharp
kondisi ? nilaiJikaBenar : nilaiJikaSalah

Contoh:
config.Lang == "en" 
    ? "Please insert..." 
    : "Masukkan..."

Artinya:
Jika config.Lang sama dengan "en"
    → gunakan "Please insert..."
    Jika tidak
    → gunakan "Masukkan..."
```

**Ekuivalen dengan if-else:**
```csharp
if (config.Lang == "en")
{
    promptTransferAmount = "Please insert...";
}
else
{
    promptTransferAmount = "Masukkan...";
}
```

**Mengapa ternary lebih bagus untuk kasus ini:**
- Lebih ringkas dan readable
- Syntax seperti formulasi mathematical
- Cocok untuk assignment sederhana

```csharp
long transferAmount = 0;
bool validInput = false;

while (!validInput)
{
    Console.Write("> ");
    string userInput = Console.ReadLine() ?? "";

    if (long.TryParse(userInput, out long parsedAmount))
    {
        transferAmount = parsedAmount;
        validInput = true;
    }
    else
    {
        string errorMessage = config.Lang == "en"
            ? "Invalid input. Please enter a valid number."
            : "Input tidak valid. Silakan masukkan angka yang benar.";
        Console.WriteLine(errorMessage);
    }
}
```

**Diagram Input Validation Loop:**

```
┌─────────────────────────────────┐
│ validInput = false              │
│ Loop while (!validInput)        │
└────────────────┬────────────────┘
                 │
                 ▼
    ┌───────────────────────────┐
    │ User input angka? (Y/N)   │
    └────────────┬──────────────┘
                 │
         ┌───────┴────────┐
         │                │
        (YA)             (TIDAK)
         │                │
         ▼                ▼
    [validInput  [Tampil error,
     = true]     loop ulang]
         │                │
         └───────┬────────┘
                 │
                 ▼
    ┌───────────────────────────┐
    │ Keluar loop, ada nilai    │
    │ transferAmount yang valid  │
    └───────────────────────────┘
```

**Penjelasan `long.TryParse()`:**

```csharp
long.TryParse(userInput, out long parsedAmount)

Parameter:
- userInput: String yang ingin diparse (misal "20000000")
- out long parsedAmount: Variable menampung hasil parse

Return value (bool):
- true: Parse berhasil, parsedAmount berisi nilai
- false: Parse gagal, parsedAmount = 0

Contoh:
Input "20000000"
    ↓
TryParse()
    ↓
Return: true, parsedAmount = 20000000

Input "abc"
    ↓
TryParse()
    ↓
Return: false, parsedAmount = 0 (tidak diubah)
```

**Mengapa `??` (Null-coalescing operator)?**

```csharp
string userInput = Console.ReadLine() ?? "";

Artinya:
- Console.ReadLine() mengembalikan string atau null
- Jika null → gunakan string kosong ""
- Jika ada nilai → gunakan nilai tersebut

Contoh:
Skenario 1: User input "hello"
    ↓ ReadLine() return "hello"
    ↓ ?? tidak perlu, gunakan "hello"

Skenario 2: User tekan Ctrl+Z (EOF)
    ↓ ReadLine() return null
    ↓ ?? gunakan ""
    ↓ userInput = ""
```

---

#### Bagian 2.2 - Perhitungan Biaya Transfer

```csharp
long transferFee = transferAmount <= config.Threshold
    ? config.LowFee
    : config.HighFee;
```

**Logika Perhitungan Biaya:**

```
IF transfer amount <= threshold THEN
    biaya = low_fee
ELSE
    biaya = high_fee

Contoh dengan nilai default:
- Threshold = 25.000.000
- LowFee = 6.500
- HighFee = 15.000

Transfer 20.000.000:
    20.000.000 <= 25.000.000 → TRUE → biaya = 6.500

Transfer 30.000.000:
    30.000.000 <= 25.000.000 → FALSE → biaya = 15.000
```

```csharp
long totalAmount = transferAmount + transferFee;
```

**Perhitungan Total:**
```
totalAmount = transferAmount + transferFee

Contoh:
Transfer 20.000.000, biaya 6.500
    → Total = 20.000.000 + 6.500 = 20.006.500

Transfer 30.000.000, biaya 15.000
    → Total = 30.000.000 + 15.000 = 30.015.000
```

```csharp
Console.WriteLine($"Transfer fee = {transferFee:N0}");
Console.WriteLine($"Total amount = {totalAmount:N0}");
```

**String Interpolation & Number Formatting:**

```csharp
$"Transfer fee = {transferFee:N0}"

Penjelasan:
$ → String interpolation
{transferFee:N0} → Insert nilai transferFee dengan format N0
  N0 = Number format dengan separator ribuan, 0 desimal

Contoh output:
transferFee = 6500
    ↓ Format N0
"6,500" (US locale)
atau
"6.500" (ID locale)

Contoh lengkap:
transferFee = 6500
Output: "Transfer fee = 6,500"
```

---

#### Bagian 2.3 - Pilih Metode Transfer

```csharp
string selectMethodHeader = config.Lang == "en"
    ? "Select transfer method:"
    : "Pilih metode transfer:";
Console.WriteLine(selectMethodHeader);

for (int i = 0; i < config.Methods.Count; i++)
{
    Console.WriteLine($"{i + 1}. {config.Methods[i]}");
}
```

**Penjelasan Loop for:**

```csharp
for (int i = 0; i < config.Methods.Count; i++)

Bagian-bagian:
- int i = 0: Inisialisasi counter dimulai dari 0
- i < config.Methods.Count: Loop selama i lebih kecil dari jumlah methods
- i++: Increment i setiap iterasi

Visualisasi:
Iterasi 1: i=0, output "1. RTO (real-time)"          (i+1=1, Methods[0])
Iterasi 2: i=1, output "2. SKN"                      (i+1=2, Methods[1])
Iterasi 3: i=2, output "3. RTGS"                     (i+1=3, Methods[2])
Iterasi 4: i=3, output "4. BI FAST"                  (i+1=4, Methods[3])
Loop selesai: i=4, tidak lagi < 4
```

**Alasan `i + 1`:**
- Array adalah 0-based (index mulai 0)
- User melihat nomor 1-based (nomor mulai 1)
- Methods[0] → user lihat sebagai "1."
- Methods[3] → user lihat sebagai "4."

```csharp
int selectedMethodIndex = -1;
bool validMethodChoice = false;

while (!validMethodChoice)
{
    Console.Write("> ");
    string methodInput = Console.ReadLine() ?? "";

    if (int.TryParse(methodInput, out int methodChoice))
    {
        if (methodChoice >= 1 && methodChoice <= config.Methods.Count)
        {
            selectedMethodIndex = methodChoice - 1;
            validMethodChoice = true;
        }
        else
        {
            string errorMsg = config.Lang == "en"
                ? $"Invalid choice. Please select between 1 and {config.Methods.Count}."
                : $"Pilihan tidak valid. Silakan pilih antara 1 dan {config.Methods.Count}.";
            Console.WriteLine(errorMsg);
        }
    }
    else
    {
        string errorMsg = config.Lang == "en"
            ? "Invalid input. Please enter a number."
            : "Input tidak valid. Silakan masukkan angka.";
        Console.WriteLine(errorMsg);
    }
}
```

**Validasi 2-Tingkat:**

Tingkat 1: Cek format input
```csharp
int.TryParse(methodInput, out int methodChoice)

Input "2" → OK, methodChoice = 2
Input "abc" → FAIL, tampil error "Invalid input"
```

Tingkat 2: Cek range nilai
```csharp
if (methodChoice >= 1 && methodChoice <= config.Methods.Count)

methodChoice = 1 dan Methods.Count = 4
1 >= 1 ✓ AND 1 <= 4 ✓ → VALID

methodChoice = 5 dan Methods.Count = 4
5 >= 1 ✓ AND 5 <= 4 ✗ → INVALID, tampil error
```

**Diagram Validasi Metode:**

```
Input dari user
    ↓
[TryParse ke int]
    ├─ GAGAL → "Invalid input. Please enter a number."
    └─ SUKSES → Lanjut
        ↓
    [Cek range: 1 sampai 4]
        ├─ LUAR RANGE → "Invalid choice. Please select between..."
        └─ VALID → Lanjut
            ↓
        [selectedMethodIndex = methodChoice - 1]
        [validMethodChoice = true]
        [Keluar loop]
```

---

#### Bagian 2.4 - Konfirmasi Transaksi

```csharp
string confirmationText = config.Lang == "en"
    ? config.ConfirmationEn
    : config.ConfirmationId;
```

**Pengambilan Teks Konfirmasi:**

```
Jika Lang == "en"
    → gunakan config.ConfirmationEn (default: "yes")
Jika Lang == "id"
    → gunakan config.ConfirmationId (default: "ya")
```

```csharp
string confirmationPrompt = config.Lang == "en"
    ? $"Please type \"{confirmationText}\" to confirm the transaction:"
    : $"Ketik \"{confirmationText}\" untuk mengkonfirmasi transaksi:";
Console.WriteLine(confirmationPrompt);

Console.Write("> ");
string confirmationInput = Console.ReadLine() ?? "";
```

**Contoh Output:**

```
Jika Lang = "en" dan confirmationText = "yes":
"Please type "yes" to confirm the transaction:"

Jika Lang = "id" dan confirmationText = "ya":
"Ketik "ya" untuk mengkonfirmasi transaksi:"
```

```csharp
bool isConfirmed = confirmationInput.Equals(
    confirmationText, 
    StringComparison.OrdinalIgnoreCase
);
```

**Penjelasan `.Equals()` dengan `OrdinalIgnoreCase`:**

```csharp
string.Equals(str1, str2, StringComparison.OrdinalIgnoreCase)

Artinya:
- Bandingkan str1 dengan str2
- Abaikan besar-kecil huruf (A == a)

Contoh:
confirmationText = "yes"

Input "yes"     → Equals("yes", OrdinalIgnoreCase) → TRUE
Input "YES"     → Equals("YES", OrdinalIgnoreCase) → TRUE
Input "Yes"     → Equals("Yes", OrdinalIgnoreCase) → TRUE
Input "yEs"     → Equals("yEs", OrdinalIgnoreCase) → TRUE
Input "no"      → Equals("no",  OrdinalIgnoreCase) → FALSE
```

**Mengapa Case-Insensitive Penting:**
- User-friendly: tidak perlu exact match
- Reduce frustration: user bisa input dengan berbagai cara
- Common practice: hampir semua aplikasi modern lakukan ini

```csharp
if (isConfirmed)
{
    string successMessage = config.Lang == "en"
        ? "The transfer is completed"
        : "Proses transfer berhasil";
    Console.WriteLine(successMessage);
}
else
{
    string cancelMessage = config.Lang == "en"
        ? "Transfer is cancelled"
        : "Transfer dibatalkan";
    Console.WriteLine(cancelMessage);
}
```

**Hasil Akhir:**
- Jika confirmed → "The transfer is completed"
- Jika tidak confirmed → "Transfer is cancelled"

---

## 🚀 PANDUAN INSTALASI DAN SETUP

### Prasyarat

| Item | Versi | Deskripsi |
|------|-------|-----------|
| Visual Studio | 2022+ | IDE development (Community edition OK) |
| .NET SDK | 10.0 | Runtime untuk menjalankan C# |
| System RAM | 4GB+ | Minimum untuk smooth development |
| Storage | 5GB+ | Untuk VS + .NET SDK |

### Langkah 1: Install Visual Studio dan .NET 10 SDK

**Jika belum install:**

1. Download Visual Studio Community dari: https://visualstudio.microsoft.com/downloads/
2. Run installer
3. Pilih workload "ASP.NET and web development" dan ".NET desktop development"
4. Install .NET 10 SDK (included dalam installer)

**Verifikasi instalasi:**
```powershell
# Buka PowerShell
dotnet --version
# Output: 10.0.x (atau versi terbaru)
```

### Langkah 2: Create Project dan File

**Opsi A: Via Visual Studio GUI (Recommended)**

1. Buka Visual Studio
2. Click "Create a new project"
3. Pilih "Console App (.NET)" template
4. Input:
   - Project name: `modul8-kpl-jurnal-mandiri`
   - Location: `C:\Users\YONDEV\source\repos\`
   - Framework: `.NET 10.0`
5. Click "Create"

**Opsi B: Via Command Line**
```powershell
cd C:\Users\YONDEV\source\repos\
dotnet new console -n modul8-kpl-jurnal-mandiri -f net10.0
cd modul8-kpl-jurnal-mandiri
```

### Langkah 3: Copy File-File Kode

**File yang perlu dibuat:**

1. **BankTransferConfig.cs** - Copy dari dokumentasi Part 1
2. **Program.cs** - Copy dari dokumentasi Part 2
3. **bank_transfer_config.json** - Copy dari dokumentasi Part 3

Di Visual Studio:
1. Right-click project → "Add" → "New Item..."
2. Pilih "Class" untuk C# files, "JSON File" untuk JSON
3. Input nama file
4. Copy-paste kode

### Langkah 4: Configure .csproj

Edit file `.csproj`:

1. Right-click project → "Edit Project File"
2. Tambahkan section ini sebelum `</Project>`:

```xml
<ItemGroup>
  <None Update="bank_transfer_config.json">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
</ItemGroup>
```

3. Save file (Ctrl+S)

### Langkah 5: Build dan Test

```powershell
# Di folder project
dotnet build

# Jika OK → output "Build succeeded"
# Jika error → lihat error message dan perbaiki
```

---

## ▶️ CARA MENJALANKAN PROGRAM

### Opsi 1: Debug Mode (Recommended untuk Development)

```
Visual Studio
├─ Tekan F5
└─ atau Debug → Start Debugging

Program akan run dengan breakpoint enabled
```

### Opsi 2: Release Mode

```
Visual Studio
├─ Tekan Ctrl+F5
└─ atau Debug → Start Without Debugging

Program run normal tanpa debugger
```

### Opsi 3: Command Line

```powershell
# Terminal di project folder

dotnet run

# atau

dotnet run --configuration Release
```

### Opsi 4: Direct Executable

```powershell
# Folder: bin/Debug/net10.0/
C:\Users\YONDEV\source\repos\modul8-kpl-jurnal-mandiri\bin\Debug\net10.0\modul8-kpl-jurnal-mandiri.exe

# Double-click atau
.\modul8-kpl-jurnal-mandiri.exe
```

---

## 📊 CONTOH OUTPUT DAN SKENARIO

### Skenario 1: Bahasa Inggris, Transfer Kecil

**File Config:** `bank_transfer_config.json` dengan `"lang": "en"`

**User Input:**
```
20000000
1
yes
```

**Output Program:**
```
Please insert the amount of money to transfer:
> 20000000
Transfer fee = 6,500
Total amount = 20,006,500
Select transfer method:
1. RTO (real-time)
2. SKN
3. RTGS
4. BI FAST
> 1
Please type "yes" to confirm the transaction:
> yes
The transfer is completed
```

**Penjelasan:**
- Transfer 20 juta < 25 juta threshold
- Biaya low_fee = 6.500
- Total = 20.000.000 + 6.500 = 20.006.500
- Metode pilihan 1 = RTO (real-time)
- Konfirmasi "yes" diterima
- Transfer berhasil

---

### Skenario 2: Bahasa Indonesia, Transfer Besar

**File Config:** Ubah `"lang": "id"`

**User Input:**
```
35000000
4
ya
```

**Output Program:**
```
Masukkan jumlah uang yang akan di-transfer:
> 35000000
Biaya transfer = 15,000
Total biaya = 35,015,000
Pilih metode transfer:
1. RTO (real-time)
2. SKN
3. RTGS
4. BI FAST
> 4
Ketik "ya" untuk mengkonfirmasi transaksi:
> ya
Proses transfer berhasil
```

**Penjelasan:**
- Transfer 35 juta > 25 juta threshold
- Biaya high_fee = 15.000
- Total = 35.000.000 + 15.000 = 35.015.000
- Metode pilihan 4 = BI FAST
- Konfirmasi "ya" diterima
- Transfer berhasil

---

### Skenario 3: Input Error Handling

**User Input (dengan error):**
```
abc           ← Input tidak valid
50000000      ← Input valid
2             ← Metode tidak valid (harusnya 1-4)
3             ← Metode valid
NO            ← Konfirmasi tidak cocok
```

**Output Program:**
```
Please insert the amount of money to transfer:
> abc
Invalid input. Please enter a valid number.
> 50000000
Transfer fee = 15,000
Total amount = 50,015,000
Select transfer method:
1. RTO (real-time)
2. SKN
3. RTGS
4. BI FAST
> 2
Please type "yes" to confirm the transaction:
> NO
Transfer is cancelled
```

**Penjelasan:**
- Input "abc" → error, loop minta ulang
- Input "50000000" → valid, lanjut
- Transfer 50 juta > 25 juta → high_fee
- Metode dipilih nomor 3
- Konfirmasi "NO" (case-insensitive, but not match "yes")
- Transfer dibatalkan

---

### Skenario 4: Case-Insensitive Confirmation

**User Input:**
```
10000000
1
YES    ← Uppercase
```

**Output Program:**
```
Please insert the amount of money to transfer:
> 10000000
Transfer fee = 6,500
Total amount = 10,006,500
Select transfer method:
1. RTO (real-time)
2. SKN
3. RTGS
4. BI FAST
> 1
Please type "yes" to confirm the transaction:
> YES
The transfer is completed
```

**Penjelasan:**
- Input "YES" (uppercase) cocok dengan "yes" (lowercase)
- Karena menggunakan `StringComparison.OrdinalIgnoreCase`
- Transfer tetap berhasil

---

## ⚙️ MODIFIKASI DAN KUSTOMISASI

### Modifikasi 1: Menambah Metode Transfer

**Edit `bank_transfer_config.json`:**

Dari:
```json
"methods": ["RTO (real-time)", "SKN", "RTGS", "BI FAST"]
```

Menjadi:
```json
"methods": [
  "RTO (real-time)",
  "SKN",
  "RTGS",
  "BI FAST",
  "Transfer Manual",
  "E-Channel"
]
```

**Tidak perlu ubah code!**
Program akan otomatis menampilkan 6 metode.

---

### Modifikasi 2: Mengubah Bahasa Default

**Edit `bank_transfer_config.json`:**

```json
{
  "lang": "id"    ← Ganti dari "en"
}
```

**Hasil:** Program akan menampilkan semua text dalam Inggris → Indonesia

---

### Modifikasi 3: Mengubah Threshold dan Biaya

**Edit `bank_transfer_config.json`:**

```json
"transfer": {
  "threshold": 50000000,    ← Naik dari 25 juta
  "low_fee": 10000,         ← Naik dari 6.500
  "high_fee": 25000         ← Naik dari 15.000
}
```

Setelah build:
- Transfer ≤ 50 juta → biaya 10.000
- Transfer > 50 juta → biaya 25.000

---

### Modifikasi 4: Menambah Bahasa Ketiga

**Edit `BankTransferConfig.cs` - tambah property:**

```csharp
public string ConfirmationFr { get; private set; }
```

**Edit constructor:**

```csharp
ConfirmationFr = "oui";
```

**Edit `LoadConfigurationFromJson()`:**

```csharp
if (root.TryGetProperty("confirmation", out JsonElement confirmationElement))
{
    // ... existing code ...

    if (confirmationElement.TryGetProperty("fr", out JsonElement confirmFrElement))
    {
        string confirmFrValue = confirmFrElement.GetString();
        if (!string.IsNullOrEmpty(confirmFrValue))
        {
            ConfirmationFr = confirmFrValue;
        }
    }
}
```

**Edit `Program.cs` - add case untuk "fr":**

```csharp
string confirmationText = config.Lang == "en"
    ? config.ConfirmationEn
    : config.Lang == "id"
    ? config.ConfirmationId
    : config.ConfirmationFr;  ← Tambah
```

**Edit `bank_transfer_config.json`:**

```json
"confirmation": {
  "en": "yes",
  "id": "ya",
  "fr": "oui"    ← Tambah
}
```

---

## 🐛 TROUBLESHOOTING

### Error 1: File `bank_transfer_config.json` Not Found

**Gejala:**
```
Program berjalan, tapi menggunakan default value
```

**Penyebab:**
- File JSON tidak di-copy ke folder output
- File JSON ada tapi di folder yang salah

**Solusi:**

1. Cek file ada di root project:
   ```
   C:\Users\YONDEV\source\repos\modul8-kpl-jurnal-mandiri\
   bank_transfer_config.json  ← harus ada di sini
   ```

2. Pastikan `.csproj` di-update:
   ```xml
   <ItemGroup>
     <None Update="bank_transfer_config.json">
       <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
     </None>
   </ItemGroup>
   ```

3. Rebuild project:
   ```powershell
   dotnet clean
   dotnet build
   ```

4. Verifikasi file ter-copy:
   ```
   C:\...\bin\Debug\net10.0\bank_transfer_config.json
   ← file harus ada di sini
   ```

---

### Error 2: JSON Parse Error

**Gejala:**
```
Program berjalan dengan default value (tidak error, tapi tidak baca config)
```

**Penyebab:**
- Format JSON tidak valid
- Ada typo di JSON structure

**Solusi:**

1. Validate JSON di https://jsonlint.com
2. Copy-paste isi `bank_transfer_config.json` ke validator
3. Perbaiki format yang error

**Contoh error JSON:**
```json
❌ SALAH - Missing comma
{
  "lang": "en"
  "transfer": { }
}

✅ BENAR
{
  "lang": "en",
  "transfer": { }
}
```

---

### Error 3: Compile Error - Undefined Symbol

**Gejala:**
```
Compilation error: type or namespace name 'BankTransferConfig' could not be found
```

**Penyebab:**
- File `BankTransferConfig.cs` tidak ada
- File ada tapi tidak dalam same project

**Solusi:**

1. Pastikan `BankTransferConfig.cs` ada di project folder:
   ```
   modul8-kpl-jurnal-mandiri/
   ├── Program.cs
   ├── BankTransferConfig.cs  ← harus ada
   └── bank_transfer_config.json
   ```

2. Right-click project → "Add" → "Existing Item"
3. Pilih `BankTransferConfig.cs`

---

### Error 4: Format Exception - TryParse Failed

**Gejala:**
```
User input angka besar (misal 999999999999999999999)
Program crash dengan overflow exception
```

**Penyebab:**
- Angka melebihi range `long` (max ±9 triliun)

**Solusi:**
- Program sudah handle dengan try-catch
- Jika tidak, tambahkan validasi range di Program.cs

---

## 📚 KONSEP PEMBELAJARAN

### Konsep 1: Configuration Management

**Definisi:**
Teknik mengelola setting aplikasi dari file eksternal, bukan hardcoded.

**Keuntungan:**
- ✅ Fleksibilitas: perubahan tanpa recompile
- ✅ Security: sensitif data bisa di-manage
- ✅ Environment-specific: dev/staging/production config berbeda
- ✅ Team-friendly: non-developer bisa ubah config

**Implementasi di program:**
- Baca dari `bank_transfer_config.json` di constructor
- Fallback ke default jika file tidak ada

---

### Konsep 2: Graceful Degradation

**Definisi:**
Aplikasi tetap berfungsi meskipun ada masalah, dengan feature yang terbatas.

**Contoh:**
- File JSON tidak ada → gunakan default value
- Internet tidak ada → gunakan cached data
- Database down → tampil pesan error, tapi app tetap jalan

**Implementasi di program:**
```csharp
try
{
    // Coba baca file JSON
}
catch (Exception)
{
    // Jika error, gunakan default (tidak crash)
}
```

---

### Konsep 3: Input Validation

**Definisi:**
Proses memastikan input user sesuai dengan format dan range yang diharapkan.

**Tingkat Validasi:**
1. Format check: apakah input berformat angka?
2. Range check: apakah angka dalam range valid?
3. Business logic check: apakah nilai masuk akal?

**Implementasi di program:**
- TryParse() untuk format check
- `if (value >= 1 && value <= max)` untuk range check
- Transfer amount bisa negatif? Terserah business logic

---

### Konsep 4: Internationalization (i18n)

**Definisi:**
Proses membuat aplikasi support multiple languages.

**Tingkat i18n:**
- Level 1: Hardcoded string bahasa 1 (kurang bagus)
- Level 2: Multiple if-else untuk language (yang dipakai program)
- Level 3: External resource file untuk setiap language (professional)

**Implementasi di program:**
```csharp
// Config store language setting
string prompt = config.Lang == "en"
    ? "English text"
    : "Indonesia text";
```

---

### Konsep 5: Encapsulation

**Definisi:**
Prinsip OOP menyembunyikan detail internal class, expose hanya public interface.

**Analogi:**
```
Mobil (Car object)
├─ Internal (private): Mesin, Gearbox, Wiring
│  → User tidak perlu tahu, tidak perlu ubah
└─ External (public): Gas pedal, Rem, Steering
   → User pakai ini untuk kontrol
```

**Implementasi di program:**
```csharp
public class BankTransferConfig
{
    // Public: semua orang bisa akses
    public string Lang { get; private set; }

    // Private: hanya class sendiri yang akses
    private void LoadConfigurationFromJson() { }
}
```

**Keuntungan:**
- ✅ Controlled access: nilai tidak bisa di-modify sembarangan
- ✅ Maintainability: perubahan internal tidak affect external code
- ✅ Flexibility: bisa tambah logic di setter tanpa ubah external code

---

### Konsep 6: Separation of Concerns

**Definisi:**
Prinsip design memisahkan different concerns ke different components.

**Concerns dalam program:**
| Component | Concern |
|-----------|---------|
| `BankTransferConfig.cs` | Configuration management |
| `Program.cs` | Business logic & UI |
| `bank_transfer_config.json` | Data storage |

**Keuntungan:**
- ✅ Reusable: BankTransferConfig bisa digunakan di program lain
- ✅ Testable: setiap component bisa di-test terpisah
- ✅ Maintainable: change di satu component tidak affect component lain

---

### Konsep 7: Exception Handling

**Definisi:**
Teknik menangani error yang mungkin terjadi saat program berjalan.

**Error Types:**
```
Exception
├─ JsonException: JSON format invalid
├─ IOException: Error membaca/write file
├─ ArgumentException: Invalid argument ke method
├─ FormatException: Format string invalid
└─ ... (banyak lagi)
```

**Strategy:**
```csharp
try
{
    // Code yang mungkin error
}
catch (SpecificException)
{
    // Handle specific error
}
catch (Exception)
{
    // Handle generic error (fallback)
}
finally
{
    // Code yang selalu dijalankan (optional)
}
```

**Implementasi di program:**
```csharp
try
{
    string jsonContent = File.ReadAllText(configPath);
}
catch (JsonException)
{
    // JSON invalid
}
catch (IOException)
{
    // File read error
}
catch (Exception)
{
    // Other errors
}
// Hasil: semua error ditangani, tidak ada yang throw ke caller
```

---

## ❓ FAQ (Pertanyaan Umum)

### Q1: Apa bedanya Console App dengan WPF/WinForms?

**A:**
| Aspect | Console | WPF | WinForms |
|--------|---------|-----|---------|
| **Interface** | Text-based terminal | Modern GUI | Classic GUI |
| **Complexity** | Simple | Complex | Moderate |
| **Use Case** | CLI tools, scripts | Desktop apps | Legacy apps |
| **Learning** | Easy | Hard | Moderate |

**Program ini menggunakan Console** karena:
- Fokus pada logic, bukan UI
- Lebih mudah untuk belajar
- Cocok untuk praktikum

---

### Q2: Mengapa harus pakai Configuration File?

**A:**
Bayangkan skenario:

**Scenario A: Hardcoded Value (Bad)**
```csharp
public class BankTransferConfig
{
    public long Threshold = 25000000;  // Hardcoded
}

// Jika mau ganti ke 50 juta:
// → Harus edit kode
// → Recompile
// → Redeploy
// → Waktu terbuang
```

**Scenario B: Configuration File (Good)**
```json
{
  "threshold": 25000000
}

// Jika mau ganti ke 50 juta:
// → Edit file JSON saja
// → Tanpa recompile/redeploy
// → Instant change
```

**Real-world example:**
- Bank ingin ubah threshold dari 25 juta → 50 juta
- Tanpa config file: harus call developer, tunggu build/deploy
- Dengan config file: ops team langsung edit JSON, immediately effective

---

### Q3: Apa bedanya `long` vs `int`?

**A:**
```csharp
int:  -2.147.483.648 hingga 2.147.483.647 (32-bit)
long: -9.223.372.036.854.775.808 hingga 9.223.372.036.854.775.807 (64-bit)

Transfer bank bisa mencapai miliaran:
- Transfer 100 miliar → 100.000.000.000
- Ini besar, butuh long untuk aman
```

---

### Q4: Apa bedanya `TryParse` vs Parse?

**A:**
```csharp
// Parse - THROW exception jika gagal (bad practice untuk user input)
int value = int.Parse("abc");  // ❌ CRASH - FormatException

// TryParse - RETURN false jika gagal (good practice)
if (int.TryParse("abc", out int value))
{
    // Sukses, gunakan value
}
else
{
    // Gagal, handle gracefully
}
```

---

### Q5: Apa alasan pakai `OrdinalIgnoreCase`?

**A:**
```csharp
// Tanpa OrdinalIgnoreCase
"YES".Equals("yes")  // FALSE

// Dengan OrdinalIgnoreCase
"YES".Equals("yes", StringComparison.OrdinalIgnoreCase)  // TRUE

// User experience lebih bagus:
// User bisa input "yes", "YES", "Yes", "yEs" - semua accepted
```

---

### Q6: Bagaimana jika file JSON corrupt?

**A:**
Program sudah handle:
```csharp
try
{
    JsonDocument.Parse(jsonContent)
}
catch (JsonException)
{
    // Gunakan default value
    // Program tetap jalan, tidak crash
}
```

---

### Q7: Bagaimana menambah bahasa baru (misal Prancis)?

**A:**
Lihat [Modifikasi 4: Menambah Bahasa Ketiga](#modifikasi-4-menambah-bahasa-ketiga)

Ringkas: tambah property, logic, dan config entry.

---

### Q8: Apa pentingnya `using` statement?

**A:**
```csharp
// TANPA using - bisa resource leak
JsonDocument doc = JsonDocument.Parse(jsonContent);
// Jika error terjadi, Dispose() tidak called

// DENGAN using - guaranteed cleanup
using (JsonDocument doc = JsonDocument.Parse(jsonContent))
{
    // Gunakan doc
}
// Setelah selesai, Dispose() automatically called

// Best practice untuk resource yang perlu cleanup
```

---

### Q9: Apakah program multi-threaded?

**A:**
Tidak. Program ini single-threaded (berjalan linear).

Jika butuh concurrent operations (multiple transfers simultaneously):
- Butuh async/await
- Butuh thread management
- Tidak dalam scope tugas ini

---

### Q10: Apa bedanya `bin/Debug` vs `bin/Release`?

**A:**
| Aspect | Debug | Release |
|--------|-------|---------|
| **Optimized** | No | Yes |
| **Debugging** | Enabled | Disabled |
| **Speed** | Slower | Faster |
| **Size** | Larger | Smaller |
| **Use Case** | Development | Production |

**Untuk praktikum:** Debug mode sudah cukup.

---

## 📝 KESIMPULAN

Program ini mengimplementasikan konsep **Runtime Configuration** dengan design patterns modern:

✅ **Configuration Management** - setting dari file eksternal  
✅ **Graceful Degradation** - tidak crash meski file tidak ada  
✅ **Separation of Concerns** - clear responsibility setiap class  
✅ **Encapsulation** - property dengan kontrol akses  
✅ **Input Validation** - multi-level validation  
✅ **Internationalization** - support multiple languages  
✅ **Exception Handling** - robust error management  

**Fitur Utama:**
- ✅ Bilingual (English & Indonesia)
- ✅ Dynamic method transfer dari config
- ✅ Flexible pricing berdasarkan threshold
- ✅ User-friendly input validation
- ✅ Case-insensitive confirmation

**Learning Outcomes:**
Setelah menyelesaikan tugas ini, Anda memahami:
1. Cara membaca file JSON menggunakan `System.Text.Json`
2. Implementasi pattern Configuration
3. Best practices exception handling
4. Prinsip OOP (encapsulation, separation of concerns)
5. Teknik input validation dan user experience
6. Implementasi bilingual application

---

**Document Version:** 1.0  
**Last Updated:** 2024  
**Author:** Tim Praktikum Informatika Universitas Telkom  
**Status:** ✅ Complete dan Ready for Submission

---
