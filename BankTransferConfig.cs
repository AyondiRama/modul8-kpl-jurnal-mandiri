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
    /// <summary>
    /// Menyimpan bahasa yang digunakan oleh aplikasi.
    /// Nilai yang didukung: "en" (Inggris) atau "id" (Indonesia).
    /// </summary>
    public string Lang { get; private set; }

    /// <summary>
    /// Batas nilai transfer (dalam rupiah) yang menentukan besarnya biaya transfer.
    /// Jika nilai transfer lebih kecil atau sama dengan threshold, digunakan LowFee.
    /// Jika nilai transfer lebih besar dari threshold, digunakan HighFee.
    /// </summary>
    public long Threshold { get; private set; }

    /// <summary>
    /// Biaya transfer untuk jumlah yang kecil atau sama dengan threshold (dalam rupiah).
    /// </summary>
    public long LowFee { get; private set; }

    /// <summary>
    /// Biaya transfer untuk jumlah yang melebihi threshold (dalam rupiah).
    /// </summary>
    public long HighFee { get; private set; }

    /// <summary>
    /// Daftar metode transfer yang tersedia untuk dipilih oleh pengguna.
    /// </summary>
    public List<string> Methods { get; private set; }

    /// <summary>
    /// Teks konfirmasi dalam bahasa Inggris yang harus diinput pengguna untuk mengkonfirmasi transaksi.
    /// </summary>
    public string ConfirmationEn { get; private set; }

    /// <summary>
    /// Teks konfirmasi dalam bahasa Indonesia yang harus diinput pengguna untuk mengkonfirmasi transaksi.
    /// </summary>
    public string ConfirmationId { get; private set; }

    /// <summary>
    /// Constructor dari class BankTransferConfig.
    /// Method ini melakukan inisialisasi dengan mencoba membaca file bank_transfer_config.json.
    /// Jika file tidak ditemukan atau tidak valid, nilai default akan digunakan.
    /// </summary>
    public BankTransferConfig()
    {
        // Inisialisasi nilai default
        Lang = "en";
        Threshold = 25000000;
        LowFee = 6500;
        HighFee = 15000;
        Methods = new List<string> { "RTO (real-time)", "SKN", "RTGS", "BI FAST" };
        ConfirmationEn = "yes";
        ConfirmationId = "ya";

        // Coba membaca file konfigurasi
        LoadConfigurationFromJson();
    }

    /// <summary>
    /// Method private yang bertugas membaca file bank_transfer_config.json dari direktori executable.
    /// Jika file ditemukan dan valid, nilai-nilai di dalamnya akan menimpa nilai default.
    /// Jika terjadi error (file tidak ada, JSON invalid, dll), program tetap melanjutkan dengan
    /// nilai default tanpa throw exception.
    /// </summary>
    private void LoadConfigurationFromJson()
    {
        try
        {
            // Tentukan path file konfigurasi. Menggunakan Directory.GetCurrentDirectory() 
            // untuk mengakses file dari folder yang sama dengan executable.
            string configPath = Path.Combine(Directory.GetCurrentDirectory(), "bank_transfer_config.json");

            // Cek apakah file ada sebelum mencoba membaca
            if (!File.Exists(configPath))
            {
                // File tidak ditemukan, gunakan nilai default yang sudah diinisialisasi di constructor
                return;
            }

            // Baca seluruh konten file sebagai string
            string jsonContent = File.ReadAllText(configPath);

            // Parse JSON menggunakan System.Text.Json (built-in .NET)
            using (JsonDocument doc = JsonDocument.Parse(jsonContent))
            {
                JsonElement root = doc.RootElement;

                // Ekstrak nilai "lang"
                if (root.TryGetProperty("lang", out JsonElement langElement))
                {
                    string langValue = langElement.GetString();
                    if (!string.IsNullOrEmpty(langValue))
                    {
                        Lang = langValue;
                    }
                }

                // Ekstrak nilai dari object "transfer"
                if (root.TryGetProperty("transfer", out JsonElement transferElement))
                {
                    if (transferElement.TryGetProperty("threshold", out JsonElement thresholdElement))
                    {
                        Threshold = thresholdElement.GetInt64();
                    }

                    if (transferElement.TryGetProperty("low_fee", out JsonElement lowFeeElement))
                    {
                        LowFee = lowFeeElement.GetInt64();
                    }

                    if (transferElement.TryGetProperty("high_fee", out JsonElement highFeeElement))
                    {
                        HighFee = highFeeElement.GetInt64();
                    }
                }

                // Ekstrak nilai dari array "methods"
                if (root.TryGetProperty("methods", out JsonElement methodsElement))
                {
                    if (methodsElement.ValueKind == JsonValueKind.Array)
                    {
                        Methods.Clear(); // Kosongkan list default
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

                // Ekstrak nilai dari object "confirmation"
                if (root.TryGetProperty("confirmation", out JsonElement confirmationElement))
                {
                    if (confirmationElement.TryGetProperty("en", out JsonElement confirmEnElement))
                    {
                        string confirmEnValue = confirmEnElement.GetString();
                        if (!string.IsNullOrEmpty(confirmEnValue))
                        {
                            ConfirmationEn = confirmEnValue;
                        }
                    }

                    if (confirmationElement.TryGetProperty("id", out JsonElement confirmIdElement))
                    {
                        string confirmIdValue = confirmIdElement.GetString();
                        if (!string.IsNullOrEmpty(confirmIdValue))
                        {
                            ConfirmationId = confirmIdValue;
                        }
                    }
                }
            }
        }
        catch (JsonException)
        {
            // File JSON tidak valid. Tidak ada yang dilakukan, nilai default tetap digunakan.
        }
        catch (IOException)
        {
            // Tidak dapat membaca file. Tidak ada yang dilakukan, nilai default tetap digunakan.
        }
        catch (Exception)
        {
            // Exception lainnya. Tidak ada yang dilakukan, nilai default tetap digunakan.
        }
    }
}
