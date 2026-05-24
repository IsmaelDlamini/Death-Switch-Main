using Microsoft.Data.Sqlite;
using System.Globalization;
using WillCreate.Models;

namespace WillCreate.Data
{
    public class DeathSwitchRepository
    {
        private readonly string _databasePath;

        public DeathSwitchRepository(IWebHostEnvironment environment)
        {
            SQLitePCL.Batteries_V2.Init();

            var dataDirectory = Path.Combine(environment.ContentRootPath, "App_Data");
            Directory.CreateDirectory(dataDirectory);
            _databasePath = Path.Combine(dataDirectory, "willcreate.db");

            Initialize();
        }

        public DeathSwitchViewModel GetDashboard(string noticeMessage = null)
        {
            using var connection = OpenConnection();

            var accountHolderName = GetSetting(connection, "AccountHolderName", "Thabo Mokoena");
            var lastAliveAt = DateTime.Parse(GetSetting(connection, "LastAliveAt", DateTime.UtcNow.AddDays(-12).ToString("O")), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
            var hospitalConfirmed = GetSignal(connection, "Hospital");
            var bi1663Confirmed = GetSignal(connection, "BI1663");
            var nextOfKinConfirmed = GetSignal(connection, "NextOfKin");
            var beneficiaries = GetBeneficiaries(connection);
            var totalAllocation = beneficiaries.Sum(beneficiary => beneficiary.AllocationPercentage);
            var bankAccountMoney = decimal.Parse(GetSetting(connection, "BankAccountMoney", "62418.07"), CultureInfo.InvariantCulture);

            var daysSinceAlive = Math.Max(0, (int)Math.Floor((DateTime.UtcNow - lastAliveAt).TotalDays));
            var livenessScore = daysSinceAlive > 7 ? 10 : 0;
            var networkScore = 5;

            var liveSignals = new List<LiveSignalViewModel>
            {
                new LiveSignalViewModel { Title = "Hospital discharge code", Subtitle = hospitalConfirmed ? "Confirmed locally" : "Listening locally", CurrentScore = hospitalConfirmed ? 40 : 0, MaxScore = 40, IconClass = "bi-building-add" },
                new LiveSignalViewModel { Title = "BI-1663 portal", Subtitle = bi1663Confirmed ? "Document received" : "No submission", CurrentScore = bi1663Confirmed ? 30 : 0, MaxScore = 30, IconClass = "bi-file-earmark-text" },
                new LiveSignalViewModel { Title = "Next of kin", Subtitle = nextOfKinConfirmed ? "Local report received" : "No submission", CurrentScore = nextOfKinConfirmed ? 15 : 0, MaxScore = 15, IconClass = "bi-chat-left" },
                new LiveSignalViewModel { Title = "Liveness ping", Subtitle = $"Last confirmed {daysSinceAlive} days ago", CurrentScore = livenessScore, MaxScore = 10, IconClass = "bi-activity" },
                new LiveSignalViewModel { Title = "Network presence", Subtitle = "Local demo presence active", CurrentScore = networkScore, MaxScore = 5, IconClass = "bi-signal" }
            };

            var probability = liveSignals.Sum(signal => signal.CurrentScore);

            return new DeathSwitchViewModel
            {
                AccountHolderName = accountHolderName,
                CurrentProbability = probability,
                SystemStatusText = GetSystemStatus(probability),
                WorkflowStatusText = GetWorkflowStatus(probability),
                LastAliveConfirmedText = lastAliveAt.ToLocalTime().ToString("dd MMM yyyy HH:mm"),
                BeneficiariesCount = beneficiaries.Count,
                TotalAllocationPercentage = totalAllocation,
                BankAccountMoney = bankAccountMoney,
                NoticeMessage = noticeMessage,
                Thresholds = new List<ThresholdTrigger>
                {
                    new ThresholdTrigger { Percentage = 40, ActionDescription = "Alert beneficiaries and soft freeze large transfers" },
                    new ThresholdTrigger { Percentage = 70, ActionDescription = "Release emergency money from the bank account" },
                    new ThresholdTrigger { Percentage = 85, ActionDescription = "Begin full bank-account money distribution" }
                },
                LiveSignals = liveSignals,
                UploadedDocuments = GetDocuments(connection),
                Beneficiaries = beneficiaries
            };
        }

        public void ConfirmAlive()
        {
            SetSetting("LastAliveAt", DateTime.UtcNow.ToString("O"));
        }

        public void RecordSignal(string signalType)
        {
            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO DeathSwitchSignals (SignalType, IsConfirmed, RecordedAt)
                VALUES ($signalType, 1, $recordedAt)
                ON CONFLICT(SignalType) DO UPDATE SET
                    IsConfirmed = 1,
                    RecordedAt = excluded.RecordedAt;
                """;
            command.Parameters.AddWithValue("$signalType", signalType);
            command.Parameters.AddWithValue("$recordedAt", DateTime.UtcNow.ToString("O"));
            command.ExecuteNonQuery();
        }

        public string AddBeneficiary(AddBeneficiaryViewModel beneficiary)
        {
            using var connection = OpenConnection();

            var totalAllocation = GetBeneficiaries(connection).Sum(item => item.AllocationPercentage);
            if (totalAllocation + beneficiary.AllocationPercentage > 100)
            {
                return "Allocation cannot go above 100%.";
            }

            using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO Beneficiaries (FullName, Relationship, AllocationPercentage, NationalIdNumber, ContactNumber, BankName, AccountType, AccountNumber, CreatedAt)
                VALUES ($fullName, $relationship, $allocationPercentage, $nationalIdNumber, $contactNumber, $bankName, $accountType, $accountNumber, $createdAt);
                """;
            command.Parameters.AddWithValue("$fullName", beneficiary.FullName.Trim());
            command.Parameters.AddWithValue("$relationship", string.IsNullOrWhiteSpace(beneficiary.Relationship) ? "Beneficiary" : beneficiary.Relationship.Trim());
            command.Parameters.AddWithValue("$allocationPercentage", beneficiary.AllocationPercentage);
            command.Parameters.AddWithValue("$nationalIdNumber", beneficiary.NationalIdNumber.Trim());
            command.Parameters.AddWithValue("$contactNumber", beneficiary.ContactNumber.Trim());
            command.Parameters.AddWithValue("$bankName", beneficiary.BankName.Trim());
            command.Parameters.AddWithValue("$accountType", beneficiary.AccountType.Trim());
            command.Parameters.AddWithValue("$accountNumber", beneficiary.AccountNumber.Trim());
            command.Parameters.AddWithValue("$createdAt", DateTime.UtcNow.ToString("O"));
            command.ExecuteNonQuery();

            return "Beneficiary added locally.";
        }

        public void RemoveBeneficiary(int id)
        {
            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Beneficiaries WHERE Id = $id;";
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }

        public async Task SaveDocumentAsync(IFormFile document, IWebHostEnvironment environment)
        {
            var uploadsDirectory = Path.Combine(environment.ContentRootPath, "App_Data", "uploads");
            Directory.CreateDirectory(uploadsDirectory);

            var extension = Path.GetExtension(document.FileName);
            var storedFileName = $"{Guid.NewGuid():N}{extension}";
            var storedPath = Path.Combine(uploadsDirectory, storedFileName);

            await using (var stream = File.Create(storedPath))
            {
                await document.CopyToAsync(stream);
            }

            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO UploadedDocuments (OriginalFileName, StoredFileName, ContentType, SizeBytes, UploadedAt)
                VALUES ($originalFileName, $storedFileName, $contentType, $sizeBytes, $uploadedAt);
                """;
            command.Parameters.AddWithValue("$originalFileName", Path.GetFileName(document.FileName));
            command.Parameters.AddWithValue("$storedFileName", storedFileName);
            command.Parameters.AddWithValue("$contentType", document.ContentType ?? "application/octet-stream");
            command.Parameters.AddWithValue("$sizeBytes", document.Length);
            command.Parameters.AddWithValue("$uploadedAt", DateTime.UtcNow.ToString("O"));
            command.ExecuteNonQuery();

            RecordSignal("BI1663");
        }

        private void Initialize()
        {
            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = """
                CREATE TABLE IF NOT EXISTS Settings (
                    Key TEXT PRIMARY KEY,
                    Value TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS DeathSwitchSignals (
                    SignalType TEXT PRIMARY KEY,
                    IsConfirmed INTEGER NOT NULL,
                    RecordedAt TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS UploadedDocuments (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    OriginalFileName TEXT NOT NULL,
                    StoredFileName TEXT NOT NULL,
                    ContentType TEXT NOT NULL,
                    SizeBytes INTEGER NOT NULL,
                    UploadedAt TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Beneficiaries (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName TEXT NOT NULL,
                    Relationship TEXT NOT NULL,
                    AllocationPercentage INTEGER NOT NULL,
                    NationalIdNumber TEXT NOT NULL DEFAULT '',
                    ContactNumber TEXT NOT NULL DEFAULT '',
                    BankName TEXT NOT NULL DEFAULT 'Standard Bank',
                    AccountType TEXT NOT NULL DEFAULT 'Savings',
                    AccountNumber TEXT NOT NULL DEFAULT '',
                    CreatedAt TEXT NOT NULL
                );

                INSERT OR IGNORE INTO Settings (Key, Value)
                VALUES ('AccountHolderName', 'Thabo Mokoena');

                INSERT OR IGNORE INTO Settings (Key, Value)
                VALUES ('BankAccountMoney', '62418.07');

                INSERT OR IGNORE INTO Settings (Key, Value)
                VALUES ('LastAliveAt', $lastAliveAt);
                """;
            command.Parameters.AddWithValue("$lastAliveAt", DateTime.UtcNow.AddDays(-12).ToString("O"));
            command.ExecuteNonQuery();

            EnsureBeneficiaryColumn(connection, "NationalIdNumber", "TEXT NOT NULL DEFAULT ''");
            EnsureBeneficiaryColumn(connection, "ContactNumber", "TEXT NOT NULL DEFAULT ''");
            EnsureBeneficiaryColumn(connection, "BankName", "TEXT NOT NULL DEFAULT 'Standard Bank'");
            EnsureBeneficiaryColumn(connection, "AccountType", "TEXT NOT NULL DEFAULT 'Savings'");
            EnsureBeneficiaryColumn(connection, "AccountNumber", "TEXT NOT NULL DEFAULT ''");
            SeedBeneficiaries(connection);
        }

        private SqliteConnection OpenConnection()
        {
            var connection = new SqliteConnection($"Data Source={_databasePath}");
            connection.Open();
            return connection;
        }

        private static string GetSetting(SqliteConnection connection, string key, string fallback)
        {
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Value FROM Settings WHERE Key = $key;";
            command.Parameters.AddWithValue("$key", key);
            return command.ExecuteScalar() as string ?? fallback;
        }

        private void SetSetting(string key, string value)
        {
            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO Settings (Key, Value)
                VALUES ($key, $value)
                ON CONFLICT(Key) DO UPDATE SET Value = excluded.Value;
                """;
            command.Parameters.AddWithValue("$key", key);
            command.Parameters.AddWithValue("$value", value);
            command.ExecuteNonQuery();
        }

        private static bool GetSignal(SqliteConnection connection, string signalType)
        {
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT IsConfirmed FROM DeathSwitchSignals WHERE SignalType = $signalType;";
            command.Parameters.AddWithValue("$signalType", signalType);
            var value = command.ExecuteScalar();
            return value != null && Convert.ToInt32(value) == 1;
        }

        private static List<UploadedDocumentViewModel> GetDocuments(SqliteConnection connection)
        {
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT Id, OriginalFileName, StoredFileName, ContentType, SizeBytes, UploadedAt
                FROM UploadedDocuments
                ORDER BY UploadedAt DESC;
                """;

            using var reader = command.ExecuteReader();
            var documents = new List<UploadedDocumentViewModel>();
            while (reader.Read())
            {
                documents.Add(new UploadedDocumentViewModel
                {
                    Id = reader.GetInt32(0),
                    OriginalFileName = reader.GetString(1),
                    StoredFileName = reader.GetString(2),
                    ContentType = reader.GetString(3),
                    SizeBytes = reader.GetInt64(4),
                    UploadedAt = DateTime.Parse(reader.GetString(5), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind).ToLocalTime()
                });
            }

            return documents;
        }

        private static List<MoneyBeneficiaryViewModel> GetBeneficiaries(SqliteConnection connection)
        {
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT Id, FullName, Relationship, AllocationPercentage, NationalIdNumber, ContactNumber, BankName, AccountType, AccountNumber
                FROM Beneficiaries
                ORDER BY Id;
                """;

            using var reader = command.ExecuteReader();
            var beneficiaries = new List<MoneyBeneficiaryViewModel>();
            while (reader.Read())
            {
                beneficiaries.Add(new MoneyBeneficiaryViewModel
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Relationship = reader.GetString(2),
                    AllocationPercentage = reader.GetInt32(3),
                    NationalIdNumber = reader.GetString(4),
                    ContactNumber = reader.GetString(5),
                    BankName = reader.GetString(6),
                    AccountType = reader.GetString(7),
                    AccountNumber = reader.GetString(8)
                });
            }

            return beneficiaries;
        }

        private static void EnsureBeneficiaryColumn(SqliteConnection connection, string columnName, string definition)
        {
            using var checkCommand = connection.CreateCommand();
            checkCommand.CommandText = "SELECT COUNT(*) FROM pragma_table_info('Beneficiaries') WHERE name = $columnName;";
            checkCommand.Parameters.AddWithValue("$columnName", columnName);

            if (Convert.ToInt32(checkCommand.ExecuteScalar()) > 0)
            {
                return;
            }

            using var alterCommand = connection.CreateCommand();
            alterCommand.CommandText = $"ALTER TABLE Beneficiaries ADD COLUMN {columnName} {definition};";
            alterCommand.ExecuteNonQuery();
        }

        private static void SeedBeneficiaries(SqliteConnection connection)
        {
            using var countCommand = connection.CreateCommand();
            countCommand.CommandText = "SELECT COUNT(*) FROM Beneficiaries;";
            if (Convert.ToInt32(countCommand.ExecuteScalar()) > 0)
            {
                return;
            }

            var seedBeneficiaries = new[]
            {
                new MoneyBeneficiaryViewModel { FullName = "Lerato Mokoena", Relationship = "Spouse", AllocationPercentage = 50, NationalIdNumber = "8001015009087", ContactNumber = "0825552204", BankName = "Standard Bank", AccountType = "Savings", AccountNumber = "1001222204" },
                new MoneyBeneficiaryViewModel { FullName = "Naledi Mokoena", Relationship = "Daughter", AllocationPercentage = 20, NationalIdNumber = "1405050123082", ContactNumber = "0835556611", BankName = "Standard Bank", AccountType = "Savings", AccountNumber = "1001566611" },
                new MoneyBeneficiaryViewModel { FullName = "Bokang Mokoena", Relationship = "Son", AllocationPercentage = 20, NationalIdNumber = "1708080117084", ContactNumber = "0845556629", BankName = "Standard Bank", AccountType = "Savings", AccountNumber = "1001566629" },
                new MoneyBeneficiaryViewModel { FullName = "Dineo Mokoena", Relationship = "Mother", AllocationPercentage = 10, NationalIdNumber = "5603030205081", ContactNumber = "0815559910", BankName = "Standard Bank", AccountType = "Savings", AccountNumber = "1001899910" }
            };

            foreach (var beneficiary in seedBeneficiaries)
            {
                using var command = connection.CreateCommand();
                command.CommandText = """
                    INSERT INTO Beneficiaries (FullName, Relationship, AllocationPercentage, NationalIdNumber, ContactNumber, BankName, AccountType, AccountNumber, CreatedAt)
                    VALUES ($fullName, $relationship, $allocationPercentage, $nationalIdNumber, $contactNumber, $bankName, $accountType, $accountNumber, $createdAt);
                    """;
                command.Parameters.AddWithValue("$fullName", beneficiary.FullName);
                command.Parameters.AddWithValue("$relationship", beneficiary.Relationship);
                command.Parameters.AddWithValue("$allocationPercentage", beneficiary.AllocationPercentage);
                command.Parameters.AddWithValue("$nationalIdNumber", beneficiary.NationalIdNumber);
                command.Parameters.AddWithValue("$contactNumber", beneficiary.ContactNumber);
                command.Parameters.AddWithValue("$bankName", beneficiary.BankName);
                command.Parameters.AddWithValue("$accountType", beneficiary.AccountType);
                command.Parameters.AddWithValue("$accountNumber", beneficiary.AccountNumber);
                command.Parameters.AddWithValue("$createdAt", DateTime.UtcNow.ToString("O"));
                command.ExecuteNonQuery();
            }
        }

        private static string GetSystemStatus(int probability)
        {
            if (probability >= 85) return "Full release ready";
            if (probability >= 70) return "Emergency release";
            if (probability >= 40) return "Beneficiary alert";
            return "All systems normal";
        }

        private static string GetWorkflowStatus(int probability)
        {
            if (probability >= 85) return "DeathSwitch workflow: full bank-account money distribution can begin.";
            if (probability >= 70) return "DeathSwitch workflow: emergency bank-account money release is available.";
            if (probability >= 40) return "DeathSwitch workflow: beneficiaries are alerted and large transfers are frozen.";
            return "DeathSwitch workflow: monitoring locally, no release action needed.";
        }
    }
}
