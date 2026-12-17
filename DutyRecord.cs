namespace DutyJournal
{
    public class DutyRecord
    {
        public string Date { get; set; }
        public string ClassName { get; set; }
        public string DutyZone { get; set; }
        public string Responsible { get; set; }
        public string IsCompleted { get; set; }
        public string Notes { get; set; }

        public DutyRecord()
        {
            Date = string.Empty;
            ClassName = string.Empty;
            DutyZone = string.Empty;
            Responsible = string.Empty;
            IsCompleted = "Нет";
            Notes = string.Empty;
        }
    }
}