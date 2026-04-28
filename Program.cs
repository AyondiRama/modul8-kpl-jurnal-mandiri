using System;

// Inisialisasi class BankTransferConfig di awal program
// Instance config ini akan digunakan untuk mengakses semua pengaturan aplikasi
BankTransferConfig config = new BankTransferConfig();

// ====== LANGKAH 2: Input Jumlah Transfer ======
// Tampilkan prompt sesuai bahasa yang dikonfigurasi
string promptTransferAmount = config.Lang == "en"
    ? "Please insert the amount of money to transfer:"
    : "Masukkan jumlah uang yang akan di-transfer:";

Console.WriteLine(promptTransferAmount);

// Baca input dari user dan validasi hingga mendapat input yang valid
long transferAmount = 0;
bool validInput = false;

while (!validInput)
{
    // Tampilkan prompt input
    Console.Write("> ");
    string userInput = Console.ReadLine() ?? "";

    // Coba parse input sebagai long (angka)
    if (long.TryParse(userInput, out long parsedAmount))
    {
        transferAmount = parsedAmount;
        validInput = true;
    }
    else
    {
        // Input bukan angka, tampilkan pesan error sesuai bahasa
        string errorMessage = config.Lang == "en"
            ? "Invalid input. Please enter a valid number."
            : "Input tidak valid. Silakan masukkan angka yang benar.";
        Console.WriteLine(errorMessage);
    }
}

// ====== LANGKAH 3: Hitung dan Tampilkan Biaya Transfer ======
// Tentukan biaya transfer berdasarkan threshold
long transferFee = transferAmount <= config.Threshold
    ? config.LowFee
    : config.HighFee;

// Hitung total yang harus dibayar
long totalAmount = transferAmount + transferFee;

// Tampilkan hasil perhitungan dengan format angka yang rapi (separator ribuan)
if (config.Lang == "en")
{
    Console.WriteLine($"Transfer fee = {transferFee:N0}");
    Console.WriteLine($"Total amount = {totalAmount:N0}");
}
else
{
    Console.WriteLine($"Biaya transfer = {transferFee:N0}");
    Console.WriteLine($"Total biaya = {totalAmount:N0}");
}

// ====== LANGKAH 4: Pilih Metode Transfer ======
// Tampilkan header untuk pilihan metode
string selectMethodHeader = config.Lang == "en"
    ? "Select transfer method:"
    : "Pilih metode transfer:";
Console.WriteLine(selectMethodHeader);

// Tampilkan daftar metode transfer dengan nomor urut
for (int i = 0; i < config.Methods.Count; i++)
{
    Console.WriteLine($"{i + 1}. {config.Methods[i]}");
}

// Baca pilihan metode dari user dan validasi
int selectedMethodIndex = -1;
bool validMethodChoice = false;

while (!validMethodChoice)
{
    Console.Write("> ");
    string methodInput = Console.ReadLine() ?? "";

    // Coba parse input sebagai integer
    if (int.TryParse(methodInput, out int methodChoice))
    {
        // Validasi pilihan harus antara 1 hingga jumlah methods
        if (methodChoice >= 1 && methodChoice <= config.Methods.Count)
        {
            selectedMethodIndex = methodChoice - 1; // Konversi ke index (0-based)
            validMethodChoice = true;
        }
        else
        {
            // Pilihan di luar range yang valid
            string errorMsg = config.Lang == "en"
                ? $"Invalid choice. Please select between 1 and {config.Methods.Count}."
                : $"Pilihan tidak valid. Silakan pilih antara 1 dan {config.Methods.Count}.";
            Console.WriteLine(errorMsg);
        }
    }
    else
    {
        // Input bukan angka
        string errorMsg = config.Lang == "en"
            ? "Invalid input. Please enter a number."
            : "Input tidak valid. Silakan masukkan angka.";
        Console.WriteLine(errorMsg);
    }
}

// ====== LANGKAH 5: Konfirmasi Transaksi ======
// Tentukan teks konfirmasi yang sesuai dengan bahasa
string confirmationText = config.Lang == "en"
    ? config.ConfirmationEn
    : config.ConfirmationId;

// Tampilkan prompt konfirmasi
string confirmationPrompt = config.Lang == "en"
    ? $"Please type \"{confirmationText}\" to confirm the transaction:"
    : $"Ketik \"{confirmationText}\" untuk mengkonfirmasi transaksi:";
Console.WriteLine(confirmationPrompt);

// Baca input konfirmasi dari user
Console.Write("> ");
string confirmationInput = Console.ReadLine() ?? "";

// Bandingkan input dengan teks konfirmasi secara case-insensitive
bool isConfirmed = confirmationInput.Equals(confirmationText, StringComparison.OrdinalIgnoreCase);

// Tampilkan hasil konfirmasi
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
