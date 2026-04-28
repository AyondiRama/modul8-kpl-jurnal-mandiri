# 🎯 QUICK REFERENCE CARD

**Cheat sheet untuk akses cepat informasi penting**

---

## 📍 NAVIGASI CEPAT

| Kebutuhan | File | Bagian |
|-----------|------|--------|
| **Overview** | README.md | Semua |
| **Setup Program** | PANDUAN_SETUP_LENGKAP.md | Langkah 1-7 |
| **Pahami Kode** | DOKUMENTASI.md | Part 1-2 |
| **Konsep Teori** | PENJELASAN_KONSEP_AKADEMIS.md | Semua |
| **Test Program** | HASIL_OUTPUT_DAN_TESTING.md | Test Cases |
| **Troubleshoot** | PANDUAN_SETUP_LENGKAP.md | Troubleshooting |
| **Cari Topic** | INDEX.md | Search & Find |

---

## 🔨 COMMAND REFERENCE

### Build & Run

```powershell
# Build project
Ctrl+Shift+B
dotnet build

# Run debug mode
F5

# Run release mode
Ctrl+F5

# Clean project
Build → Clean Solution
dotnet clean

# Check .NET version
dotnet --version
```

### File Navigation

```powershell
# Project folder
cd C:\Users\YONDEV\source\repos\modul8-kpl-jurnal-mandiri\

# Output folder
cd bin/Debug/net10.0/

# Open in VS Code
code .

# List files
dir /B
```

---

## 💻 CODE SNIPPETS

### Membuat Instance Config

```csharp
BankTransferConfig config = new BankTransferConfig();
```

### Akses Property Config

```csharp
string lang = config.Lang;                    // "en" atau "id"
long threshold = config.Threshold;            // 25000000
List<string> methods = config.Methods;        // ["RTO", "SKN", ...]
```

### Input Validation Pattern

```csharp
// Numeric input
if (long.TryParse(input, out long value))
{
    // Valid
}

// Range check
if (value >= 1 && value <= max)
{
    // Valid range
}

// String comparison (case-insensitive)
if (input.Equals(expected, StringComparison.OrdinalIgnoreCase))
{
    // Match
}
```

### Ternary Operator Pattern

```csharp
string text = config.Lang == "en"
    ? "English text"
    : "Indonesian text";
```

---

## 📊 KONFIGURASI JSON

### File Location
```
project_root/
└─ bank_transfer_config.json
```

### Structure
```json
{
  "lang": "en",                          // "en" atau "id"
  "transfer": {
    "threshold": 25000000,               // Batas transfer
    "low_fee": 6500,                     // Biaya kecil
    "high_fee": 15000                    // Biaya besar
  },
  "methods": ["RTO", "SKN", "RTGS", ...], // List metode
  "confirmation": {
    "en": "yes",                         // Teks English
    "id": "ya"                           // Teks Indonesia
  }
}
```

### Setup di .csproj
```xml
<ItemGroup>
  <None Update="bank_transfer_config.json">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
</ItemGroup>
```

---

## 🧪 TEST CASES QUICK SUMMARY

### Test 1: English, Transfer < Threshold
```
Input:  20000000, 1, yes
Output: The transfer is completed ✅
```

### Test 2: Indonesian, Transfer > Threshold
```
Input:  35000000, 2, ya
Output: Proses transfer berhasil ✅
```

### Test 3: Input Validation
```
Input:  abc, 50000000, 0, 3, no
Output: Errors handled ✅
```

### Test 4: Case Insensitive
```
Input:  10000000, 1, YES
Output: The transfer is completed ✅
```

---

## 📋 PROPERTY REFERENCE

### BankTransferConfig Properties

| Property | Type | Default | Akses |
|----------|------|---------|-------|
| `Lang` | string | "en" | public get |
| `Threshold` | long | 25000000 | public get |
| `LowFee` | long | 6500 | public get |
| `HighFee` | long | 15000 | public get |
| `Methods` | List<string> | ["RTO", "SKN", "RTGS", "BI FAST"] | public get |
| `ConfirmationEn` | string | "yes" | public get |
| `ConfirmationId` | string | "ya" | public get |

---

## 🔍 TROUBLESHOOTING QUICK FIX

| Problem | Solution |
|---------|----------|
| File JSON not found | Check: `bin/Debug/net10.0/bank_transfer_config.json` exists |
| Compile error | Build → Clean Solution, then Rebuild |
| JSON parse error | Validate JSON di https://jsonlint.com |
| Program hangs | Press Ctrl+C, rebuild, try again |
| .NET not found | `dotnet --version`, install if needed |

