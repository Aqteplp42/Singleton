using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace SingletonLib
{
    public sealed class dbManager
    {
        private static dbManager _instance;
        private static readonly object _sync = new object();

        private readonly Logger _logger;
        private readonly string _dbFile;
        private List<CostRecord> _records = new List<CostRecord>();

        public bool IsConnected { get; private set; }

        private dbManager()
        {
            _logger = Logger.GetInstance();
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database");
            Directory.CreateDirectory(dir);
            _dbFile = Path.Combine(dir, "costs.xml");
        }

        public static dbManager GetInstance()
        {
            if (_instance == null)
            {
                lock (_sync)
                {
                    if (_instance == null)
                        _instance = new dbManager();
                }
            }
            return _instance;
        }

        public void Connect()
        {
            if (IsConnected)
            {
                _logger.Log("dbManager", "Підключення вже встановлено");
                return;
            }

            _records = new List<CostRecord>();
            if (File.Exists(_dbFile))
            {
                var serializer = new XmlSerializer(typeof(List<CostRecord>));
                using (var stream = File.OpenRead(_dbFile))
                {
                    _records = (List<CostRecord>)serializer.Deserialize(stream);
                }
            }

            IsConnected = true;
            _logger.Log("dbManager", "Підключено до БД. Записів: " + _records.Count);
        }

        public void Disconnect()
        {
            if (!IsConnected) return;
            SaveToFile();
            IsConnected = false;
            _logger.Log("dbManager", "Відключено від БД");
        }

        private void EnsureConnected()
        {
            if (!IsConnected)
            {
                _logger.Log("dbManager", "ПОМИЛКА: немає підключення до БД");
                throw new InvalidOperationException("Немає підключення до бази даних.");
            }
        }

        private void SaveToFile()
        {
            var serializer = new XmlSerializer(typeof(List<CostRecord>));
            using (var stream = File.Create(_dbFile))
            {
                serializer.Serialize(stream, _records);
            }
        }

        public void AddRecord(CostRecord record)
        {
            EnsureConnected();
            record.Id = _records.Count == 0 ? 1 : _records.Max(r => r.Id) + 1;
            record.CreatedAt = DateTime.Now;
            _records.Add(record);
            SaveToFile();
            _logger.Log("dbManager", string.Format("Додано запис #{0}: {1}, собівартість {2:N2}",
                record.Id, record.ProductName, record.TotalCost));
        }

        public List<CostRecord> GetAllRecords()
        {
            EnsureConnected();
            _logger.Log("dbManager", "Зчитано записів: " + _records.Count);
            return new List<CostRecord>(_records);
        }

        public bool DeleteRecord(int id)
        {
            EnsureConnected();
            int removed = _records.RemoveAll(r => r.Id == id);
            if (removed > 0) SaveToFile();
            _logger.Log("dbManager", removed > 0
                ? "Видалено запис #" + id
                : "Запис #" + id + " не знайдено");
            return removed > 0;
        }
    }
}