using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Analytics
{
    /// <summary>
    /// التوزيع الزمني للزيارات
    /// </summary>
    public class TemporalDistributionDTO
    {
        public List<HourlyVisits> ByHour { get; set; } = new();
        public List<DailyVisits> ByDay { get; set; } = new();
        public List<MonthlyVisits> ByMonth { get; set; } = new();
    }

    /// <summary>
    /// الزيارات حسب الساعة
    /// </summary>
    public class HourlyVisits
    {
        public int Hour { get; set; } // 0-23
        public int Visitors { get; set; }
    }

    /// <summary>
    /// الزيارات حسب اليوم
    /// </summary>
    public class DailyVisits
    {
        public DayOfWeek Day { get; set; }
        public int Visitors { get; set; }
    }

    /// <summary>
    /// الزيارات حسب الشهر
    /// </summary>
    public class MonthlyVisits
    {
        public int Month { get; set; } // 1-12
        public int Year { get; set; }
        public int Visitors { get; set; }
    }

    public class TimeData
    {
        public string Label { get; set; }           // يمثل الوقت مثل "10 صباحًا", "الأحد", "يناير"
        public int VisitorCount { get; set; }       // عدد الزوار في هذا الوقت
    }
}