---

## 📝 ABBREVIATIONS USED

| Singkatan | Arti |
|-----------|------|
| **JSON** | JavaScript Object Notation |
| **DOM** | Document Object Model |
| **i18n** | Internationalization |
| **KB** | Kilobyte |
| **ms** | millisecond |
| **N0** | Number format (no decimals) |
| **OOP** | Object-Oriented Programming |
| **SoC** | Separation of Concerns |
| **DI** | Dependency Injection |
| **XML** | eXtensible Markup Language |

---

## 🎓 KEY CONCEPTS SUMMARY

### Runtime Configuration
Membaca setting dari file eksternal saat program jalan (bukan hardcoded).

### Graceful Degradation
Program tetap jalan dengan default value jika file tidak ada.

### Input Validation
Multi-level: format check → range check → logic check.

### Case-Insensitive
`StringComparison.OrdinalIgnoreCase` untuk perbandingan string flexible.

### Encapsulation
Public getter + private setter untuk kontrol akses.

### Exception Handling
Try-catch untuk handle error tanpa crash.

---

## 📊 NUMBERS & VALUES

### Transfer Amount Classification
```
amount <= 25,000,000 → Low Fee (6,500)
amount >  25,000,000 → High Fee (15,000)
```

### Method Selection
```
Valid: 1, 2, 3, 4 (methods)
Invalid: 0, 5, -1, dll
```

### Confirmation Match
```
English: "yes" (case-insensitive)
Indonesian: "ya" (case-insensitive)
```

---

## 🔗 FILE REFERENCES

```
Program.cs
├─ Uses: BankTransferConfig
├─ Reads: bank_transfer_config.json (via BankTransferConfig)
└─ Input validation loops

BankTransferConfig.cs
├─ Reads: bank_transfer_config.json
├─ Default values fallback
└─ Uses: System.Text.Json

bank_transfer_config.json
├─ Contains: lang, threshold, fees, methods, confirmations
├─ Located: Project root (copied to bin/Debug/net10.0/)
└─ Format: Valid JSON
```

---

## ✨ BEST PRACTICES CHECKLIST

- [ ] Use `TryParse` instead of `Parse`
- [ ] Use `??` for null coalescing
- [ ] Use `using` for resource management
- [ ] Use `StringComparison.OrdinalIgnoreCase` for flexibility
- [ ] Catch specific exceptions first
- [ ] Provide default values for robustness
- [ ] Validate input at multiple levels
- [ ] Use meaningful variable names
- [ ] Add XML documentation comments
- [ ] Separate concerns (config vs logic)

---

## 🎯 SUBMISSION CHECKLIST (FINAL)

- [ ] Build successful
- [ ] No compiler errors/warnings
- [ ] Test scenarios pass
- [ ] File JSON ter-copy
- [ ] Code has comments
- [ ] Documentation complete
- [ ] .gitignore present
- [ ] Ready to submit!

---

## 🚀 QUICK START (3 STEPS)

```
1. Read: PANDUAN_SETUP_LENGKAP.md (45 min)

2. Run: F5 (test program)

3. Test: Input: 20000000, 1, yes

4. Check: Output should show "The transfer is completed"
```

---

## 💡 QUICK TIPS

1. **Ctrl+Shift+B** → Build often
2. **F5** → Test frequently
3. **Validate JSON** → Use https://jsonlint.com
4. **Read docs in order** → Follow suggested path
5. **Test edge cases** → Use HASIL_OUTPUT_DAN_TESTING.md

---

## 📞 WHEN STUCK

1. **Setup issue?** 
   → PANDUAN_SETUP_LENGKAP.md Troubleshooting

2. **Code issue?** 
   → DOKUMENTASI.md technical detail

3. **Output issue?** 
   → HASIL_OUTPUT_DAN_TESTING.md

4. **Concept issue?** 
   → PENJELASAN_KONSEP_AKADEMIS.md

5. **General help?** 
   → README.md FAQ section

---

## 🎉 YOU'RE READY!

Dengan quick reference ini, Anda punya akses cepat ke informasi penting.

**Next step:** Mulai dengan PANDUAN_SETUP_LENGKAP.md!

---

**Version:** 1.0  
**Status:** ✅ Ready  
**Last Updated:** 2024

---
