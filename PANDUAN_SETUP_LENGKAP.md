# 📖 PANDUAN SETUP DAN CARA MEMBUAT PROGRAM - STEP BY STEP

## 🎯 Tujuan Panduan Ini

Panduan ini dirancang untuk **pemula hingga intermediate** yang ingin memahami cara membuat program Runtime Configuration dengan detail yang sangat jelas.

**Waktu Estimasi:** 30-45 menit  
**Kesulitan:** ⭐⭐ (Menengah-mudah)  
**Prerequisites:** Visual Studio 2022+ dan .NET 10 SDK

---

## 📋 DAFTAR LANGKAH

1. [Persiapan Environment](#persiapan-environment)
2. [Membuat Project Baru](#membuat-project-baru)
3. [Membuat File BankTransferConfig.cs](#membuat-file-banktransferconfig)
4. [Membuat File Program.cs](#membuat-file-program)
5. [Membuat File JSON Konfigurasi](#membuat-file-json-konfigurasi)
6. [Konfigurasi Project untuk Copy File JSON](#konfigurasi-project-untuk-copy-file-json)
7. [Build dan Test Program](#build-dan-test-program)
8. [Troubleshooting](#troubleshooting-umum)

---

## 🔧 PERSIAPAN ENVIRONMENT

### Langkah 1.1: Verifikasi Visual Studio

**Untuk memastikan Visual Studio dan .NET SDK terinstall dengan benar:**

1. **Buka Visual Studio**
   - Click Windows Start
   - Search: "Visual Studio 2022"
   - Click untuk buka

2. **Cek Versi dan .NET SDK**
   - Menu: `Help` → `About Visual Studio`
   - Cari versi (harus 2022 ke atas)

3. **Verifikasi .NET 10 SDK**
   - Tools → Command Line → Developer PowerShell
   - Ketik: `dotnet --version`
   - Expected output: `10.0.x` atau lebih

**Jika .NET 10 belum terinstall:**

1. Buka installer Visual Studio
   - Click Start → Search "Visual Studio Installer"
2. Click tombol "Modify" pada Visual Studio 2022
3. Pilih workload ".NET desktop development"
4. Di tab "Individual Components", cari dan pilih ".NET 10.0 Runtime"
5. Click "Modify" dan tunggu instalasi selesai

---

### Langkah 1.2: Siapkan Folder Project

**Membuat folder untuk project:**

```
C:\Users\YONDEV\source\repos\
```

Pastikan folder ini ada. Jika belum:

1. Buka File Explorer
2. Navigate ke `C:\Users\YONDEV\source\`
3. Klik kanan → "New" → "Folder"
4. Beri nama: `repos`

---

## 🚀 MEMBUAT PROJECT BARU

### Langkah 2.1: Create New Project via Visual Studio

**Langkah demi langkah:**

1. **Buka Visual Studio**
   - Start → Search "Visual Studio 2022"
   - Click aplikasinya

2. **Create New Project**
   - Click "Create a new project" button
   - Atau: File → New → Project

3. **Pilih Template**

   **Dialog akan menampilkan:**
   ```
   [Search box: Type project template]

   Recent project templates:
   - Console App (C#)
   - ASP.NET Core Web App
   - Class Library
   - Unit Test Project
   - ... etc
   ```

   - Cari: "Console App"
   - Pilih: "Console App (.NET)" (pilihan pertama)
   - Click "Next"

4. **Configure Your New Project**

   **Dialog menampilkan:**
   ```
   Project name:          [____________]
   Location:              [Browse button]
   Solution name:         [____________]
   Framework:             [Dropdown]
   ```

   - **Project name:** Input `modul8-kpl-jurnal-mandiri`
   - **Location:** Click Browse → pilih `C:\Users\YONDEV\source\repos\`
   - **Solution name:** Otomatis sama dengan project name
   - **Framework:** Click dropdown → pilih `.NET 10.0`

   Click "Create"

5. **Wait for Project Creation**
   - VS akan membuat project dan open solution
   - Wait sampai loading selesai (±10 detik)

**Hasil:**
```
Solution Explorer akan menampilkan:
modul8-kpl-jurnal-mandiri (solution)
├── modul8-kpl-jurnal-mandiri (project)
│   ├── Program.cs
│   ├── obj/
│   └── modul8-kpl-jurnal-mandiri.csproj
```

---

### Langkah 2.2: Verifikasi Project Properties

**Pastikan project dikonfigurasi dengan benar:**

1. Right-click project name → "Properties"

   **Window akan menampilkan:**
   ```
   Application
   - Target framework: net10.0 ✅ (harus ini)
   - Output type: Console Application ✅
   - Startup object: Program
   ```

2. Jika beda, ubah sesuai. Click OK.

---

## 📄 MEMBUAT FILE BANKTRANSFERCONFIG

### Langkah 3.1: Add New Class File

**Membuat file C# class baru:**

1. **Di Solution Explorer**
   - Right-click project → "Add" → "New Item..."

2. **Dialog akan menampilkan:**
   ```
   Add New Item

   [Search: Visual C# Items]

   Visual C# Items:
   - Class
   - Interface
   - Enum
   - Record
   - ...
   ```

   - Click "Class"
   - Beri nama: `BankTransferConfig.cs`
   - Click "Add"

3. **File akan terbuka dengan template default:**
   ```csharp
   namespace modul8_kpl_jurnal_mandiri
   {
       internal class BankTransferConfig
       {
       }
   }
   ```

### Langkah 3.2: Replace File Content

**Delete semua content dan paste dari dokumentasi:**

1. **Select All:**
   - Tekan `Ctrl+A` (select semua)
   - atau Triple-click dan drag

2. **Delete:**
   - Tekan `Delete` atau `Backspace`

3. **Paste Code:**

   Copy-paste kode berikut (dari bagian `BankTransferConfig.cs` di DOKUMENTASI.md):

   ```csharp
   using System.Text.Json;

   /// <summary>
   /// Class BankTransferConfig bertugas untuk membaca dan mengelola konfigurasi sistem transfer bank
   /// dari file JSON eksternal (bank_transfer_config.json). Class ini mengimplementasikan pola
   /// Runtime Configuration, di mana seluruh pengaturan aplikasi ditarik dari file konfigurasi
   /// saat program berjalan, bukan hardcoded di dalam kode.
   /// 
   /// Jika file konfigurasi tidak ditemukan atau tidak dapat dibaca, class ini secara otomatis
   /// menggunakan nilai default yang telah ditentukan, sehingga program tetap dapat berjalan
   /// tanpa error.
   /// </summary>
   public class BankTransferConfig
   {
       // ... [paste full code dari dokumentasi]
   }
   ```

   - Buka DOKUMENTASI.md
   - Scroll ke bagian "Part 1: Class BankTransferConfig.cs"
   - Select semua kode dari `using System.Text.Json;` sampai akhir `}`
   - Tekan Ctrl+C (copy)
   - Kembali ke VS, di file BankTransferConfig.cs
   - Tekan Ctrl+A (select all)
   - Tekan Ctrl+V (paste)

4. **Save File:**
   - Tekan `Ctrl+S`

---

### Langkah 3.3: Verifikasi Syntax

**Cek apakah file sudah benar:**

1. **Lihat di bottom status bar:**
   ```
   [Baris] [Kolom] | C# | [File size]
   ```

2. **Tidak ada error squiggly:**
   - Jika ada merah/kuning underline → ada syntax error
   - Hover over → lihat error message
   - Perbaiki

3. **Build test:**
   - Tekan `Ctrl+Shift+B` (Build Solution)
   - Lihat Output window:
     ```
     ========== Build: 0 succeeded, 0 failed ==========
     ```
     (Atau bisa check di Solution Explorer → project name indicator)

---

## 📄 MEMBUAT FILE PROGRAM

### Langkah 4.1: Edit Existing Program.cs

**File Program.cs sudah ada, tinggal di-replace:**

1. **Di Solution Explorer**
   - Double-click "Program.cs"

2. **File akan terbuka dengan default content:**
   ```csharp
   // See https://aka.ms/new-console-template for more information
   Console.WriteLine("Hello, World!");
   ```

3. **Select semua dan hapus:**
   - Tekan `Ctrl+A`
   - Tekan `Delete`

### Langkah 4.2: Paste Program.cs Code

**Copy-paste kode logika utama:**

1. **Dari DOKUMENTASI.md:**
   - Scroll ke "Part 2: Program.cs"
   - Select semua kode dari `using System;` sampai akhir
   - Tekan Ctrl+C (copy)

2. **Di VS:**
   - Kembali ke Program.cs window
   - Tekan Ctrl+V (paste)

3. **Save:**
   - Tekan Ctrl+S

---

### Langkah 4.3: Verifikasi Program.cs

**Pastikan kode program sudah correct:**

1. **Check file length:**
   - Program.cs seharusnya ±110 baris (bukan 2 baris)

2. **Build test:**
   - Tekan `Ctrl+Shift+B`
   - Expected: "Build: 0 succeeded, 0 failed"

3. **Jika ada error:**
   - Lihat Error List (View → Error List)
   - Perbaiki sesuai error message

---

## 📄 MEMBUAT FILE JSON KONFIGURASI

### Langkah 5.1: Add New JSON File

**Membuat file konfigurasi:**

1. **Di Solution Explorer**
   - Right-click project → "Add" → "New Item..."

2. **Dialog:**
   ```
   Add New Item - Installed

   [Search]

   - Class
   - Text File
   - JSON File
   - ... etc
   ```

   - Click "JSON File"
   - Beri nama: `bank_transfer_config.json`
   - Click "Add"

3. **File akan terbuka kosong**

### Langkah 5.2: Add JSON Content

**Paste JSON configuration:**

1. **Dari DOKUMENTASI.md:**
   - Scroll ke "Part 3: bank_transfer_config.json"
   - Copy seluruh JSON content:
   ```json
   {
     "lang": "en",
     "transfer": {
       "threshold": 25000000,
       "low_fee": 6500,
       "high_fee": 15000
     },
     "methods": ["RTO (real-time)", "SKN", "RTGS", "BI FAST"],
     "confirmation": {
       "en": "yes",
       "id": "ya"
     }
   }
   ```

2. **Di VS - bank_transfer_config.json:**
   - Paste ke file
   - File akan terformat otomatis (pretty-printed)

3. **Save:**
   - Tekan Ctrl+S

4. **Validate JSON:**
   - Jika ada error syntax → VS akan tampil error
   - Hover over error untuk melihat detail

---

## ⚙️ KONFIGURASI PROJECT UNTUK COPY FILE JSON

### Langkah 6.1: Edit Project File

**Mengatur agar file JSON di-copy ke output folder:**

1. **Di Solution Explorer**
   - Right-click project → "Edit Project File"
   - File `.csproj` akan terbuka dalam editor XML

2. **Find the closing tag `</Project>`**
   - Scroll ke bawah
   - Cari baris terakhir: `</Project>`

3. **Add configuration sebelum `</Project>`:**

   ```xml
   <ItemGroup>
     <None Update="bank_transfer_config.json">
       <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
     </None>
   </ItemGroup>
   ```

   **Visual representation:**
   ```xml
   ...
   </PropertyGroup>

   <!-- ADD THIS SECTION -->
   <ItemGroup>
     <None Update="bank_transfer_config.json">
       <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
     </None>
   </ItemGroup>

   </Project>
   ```

4. **Save:**
   - Tekan Ctrl+S

5. **Reload project (if needed):**
   - Jika VS menampilkan prompt → click "Reload"

### Langkah 6.2: Verifikasi Configuration

**Pastikan konfigurasi bekerja:**

1. **Di Solution Explorer**
   - Click pada file `bank_transfer_config.json`

2. **Di Properties panel (di bawah):**
   - Cari: "Copy to Output Directory"
   - Value harus: `Copy if newer`
   - Jika tidak, click dropdown dan ubah

3. **Properties panel content:**
   ```
   Properties
   File Path: C:\Users\...\bank_transfer_config.json
   Full Path: C:\Users\...\modul8-kpl-jurnal-mandiri\bank_transfer_config.json
   Copy to Output Directory: Copy if newer ✅
   ```

---

## 🏗️ BUILD DAN TEST PROGRAM

### Langkah 7.1: Build Project

**Mengkompilasi kode menjadi executable:**

1. **Build Solution:**
   - Tekan `Ctrl+Shift+B`
   - atau Menu: Build → Build Solution

2. **Wait untuk build process:**
   - Di bottom akan tampil: "Build started..."
   - Processing...

3. **Check Output Window:**
   ```
   Build started...
   ...
   Build succeeded. 0 Warning(s)
   ========== Build: 1 succeeded, 0 failed, 0 up-to-date ==========
   ```

   **Jika ada error:**
   - Lihat Error List (View → Error List)
   - Double-click error untuk jump ke line
   - Perbaiki error (biasanya syntax error)
   - Rebuild

### Langkah 7.2: Verifikasi Output Directory

**Pastikan file JSON ter-copy dengan benar:**

1. **Buka File Explorer**
   - Navigate ke: `C:\Users\YONDEV\source\repos\modul8-kpl-jurnal-mandiri\bin\Debug\net10.0\`

2. **Check file ada:**
   ```
   net10.0/
   ├── bank_transfer_config.json  ← Harus ada!
   ├── modul8-kpl-jurnal-mandiri.deps.json
   ├── modul8-kpl-jurnal-mandiri.dll
   ├── modul8-kpl-jurnal-mandiri.exe  ← Executable
   ├── modul8-kpl-jurnal-mandiri.pdb
   ├── modul8-kpl-jurnal-mandiri.runtimeconfig.json
   └── ... (file lain)
   ```

   **Jika `bank_transfer_config.json` tidak ada:**
   - Buka bank_transfer_config.json di VS
   - Di Properties panel → "Copy to Output Directory" → pastikan "Copy if newer"
   - Clean solution (Build → Clean Solution)
   - Rebuild (Ctrl+Shift+B)

---

### Langkah 7.3: Run Program - Debug Mode

**Menjalankan program dengan debugging:**

1. **Tekan F5**
   - atau Debug → Start Debugging
   - Program akan berjalan dan break points akan aktif

2. **Program akan menampilkan di console:**
   ```
   Please insert the amount of money to transfer:
   ```

3. **User input test:**
   - Type: `20000000`
   - Press Enter

4. **Expected output:**
   ```
   Transfer fee = 6,500
   Total amount = 20,006,500
   Select transfer method:
   1. RTO (real-time)
   2. SKN
   3. RTGS
   4. BI FAST
   ```

5. **Continue testing:**
   - Input: `1` (pilih metode)
   - Input: `yes` (konfirmasi)

6. **Final output:**
   ```
   The transfer is completed
   ```

7. **Program selesai**
   - Console akan tutup secara otomatis

---

### Langkah 7.4: Run Program - Release Mode

**Menjalankan tanpa debugging (lebih cepat):**

1. **Tekan Ctrl+F5**
   - atau Debug → Start Without Debugging
   - Program akan berjalan normal

2. **Sama seperti debug mode, tapi:**
   - Tidak ada breakpoints
   - Lebih cepat
   - Console akan tetap terbuka di akhir (untuk lihat output)

---

### Langkah 7.5: Run Program - Command Line

**Menjalankan via terminal:**

1. **Buka PowerShell:**
   - Tools → Command Line → Developer PowerShell
   - atau Tekan: Ctrl+` (backtick)

2. **Navigate ke project folder:**
   ```powershell
   cd C:\Users\YONDEV\source\repos\modul8-kpl-jurnal-mandiri
   ```

3. **Run program:**
   ```powershell
   dotnet run
   ```

   **Output:**
   ```
   Please insert the amount of money to transfer:
   > [cursor menunggu input]
   ```

---

### Langkah 7.6: Run Program - Direct Executable

**Menjalankan exe langsung (tanpa VS):**

1. **Buka File Explorer**
   - Navigate ke: `bin/Debug/net10.0/`

2. **Double-click:**
   ```
   modul8-kpl-jurnal-mandiri.exe
   ```

3. **Console window akan terbuka**
   - Program berjalan normal

---

## 🧪 TEST SCENARIOS

### Test Scenario 1: Normal Flow (English)

**Input:**
```
20000000
1
yes
```

**Expected Output:**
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

**Validation:**
- ✅ Transfer amount diterima
- ✅ Biaya 6.500 (transfer < threshold)
- ✅ Total 20.006.500
- ✅ Metode dipilih
- ✅ Konfirmasi accepted
- ✅ Proses completed message

---

### Test Scenario 2: Indonesian Language

**Modifikasi bank_transfer_config.json:**
```json
{
  "lang": "id",
  ...
}
```

**Save dan Rebuild (Ctrl+Shift+B)**

**Input:**
```
35000000
2
ya
```

**Expected Output:**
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
> 2
Ketik "ya" untuk mengkonfirmasi transaksi:
> ya
Proses transfer berhasil
```

---

### Test Scenario 3: Input Validation

**Input (dengan error):**
```
abc        ← Invalid
50000000   ← Valid sekarang
xyz        ← Invalid method
3          ← Valid metode
no         ← Invalid confirmation
```

**Expected Output:**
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
> xyz
Invalid input. Please enter a number.
> 3
Please type "yes" to confirm the transaction:
> no
Transfer is cancelled
```

---

## 🐛 TROUBLESHOOTING UMUM

### Issue 1: File JSON Tidak Ter-Copy

**Gejala:**
- Program run dengan default value
- File JSON tidak ada di `bin/Debug/net10.0/`

**Diagnosis:**

```powershell
# Check file ada di source
Test-Path "C:\Users\YONDEV\source\repos\modul8-kpl-jurnal-mandiri\bank_transfer_config.json"
# Output: True (ada) atau False (tidak ada)
```

**Solusi:**

1. **Pastikan file JSON ada:**
   - Di VS Solution Explorer
   - File `bank_transfer_config.json` should exist

2. **Cek .csproj configuration:**
   - Right-click project → Edit Project File
   - Cari: `<ItemGroup>` dengan `bank_transfer_config.json`
   - Pastikan ada: `<CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>`

3. **Clean dan rebuild:**
   ```
   Build → Clean Solution
   Build → Build Solution
   ```

4. **Verify di output folder:**
   - File explorer: `bin/Debug/net10.0/`
   - File JSON harus ada di sini

---

### Issue 2: Compile Error

**Gejala:**
```
Error CS0103: The name 'BankTransferConfig' does not exist in the current context
```

**Diagnosis:**
- BankTransferConfig.cs tidak ada
- atau File tidak dalam same project

**Solusi:**

1. **Verify BankTransferConfig.cs ada:**
   - Di Solution Explorer → expand project
   - File `BankTransferConfig.cs` should be listed

2. **Jika tidak ada:**
   - Ikuti Langkah 3 (Membuat File BankTransferConfig)

3. **Clean dan rebuild:**
   ```
   Ctrl+Shift+B
   ```

---

### Issue 3: JSON Parse Error

**Gejala:**
- Program run dengan default value
- JSON tidak di-parse

**Diagnosis:**

Validate JSON di https://jsonlint.com

**Solusi:**

1. **Copy isi bank_transfer_config.json**
2. **Paste ke https://jsonlint.com**
3. **Cari error** (biasanya missing comma, quote, etc)

**Common JSON errors:**
```json
❌ Missing comma
{
  "lang": "en"
  "transfer": {}
}

✅ Correct
{
  "lang": "en",
  "transfer": {}
}

❌ Single quote (JSON only support double)
{
  'lang': 'en'
}

✅ Correct
{
  "lang": "en"
}
```

---

### Issue 4: Program Hangs / Tidak Respond

**Gejala:**
- Program run tapi tidak tampil output
- Cursor blinking tapi tidak bisa input

**Diagnosis:**

1. **Cek debug console:**
   - Mungkin program sedang block di exception handler

2. **Check file JSON di output folder:**
   - Jika ada permission issue, bisa hang

**Solusi:**

1. **Press Ctrl+C di console** → stop program

2. **Rebuild:**
   ```
   Ctrl+Shift+B
   ```

3. **Run again:**
   ```
   F5
   ```

---

### Issue 5: .NET 10 SDK Tidak Ditemukan

**Gejala:**
```
Error: A compatible .NET SDK was not found
```

**Solusi:**

1. **Check installed SDK:**
   ```powershell
   dotnet --list-sdks
   ```

2. **Install .NET 10 SDK:**
   - Buka Visual Studio Installer
   - Click "Modify" pada VS 2022
   - Tab "Individual Components"
   - Search: ".NET 10.0"
   - Click checkbox
   - Click "Modify"
   - Wait instalasi selesai

3. **Verify:**
   ```powershell
   dotnet --version
   # Should output: 10.0.x
   ```

---

## ✅ CHECKLIST FINAL

Sebelum submit, pastikan:

- [ ] **Project Structure**
  - [ ] `BankTransferConfig.cs` ada
  - [ ] `Program.cs` ada
  - [ ] `bank_transfer_config.json` ada
  - [ ] `.gitignore` ada
  - [ ] `modul8-kpl-jurnal-mandiri.csproj` updated

- [ ] **Code Quality**
  - [ ] Build successful (Ctrl+Shift+B)
  - [ ] Tidak ada compiler error
  - [ ] Tidak ada warning
  - [ ] Indentation rapi (Tab atau Space, consistent)

- [ ] **Functionality**
  - [ ] Program accept input jumlah transfer
  - [ ] Biaya di-hitung berdasarkan threshold
  - [ ] Metode transfer bisa dipilih
  - [ ] Konfirmasi case-insensitive
  - [ ] Output sesuai bahasa config

- [ ] **Configuration**
  - [ ] File JSON ter-copy ke output folder
  - [ ] `.csproj` di-update dengan copy directive
  - [ ] Default value digunakan jika JSON tidak ada

- [ ] **Error Handling**
  - [ ] Invalid number input → loop ulang
  - [ ] Invalid method choice → loop ulang
  - [ ] JSON error → use default (tidak crash)

- [ ] **Documentation**
  - [ ] `DOKUMENTASI.md` lengkap
  - [ ] `PANDUAN_SETUP_LENGKAP.md` ini (setup guide)
  - [ ] Code memiliki XML comments

- [ ] **Testing**
  - [ ] Test English scenario ✅
  - [ ] Test Indonesian scenario ✅
  - [ ] Test input validation ✅
  - [ ] Test case-insensitive confirmation ✅

---

## 🎓 LEARNING SUMMARY

Setelah mengikuti panduan ini, Anda sudah belajar:

1. ✅ Membuat project C# Console Application
2. ✅ Membaca file JSON menggunakan `System.Text.Json`
3. ✅ Implementasi Runtime Configuration pattern
4. ✅ Exception handling best practices
5. ✅ Input validation techniques
6. ✅ Bilingual application support
7. ✅ Project configuration untuk copy assets
8. ✅ Build dan debugging process

**Congratulations! 🎉 Anda sudah menyelesaikan tugas Modul 8!**

---

## 📞 QUICK REFERENCE COMMANDS

**Build project:**
```powershell
Ctrl+Shift+B
dotnet build
```

**Run program:**
```powershell
F5
Ctrl+F5
dotnet run
```

**Clean project:**
```powershell
Build → Clean Solution
dotnet clean
```

**Open Developer PowerShell:**
```
Tools → Command Line → Developer PowerShell
Ctrl+`
```

**Check .NET version:**
```powershell
dotnet --version
dotnet --list-sdks
```

---

**Status:** ✅ Complete  
**Version:** 1.0  
**Last Updated:** 2024

---
