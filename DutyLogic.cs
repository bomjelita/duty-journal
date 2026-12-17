using System;
using System.Collections.Generic;
using System.Linq;

namespace DutyJournal
{
    public static class DutyLogic
    {
        private static bool IsDuplicate(List<DutyRecord> records, DutyRecord record, int? excludeIndex = null)
        {
            for (int i = 0; i < records.Count; i++)
            {
                if (excludeIndex.HasValue && i == excludeIndex.Value) continue;
                if (records[i].ClassName.Equals(record.ClassName, StringComparison.OrdinalIgnoreCase) &&
                    records[i].Date == record.Date)
                    return true;
            }
            return false;
        }

        public static void AddRecord(DutyRecord record)
        {
            if (string.IsNullOrWhiteSpace(record.Date))
                throw new ArgumentException("Дата дежурства не может быть пустой");
            if (string.IsNullOrWhiteSpace(record.ClassName))
                throw new ArgumentException("Класс не может быть пустым");

            var records = DataManager.LoadData();
            if (IsDuplicate(records, record))
                throw new ArgumentException("Запись о дежурстве этого класса на указанную дату уже существует!");

            records.Add(record);
            DataManager.SaveData(records);
        }

        public static List<DutyRecord> GetAllRecords()
        {
            return DataManager.LoadData()
                .OrderByDescending(r => r.Date)
                .ThenBy(r => r.ClassName)
                .ToList();
        }

        public static List<DutyRecord> SearchRecords(string query)
        {
            var records = DataManager.LoadData();
            if (string.IsNullOrWhiteSpace(query))
                return records.OrderByDescending(r => r.Date).ThenBy(r => r.ClassName).ToList();

            query = query.Trim();
            return records.Where(r =>
                r.ClassName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                r.DutyZone.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                r.Date.Contains(query)
            ).OrderByDescending(r => r.Date).ThenBy(r => r.ClassName).ToList();
        }

        public static void DeleteRecord(int index)
        {
            var records = DataManager.LoadData();
            if (index >= 0 && index < records.Count)
            {
                records.RemoveAt(index);
                DataManager.SaveData(records);
            }
        }

        public static void UpdateRecord(int index, DutyRecord updated)
        {
            var records = DataManager.LoadData();
            if (index >= 0 && index < records.Count)
            {
                if (IsDuplicate(records, updated, index))
                    throw new ArgumentException("Запись о дежурстве этого класса на указанную дату уже существует!");
                records[index] = updated;
                DataManager.SaveData(records);
            }
        }
    }
}