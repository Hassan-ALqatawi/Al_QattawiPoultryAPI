using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Analytics
{
    /// <summary>
    /// التوزيع الجغرافي للزوار
    /// </summary>
    public class GeographicalDistributionDTO
    {
        public List<GovernorateStats> Governorates { get; set; } = new();
        public List<CityStats> Cities { get; set; } = new();
    }

    /// <summary>
    /// إحصائيات المحافظة
    /// </summary>
    public class GovernorateStats
    {
        public string Name { get; set; } = string.Empty;
        public int Visitors { get; set; }
        public double Percentage { get; set; }
    }

    /// <summary>
    /// إحصائيات المدينة
    /// </summary>
    public class CityStats
    {
        public string Name { get; set; } = string.Empty;
        public string Governorate { get; set; } = string.Empty;
        public int Visitors { get; set; }
    }
}
