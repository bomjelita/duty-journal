using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace DutyJournal
{
    public static class DataManager
    {
        private const string DataFile = "duties.json";

        public static List<DutyRecord> LoadData()
        {
            if (!File.Exists(DataFile)) return new List<DutyRecord>();
            try
            {
                string json = File.ReadAllText(DataFile);
                return JsonConvert.DeserializeObject<List<DutyRecord>>(json) ?? new List<DutyRecord>();
            }
            catch { return new List<DutyRecord>(); }
        }

        public static void SaveData(List<DutyRecord> records)
        {
            try
            {
                string json = JsonConvert.SerializeObject(records, Formatting.Indented);
                File.WriteAllText(DataFile, json);
            }
            catch { }
        }
    }
}